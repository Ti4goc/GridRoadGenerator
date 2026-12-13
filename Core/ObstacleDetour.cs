using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace GridRoadGenerator.Core
{
    /// <summary>
    /// Obstacles de la zone libre (eau, bâtiments, pylônes) : au lieu de supprimer tout tronçon qui
    /// en touche un, on essaie dans l'ordre
    ///   1. de raccourcir une rue dont seule la partie vers son bout libre est gênée ;
    ///   2. de contourner l'obstacle : le tronçon droit devient deux courbes en S qui gardent la
    ///      direction d'origine aux deux bouts (les carrefours ne changent pas d'angle), le milieu
    ///      décalé de 6 à 36 m sur le côté, dans la zone, sans croiser ni frôler une autre rue ;
    ///   3. sinon de le retirer, puis de finir proprement les rues coupées : une rue restée
    ///      pendante devient une impasse avec cercle de retournement si elle est assez longue et
    ///      que le cercle tient, sinon elle est retirée à son tour.
    /// Logique pure (tests) : l'appelant fournit l'échantillonnage des courbes (NetUtils.FitCurve
    /// côté jeu) et le test d'obstacle en un point.
    /// </summary>
    public static class ObstacleDetour
    {
        /// <summary>Décalages essayés (m) pour le milieu d'un contournement.</summary>
        private static readonly float[] Offsets = { 6f, 12f, 18f, 24f, 30f, 36f };
        /// <summary>Décalage maximal relatif à la longueur : au-delà, la courbe en S devient trop raide.</summary>
        private const float MaxOffsetRatio = 0.23f;
        /// <summary>Longueur minimale (m) d'un tronçon pour être contourné (deux demi-courbes de 30 m).</summary>
        private const float MinDetourLength = 60f;
        /// <summary>Distance minimale (m) entre un contournement et une autre rue, hors abords des carrefours.</summary>
        private const float Clearance = 14f;
        /// <summary>Longueur minimale (m) d'une rue raccourcie ou devenue impasse.</summary>
        private const float MinPiece = 30f;
        /// <summary>Recul (m) du nouveau bout avant l'obstacle.</summary>
        private const float ShortenMargin = 6f;
        /// <summary>Rayon (m) vérifié autour d'un nouveau cercle de retournement.</summary>
        private const float TurningCircleRadius = 12f;
        /// <summary>Tolérance (m) pour un point posé sur le contour (route de périmètre).</summary>
        private const float BoundaryTolerance = 2.5f;

        public struct Report
        {
            public int Detoured;
            public int Shortened;
            public int Removed;
            public int CulDeSacs;
            /// <summary>Milieu de chaque tronçon retiré (pour le signaler).</summary>
            public List<float3> RemovedAt;

            public override string ToString() =>
                $"{Detoured} contourné(s), {Shortened} raccourci(s), {Removed} retiré(s), {CulDeSacs} impasse(s) créée(s)";
        }

        /// <param name="segments">Réseau à corriger (modifié sur place).</param>
        /// <param name="area">Contour de la zone (les contournements y restent).</param>
        /// <param name="sample">Points le long d'un tronçon, du début à la fin (environ tous les 8 m).</param>
        /// <param name="blocked">Vrai si un point est dans un obstacle (marge comprise).</param>
        public static Report Resolve(List<RoadSegmentDef> segments, IReadOnlyList<float3> area,
            Func<RoadSegmentDef, List<float3>> sample, Func<float3, bool> blocked)
        {
            var report = new Report { RemovedAt = new List<float3>() };
            if (segments.Count == 0)
            {
                return report;
            }
            var samples = new List<float3>[segments.Count];
            var isBlocked = new bool[segments.Count];
            bool any = false;
            for (int i = 0; i < segments.Count; i++)
            {
                samples[i] = sample(segments[i]);
                foreach (float3 p in samples[i])
                {
                    if (blocked(p))
                    {
                        isBlocked[i] = true;
                        any = true;
                        break;
                    }
                }
            }
            if (!any)
            {
                return report;
            }

            Dictionary<long, int> degree = Degrees(segments);
            var result = new List<RoadSegmentDef>(segments.Count);
            var resultSamples = new List<List<float3>>(segments.Count);
            for (int i = 0; i < segments.Count; i++)
            {
                if (!isBlocked[i])
                {
                    result.Add(segments[i]);
                    resultSamples.Add(samples[i]);
                }
            }
            for (int i = 0; i < segments.Count; i++)
            {
                if (!isBlocked[i])
                {
                    continue;
                }
                RoadSegmentDef s = segments[i];
                if (TryShorten(s, samples[i], degree, sample, blocked, out RoadSegmentDef shorter))
                {
                    result.Add(shorter);
                    resultSamples.Add(sample(shorter));
                    report.Shortened++;
                    continue;
                }
                if (TryDetour(s, area, sample, blocked, result, resultSamples, out RoadSegmentDef first, out RoadSegmentDef second))
                {
                    result.Add(first);
                    resultSamples.Add(sample(first));
                    result.Add(second);
                    resultSamples.Add(sample(second));
                    report.Detoured++;
                    continue;
                }
                report.Removed++;
                report.RemovedAt.Add(Middle(samples[i]));
            }
            FinishCutStreets(result, degree, sample, blocked, ref report);
            segments.Clear();
            segments.AddRange(result);
            return report;
        }

        // ------------------------------------------------------------------
        // 1. Raccourcir
        // ------------------------------------------------------------------

        /// <summary>Rue dont un seul bout est libre (impasse) et dont seule la partie de ce côté est gênée.</summary>
        private static bool TryShorten(RoadSegmentDef s, List<float3> pts, Dictionary<long, int> degree,
            Func<RoadSegmentDef, List<float3>> sample, Func<float3, bool> blocked, out RoadSegmentDef shorter)
        {
            shorter = s;
            if (s.IsArc || s.IsRoundabout || pts.Count < 3)
            {
                return false;
            }
            bool startFree = degree[Key(s.Start)] == 1, endFree = degree[Key(s.End)] == 1;
            if (startFree == endFree)
            {
                return false;
            }
            // Parcours depuis le bout raccordé : premier point gêné.
            float3 from = endFree ? s.Start : s.End, to = endFree ? s.End : s.Start;
            float length = math.distance(from.xz, to.xz);
            int n = pts.Count - 1, firstBlocked = -1;
            for (int k = 0; k <= n; k++)
            {
                float3 p = pts[endFree ? k : n - k];
                if (blocked(p))
                {
                    firstBlocked = k;
                    break;
                }
            }
            if (firstBlocked <= 0)
            {
                return false;
            }
            float keep = length * firstBlocked / n - ShortenMargin;
            if (keep < MinPiece)
            {
                return false;
            }
            // Le bout libre d'origine portait-il un cercle de retournement ? Il suit le nouveau bout,
            // qui recule encore tant que le cercle touche l'obstacle.
            bool culDeSac = s.IsCulDeSacEnd && endFree;
            float3 newEnd = math.lerp(from, to, keep / length);
            while (culDeSac && !CircleClear(newEnd, blocked))
            {
                keep -= 4f;
                if (keep < MinPiece)
                {
                    return false;
                }
                newEnd = math.lerp(from, to, keep / length);
            }
            shorter = s;
            shorter.Start = from;
            shorter.End = newEnd;
            shorter.IsCulDeSacEnd = culDeSac;
            return true;
        }

        // ------------------------------------------------------------------
        // 2. Contourner
        // ------------------------------------------------------------------

        private static bool TryDetour(RoadSegmentDef s, IReadOnlyList<float3> area, Func<RoadSegmentDef, List<float3>> sample,
            Func<float3, bool> blocked, List<RoadSegmentDef> others, List<List<float3>> otherSamples,
            out RoadSegmentDef first, out RoadSegmentDef second)
        {
            first = second = default;
            if (s.IsArc || s.IsRoundabout)
            {
                return false;
            }
            float2 a = s.Start.xz, b = s.End.xz;
            float length = math.distance(a, b);
            if (length < MinDetourLength)
            {
                return false;
            }
            float2 dir = (b - a) / length;
            float2 normal = new float2(-dir.y, dir.x);
            float3 dir3 = new float3(dir.x, 0f, dir.y);
            float3 mid = (s.Start + s.End) * 0.5f;
            foreach (float offset in Offsets)
            {
                if (offset > length * MaxOffsetRatio)
                {
                    break;
                }
                foreach (float side in new[] { 1f, -1f })
                {
                    float2 m2 = mid.xz + normal * offset * side;
                    float3 m = new float3(m2.x, mid.y, m2.y);
                    if (!InsideOrOnBoundary(m, area))
                    {
                        continue;
                    }
                    RoadSegmentDef p1 = Piece(s, s.Start, m, dir3, dir3, keepCulDeSac: false);
                    RoadSegmentDef p2 = Piece(s, m, s.End, dir3, dir3, keepCulDeSac: s.IsCulDeSacEnd);
                    List<float3> pts1 = sample(p1), pts2 = sample(p2);
                    if (Valid(pts1, area, blocked) && Valid(pts2, area, blocked)
                        && Clear(pts1, s.Start, s.End, others, otherSamples) && Clear(pts2, s.Start, s.End, others, otherSamples))
                    {
                        first = p1;
                        second = p2;
                        return true;
                    }
                }
            }
            return false;
        }

        private static RoadSegmentDef Piece(RoadSegmentDef s, float3 start, float3 end, float3 startTangent, float3 endTangent, bool keepCulDeSac)
        {
            RoadSegmentDef piece = s;
            piece.Start = start;
            piece.End = end;
            piece.IsArc = true;
            piece.StartTangent = startTangent;
            piece.EndTangent = endTangent;
            piece.IsCulDeSacEnd = keepCulDeSac;
            return piece;
        }

        private static bool Valid(List<float3> pts, IReadOnlyList<float3> area, Func<float3, bool> blocked)
        {
            foreach (float3 p in pts)
            {
                if (blocked(p) || !InsideOrOnBoundary(p, area))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Ni croisement ni rue trop proche, sauf aux abords des deux carrefours du tronçon.</summary>
        private static bool Clear(List<float3> pts, float3 start, float3 end, List<RoadSegmentDef> others, List<List<float3>> otherSamples)
        {
            float near = Clearance + 6f;
            for (int o = 0; o < others.Count; o++)
            {
                List<float3> q = otherSamples[o];
                foreach (float3 p in pts)
                {
                    if (math.distance(p.xz, start.xz) < near || math.distance(p.xz, end.xz) < near)
                    {
                        continue;
                    }
                    for (int k = 0; k + 1 < q.Count; k++)
                    {
                        if (DistanceToSegment(p.xz, q[k].xz, q[k + 1].xz) < Clearance)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        // ------------------------------------------------------------------
        // 3. Rues coupées
        // ------------------------------------------------------------------

        /// <summary>
        /// Bout devenu libre par un retrait (il ne l'était pas avant) : la rue devient une impasse avec
        /// cercle de retournement, ou disparaît si elle est trop courte ou que le cercle ne tient pas.
        /// Répété tant qu'un retrait en libère un autre.
        /// </summary>
        private static void FinishCutStreets(List<RoadSegmentDef> result, Dictionary<long, int> before,
            Func<RoadSegmentDef, List<float3>> sample, Func<float3, bool> blocked, ref Report report)
        {
            for (int guard = 0; guard < 50; guard++)
            {
                Dictionary<long, int> now = Degrees(result);
                bool changed = false;
                for (int i = result.Count - 1; i >= 0; i--)
                {
                    RoadSegmentDef s = result[i];
                    bool startCut = now[Key(s.Start)] == 1 && before.TryGetValue(Key(s.Start), out int ds) && ds > 1;
                    bool endCut = now[Key(s.End)] == 1 && before.TryGetValue(Key(s.End), out int de) && de > 1;
                    if (!startCut && !endCut)
                    {
                        continue;
                    }
                    // Déjà une impasse par l'autre bout, ou coupée des deux côtés : rien à garder.
                    bool isolated = startCut && endCut || startCut && s.IsCulDeSacEnd;
                    float length = math.distance(s.Start.xz, s.End.xz);
                    float3 free = endCut ? s.End : s.Start;
                    if (!isolated && !s.IsRoundabout && length >= MinPiece && CircleClear(free, blocked))
                    {
                        if (startCut)
                        {
                            s = Reverse(s);
                        }
                        s.IsCulDeSacEnd = true;
                        result[i] = s;
                        before[Key(free)] = 1; // désormais une vraie impasse
                        report.CulDeSacs++;
                    }
                    else
                    {
                        result.RemoveAt(i);
                        report.Removed++;
                    }
                    changed = true;
                }
                if (!changed)
                {
                    return;
                }
            }
        }

        private static RoadSegmentDef Reverse(RoadSegmentDef s)
        {
            RoadSegmentDef r = s;
            r.Start = s.End;
            r.End = s.Start;
            r.StartTangent = -s.EndTangent;
            r.EndTangent = -s.StartTangent;
            return r;
        }

        // ------------------------------------------------------------------
        // Outils
        // ------------------------------------------------------------------

        private static bool CircleClear(float3 centre, Func<float3, bool> blocked)
        {
            if (blocked(centre))
            {
                return false;
            }
            for (int k = 0; k < 8; k++)
            {
                float angle = k * math.PI / 4f;
                if (blocked(centre + new float3(math.cos(angle), 0f, math.sin(angle)) * TurningCircleRadius))
                {
                    return false;
                }
            }
            return true;
        }

        private static Dictionary<long, int> Degrees(List<RoadSegmentDef> segments)
        {
            var degree = new Dictionary<long, int>();
            foreach (RoadSegmentDef s in segments)
            {
                degree[Key(s.Start)] = degree.TryGetValue(Key(s.Start), out int a) ? a + 1 : 1;
                degree[Key(s.End)] = degree.TryGetValue(Key(s.End), out int b) ? b + 1 : 1;
            }
            return degree;
        }

        /// <summary>Clé de nœud : position au demi-mètre (les générateurs posent des bouts identiques).</summary>
        private static long Key(float3 p) => ((long)math.round(p.x * 2f) << 32) ^ (uint)(int)math.round(p.z * 2f);

        private static float3 Middle(List<float3> pts) => pts.Count == 0 ? default : pts[pts.Count / 2];

        private static float DistanceToSegment(float2 p, float2 a, float2 b)
        {
            float2 ab = b - a;
            float len2 = math.lengthsq(ab);
            float t = len2 > 1e-6f ? math.clamp(math.dot(p - a, ab) / len2, 0f, 1f) : 0f;
            return math.distance(p, a + ab * t);
        }

        private static bool InsideOrOnBoundary(float3 p, IReadOnlyList<float3> area)
        {
            if (area == null || area.Count < 3)
            {
                return true;
            }
            bool inside = false;
            float best = float.MaxValue;
            for (int i = 0, j = area.Count - 1; i < area.Count; j = i++)
            {
                float2 a = area[i].xz, b = area[j].xz;
                if ((a.y > p.z) != (b.y > p.z) && p.x < (b.x - a.x) * (p.z - a.y) / (b.y - a.y) + a.x)
                {
                    inside = !inside;
                }
                best = math.min(best, DistanceToSegment(p.xz, a, b));
            }
            return inside || best <= BoundaryTolerance;
        }

        /// <summary>Échantillonnage de repli (tests) : droite, ou cubique de tangentes données pour un tronçon courbe.</summary>
        public static List<float3> DefaultSample(RoadSegmentDef s)
        {
            float length = math.distance(s.Start, s.End);
            int n = math.max(2, (int)math.ceil(length / 8f));
            var pts = new List<float3>(n + 1);
            float3 b = s.Start + s.StartTangent * length / 3f, c = s.End - s.EndTangent * length / 3f;
            for (int k = 0; k <= n; k++)
            {
                float t = (float)k / n, u = 1f - t;
                pts.Add(s.IsArc ? u * u * u * s.Start + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * s.End : math.lerp(s.Start, s.End, t));
            }
            return pts;
        }
    }
}
