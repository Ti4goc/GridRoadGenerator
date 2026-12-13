using System.Collections.Generic;
using Unity.Mathematics;

namespace GridRoadGenerator.Core
{
    /// <summary>
    /// Caminhos pedonais entre impasses (retour : "ruas pedonais e ciclovias como terceira rede") :
    /// comme dans les vrais lotissements, chaque impasse est reliée par un court chemin à la rue voisine
    /// — les piétons et cyclistes ne font plus le tour du quartier.
    ///
    /// Première version abandonnée en jeu : un chemin raccordé au bout de l'impasse est tiré par le jeu
    /// jusqu'au centre du cercle de retournement, et un chemin au bout libre (posé contre le trottoir)
    /// est supprimé quelques secondes après la pose. Règles de cette version :
    ///   * aucun bout libre : les deux bouts sont de vrais nœuds de rue ;
    ///   * jamais sur le cercle : le chemin part du « col » de l'impasse, un nœud posé sur sa rue deux
    ///     rayons de cercle avant le bout, contourne le cercle par le côté, puis rejoint
    ///     la rue voisine en un nœud créé en coupant cette rue ;
    ///   * ces nœuds restent loin des carrefours (pas de carrefours serrés, source de collisions) et
    ///     les chemins ne croisent ni ne longent aucune rue.
    /// </summary>
    public static partial class GridGenerator
    {
        /// <summary>Distance maximale (m) entre le bout de l'impasse et le point d'arrivée.</summary>
        public const float PedestrianLinkMaxLength = 90f;
        private const float PedestrianLinkMinLength = 20f;
        /// <summary>Distance minimale (m) entre un nœud créé et un carrefour ou un autre nœud créé (carrefours serrés).</summary>
        private const float PedestrianNodeSpacing = 25f;
        /// <summary>Distance minimale (m) entre un nœud créé et un simple raccord de courbe (nœud à deux tronçons).</summary>
        private const float PedestrianCurveNodeSpacing = 12f;
        /// <summary>Distance minimale (m) entre le chemin et une rue, hors abords de ses deux nœuds.</summary>
        private const float PedestrianStreetClearance = 8f;
        /// <summary>Angle minimal (degrés) entre le chemin et la rue à son point d'arrivée.</summary>
        private const float PedestrianMinArrivalAngle = 60f;
        /// <summary>Virage maximal (degrés) au coude du chemin.</summary>
        private const float PedestrianMaxBend = 100f;
        /// <summary>Pas (m) des points candidats le long des rues voisines.</summary>
        private const float PedestrianTargetStep = 4f;

        /// <summary>
        /// Ajoute à `segments` deux tronçons de chemin (RoadSegmentDef.IsPedestrian) par impasse reliée,
        /// et coupe la rue de l'impasse (col) et la rue d'arrivée aux nœuds des chemins.
        /// </summary>
        internal static void AddPedestrianLinks(List<RoadSegmentDef> segments, List<float2> polygon, float y, float capRadius)
        {
            // Géométrie autour du cercle de retournement (rayon extérieur capRadius, trottoir compris) :
            // col à deux rayons du bout, coude à côté du cercle, chemin à 2 m au moins de son bord.
            float neckBack = 2f * capRadius;
            float sideOffset = capRadius + 8f;
            float circleClearance = capRadius + 2f;
            var degree = new Dictionary<long, int>();
            void Count(float3 p) => degree[NodeKey(p)] = degree.TryGetValue(NodeKey(p), out int d) ? d + 1 : 1;
            var polylines = new List<float2[]>(segments.Count);
            foreach (RoadSegmentDef s in segments)
            {
                Count(s.Start);
                Count(s.End);
                polylines.Add(Sample(s));
            }
            // Carrefours et nœuds créés : un nouveau nœud reste à PedestrianNodeSpacing d'eux ; les simples
            // raccords de courbe (deux tronçons, rues de l'Orgânico) seulement à PedestrianCurveNodeSpacing.
            var nodes = new List<float2>();
            var curveNodes = new List<float2>();
            foreach (KeyValuePair<long, int> node in degree)
            {
                float2 position = new float2((int)(node.Key >> 32) / 2f, (int)(uint)(node.Key & 0xffffffff) / 2f);
                (node.Value == 2 ? curveNodes : nodes).Add(position);
            }
            float Margin(float3 end) => degree[NodeKey(end)] == 2 ? PedestrianCurveNodeSpacing : PedestrianNodeSpacing;

            // Tous les cercles de retournement : aucun chemin ne passe sur l'un d'eux (le jeu refuse
            // le chemin ou retire le cercle).
            var tips = new List<float2>();
            foreach (RoadSegmentDef s in segments)
            {
                if (s.IsCulDeSacEnd)
                {
                    tips.Add(s.End.xz);
                }
            }
            var splits = new Dictionary<int, List<float>>();
            var links = new List<(float2 a, float2 b)>();
            var newSegments = new List<RoadSegmentDef>();
            float minArrivalSin = math.sin(math.radians(PedestrianMinArrivalAngle));
            float maxBendCos = math.cos(math.radians(PedestrianMaxBend));

            for (int c = 0; c < segments.Count; c++)
            {
                RoadSegmentDef culDeSac = segments[c];
                if (!culDeSac.IsCulDeSacEnd || culDeSac.IsPedestrian || culDeSac.IsRoundabout)
                {
                    continue;
                }
                float2 tip = culDeSac.End.xz;
                float2[] own = polylines[c];
                float2 forward = math.normalizesafe(own[own.Length - 1] - own[own.Length - 2]);
                float length = CurveLength(culDeSac);

                // Col : sur la rue de l'impasse, assez loin du cercle ; sinon le nœud d'avant s'il est simple.
                float3 neck;
                bool splitNeck;
                float neckT = 0f;
                if (length >= neckBack + Margin(culDeSac.Start))
                {
                    neckT = 1f - neckBack / length;
                    neck = CurvePoint(culDeSac, neckT);
                    splitNeck = true;
                }
                else if (length >= neckBack - 4f && degree[NodeKey(culDeSac.Start)] == 2)
                {
                    neck = culDeSac.Start;
                    splitNeck = false;
                }
                else
                {
                    continue;
                }
                float2 neckDirection = math.normalizesafe(CurveTangent(culDeSac, neckT).xz);

                // Candidats peu coûteux d'abord, puis vérification complète du plus court au plus long.
                var candidates = new List<(float total, int segment, float t, float2 target, float2 bend)>();
                for (int j = 0; j < segments.Count; j++)
                {
                    RoadSegmentDef street = segments[j];
                    if (j == c || street.IsPedestrian || street.IsRoundabout
                        || street.Start.Equals(culDeSac.Start) || street.End.Equals(culDeSac.Start))
                    {
                        continue;
                    }
                    float2 a = street.Start.xz, b = street.End.xz;
                    if (DistanceToSegment2(tip, a, b) > PedestrianLinkMaxLength + 30f)
                    {
                        continue;
                    }
                    float streetLength = CurveLength(street);
                    float startMargin = Margin(street.Start), endMargin = Margin(street.End);
                    if (streetLength < startMargin + endMargin)
                    {
                        continue;
                    }
                    for (float distance = startMargin; distance <= streetLength - endMargin; distance += PedestrianTargetStep)
                    {
                        float t = distance / streetLength;
                        float2 target = CurvePoint(street, t).xz;
                        float2 along = math.normalizesafe(CurveTangent(street, t).xz);
                        float reach = math.distance(target, tip);
                        if (reach < PedestrianLinkMinLength || reach > PedestrianLinkMaxLength
                            || NearNode(target, nodes, PedestrianNodeSpacing) || NearNode(target, curveNodes, PedestrianCurveNodeSpacing))
                        {
                            continue;
                        }
                        // Cible devant le col (pas d'aller-retour en V autour du cercle).
                        if (math.dot(target - neck.xz, forward) < neckBack * 0.5f)
                        {
                            continue;
                        }
                        // Le chemin quitte la rue de l'impasse à angle droit (log en jeu : sorti à ~35°, il
                        // était refusé en InvalidShape), jusqu'à un coude à côté du cercle, du côté de la cible.
                        float2 side = new float2(-neckDirection.y, neckDirection.x);
                        float sign = math.dot(target - neck.xz, side) >= 0f ? 1f : -1f;
                        float2 bend = neck.xz + side * sign * sideOffset;
                        float2 first = bend - neck.xz, second = target - bend;
                        float total = math.length(first) + math.length(second);
                        if (math.length(second) < 4f)
                        {
                            continue;
                        }
                        // Virage au coude, angle d'arrivée sur la rue.
                        float2 d1 = math.normalizesafe(first), d2 = math.normalizesafe(second);
                        if (math.dot(d1, d2) < maxBendCos || math.abs(d2.x * along.y - d2.y * along.x) < minArrivalSin)
                        {
                            continue;
                        }
                        if (PointInPolygon(bend, polygon))
                        {
                            candidates.Add((total, j, t, target, bend));
                        }
                    }
                }
                candidates.Sort((x, z) => x.total.CompareTo(z.total));
                int bestSegment = -1;
                float bestT = 0f;
                float3 bestTarget = default, bestBend = default;
                foreach ((float _, int j, float t, float2 target, float2 bend) in candidates)
                {
                    if (LinkClear(neck.xz, bend, target, tips, circleClearance, j, c, segments, polylines, links))
                    {
                        bestSegment = j;
                        bestT = t;
                        bestTarget = new float3(target.x, y, target.y);
                        bestBend = new float3(bend.x, y, bend.y);
                        break;
                    }
                }
                if (bestSegment < 0)
                {
                    continue;
                }
                if (splitNeck)
                {
                    AddSplit(splits, c, neckT);
                    nodes.Add(neck.xz);
                }
                bestTarget = CurvePoint(segments[bestSegment], bestT);
                AddSplit(splits, bestSegment, bestT);
                nodes.Add(bestTarget.xz);
                nodes.Add(bestBend.xz);
                links.Add((neck.xz, bestBend.xz));
                links.Add((bestBend.xz, bestTarget.xz));
                newSegments.Add(PathPiece(neck, bestBend));
                newSegments.Add(PathPiece(bestBend, bestTarget));
            }

            // Rues coupées aux nouveaux nœuds (le bout d'impasse garde son cercle sur le dernier morceau).
            var result = new List<RoadSegmentDef>(segments.Count + splits.Count * 2 + newSegments.Count);
            for (int i = 0; i < segments.Count; i++)
            {
                if (!splits.TryGetValue(i, out List<float> cuts))
                {
                    result.Add(segments[i]);
                    continue;
                }
                RoadSegmentDef s = segments[i];
                cuts.Sort();
                float from = 0f;
                for (int k = 0; k <= cuts.Count; k++)
                {
                    float to = k < cuts.Count ? cuts[k] : 1f;
                    RoadSegmentDef piece = s;
                    piece.Start = k == 0 ? s.Start : CurvePoint(s, from);
                    piece.End = k == cuts.Count ? s.End : CurvePoint(s, to);
                    if (s.IsArc)
                    {
                        piece.StartTangent = math.normalizesafe(CurveTangent(s, from));
                        piece.EndTangent = math.normalizesafe(CurveTangent(s, to));
                    }
                    if (k < cuts.Count && s.IsCulDeSacEnd)
                    {
                        piece.IsCulDeSacEnd = false;
                        piece.IsLocal = true;
                    }
                    result.Add(piece);
                    from = to;
                }
            }
            result.AddRange(newSegments);
            segments.Clear();
            segments.AddRange(result);
        }

        private static RoadSegmentDef PathPiece(float3 a, float3 b)
        {
            var piece = new RoadSegmentDef(a, b, isHorizontal: false);
            piece.IsPedestrian = true;
            return piece;
        }

        private static void AddSplit(Dictionary<int, List<float>> splits, int segment, float t)
        {
            if (!splits.TryGetValue(segment, out List<float> list))
            {
                splits[segment] = list = new List<float>();
            }
            list.Add(t);
        }

        /// <summary>Point de la courbe d'un tronçon (droite, ou cubique de ses tangentes comme Sample).</summary>
        private static float3 CurvePoint(RoadSegmentDef s, float t)
        {
            if (!s.IsArc)
            {
                return math.lerp(s.Start, s.End, t);
            }
            float arm = math.distance(s.Start, s.End) / 3f;
            float3 c1 = s.Start + math.normalizesafe(s.StartTangent) * arm, c2 = s.End - math.normalizesafe(s.EndTangent) * arm;
            float u = 1f - t;
            return u * u * u * s.Start + 3f * u * u * t * c1 + 3f * u * t * t * c2 + t * t * t * s.End;
        }

        private static float3 CurveTangent(RoadSegmentDef s, float t)
        {
            if (!s.IsArc)
            {
                return s.End - s.Start;
            }
            float arm = math.distance(s.Start, s.End) / 3f;
            float3 c1 = s.Start + math.normalizesafe(s.StartTangent) * arm, c2 = s.End - math.normalizesafe(s.EndTangent) * arm;
            float u = 1f - t;
            return 3f * u * u * (c1 - s.Start) + 6f * u * t * (c2 - c1) + 3f * t * t * (s.End - c2);
        }

        private static float CurveLength(RoadSegmentDef s)
        {
            if (!s.IsArc)
            {
                return math.distance(s.Start.xz, s.End.xz);
            }
            float length = 0f;
            float3 previous = s.Start;
            for (int k = 1; k <= 16; k++)
            {
                float3 p = CurvePoint(s, k / 16f);
                length += math.distance(previous.xz, p.xz);
                previous = p;
            }
            return length;
        }

        private static bool NearNode(float2 p, List<float2> nodes, float spacing)
        {
            foreach (float2 n in nodes)
            {
                if (math.distancesq(p, n) < spacing * spacing)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Chemin col → coude → cible : loin du cercle, ne croise ni ne longe aucune rue (hors abords du
        /// col sur la rue de l'impasse et de la cible sur sa rue), ni un autre chemin.
        /// </summary>
        private static bool LinkClear(float2 neck, float2 bend, float2 target, List<float2> tips, float circleClearance, int targetSegment, int culDeSacSegment,
            List<RoadSegmentDef> segments, List<float2[]> polylines, List<(float2 a, float2 b)> links)
        {
            const int steps = 12;
            for (int piece = 0; piece < 2; piece++)
            {
                float2 a = piece == 0 ? neck : bend, b = piece == 0 ? bend : target;
                foreach ((float2 la, float2 lb) in links)
                {
                    if (StrictCross(a, b, la, lb))
                    {
                        return false;
                    }
                }
                for (int k = 0; k <= steps; k++)
                {
                    float2 p = math.lerp(a, b, (float)k / steps);
                    foreach (float2 tip in tips)
                    {
                        if (math.distancesq(p, tip) < circleClearance * circleClearance)
                        {
                            return false;
                        }
                    }
                    bool nearNeck = math.distance(p, neck) < 14f, nearTarget = math.distance(p, target) < 14f;
                    for (int s = 0; s < polylines.Count; s++)
                    {
                        if (segments[s].IsPedestrian
                            || DistanceToSegment2(p, segments[s].Start.xz, segments[s].End.xz) > PedestrianLinkMaxLength + 40f)
                        {
                            continue;
                        }
                        if ((nearNeck && s == culDeSacSegment) || (nearTarget && s == targetSegment)
                            || (nearNeck && (segments[s].Start.xz.Equals(neck) || segments[s].End.xz.Equals(neck))))
                        {
                            continue;
                        }
                        float2[] line = polylines[s];
                        for (int q = 1; q < line.Length; q++)
                        {
                            if (DistanceToSegment2(p, line[q - 1], line[q]) < PedestrianStreetClearance)
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private static float DistanceToSegment2(float2 p, float2 a, float2 b)
        {
            float2 ab = b - a;
            float len2 = math.lengthsq(ab);
            float t = len2 > 1e-6f ? math.clamp(math.dot(p - a, ab) / len2, 0f, 1f) : 0f;
            return math.distance(p, a + ab * t);
        }

        private static long NodeKey(float3 p) => ((long)math.round(p.x * 2f) << 32) ^ (uint)(int)math.round(p.z * 2f);

        /// <summary>Points de la courbe d'un tronçon (cubique approchant la courbe du jeu).</summary>
        private static float2[] Sample(RoadSegmentDef s, int count = 8)
        {
            var points = new float2[count + 1];
            float2 a = s.Start.xz, b = s.End.xz;
            if (!s.IsArc)
            {
                for (int k = 0; k <= count; k++) points[k] = math.lerp(a, b, (float)k / count);
                return points;
            }
            float arm = math.distance(a, b) / 3f;
            float2 c1 = a + math.normalizesafe(s.StartTangent.xz) * arm, c2 = b - math.normalizesafe(s.EndTangent.xz) * arm;
            for (int k = 0; k <= count; k++)
            {
                float t = (float)k / count, u = 1f - t;
                points[k] = u * u * u * a + 3f * u * u * t * c1 + 3f * u * t * t * c2 + t * t * t * b;
            }
            return points;
        }

        /// <summary>Chemin droit a→b : dans la forme, sans croiser aucune rue (hors ses deux bouts).</summary>
        private static bool PathClear(float2 a, float2 b, List<(float2[] points, float2 min, float2 max)> polylines, List<float2> polygon)
        {
            float2 middle = (a + b) * 0.5f;
            if (!PointInPolygon(middle, polygon)) return false;
            float2 lo = math.min(a, b), hi = math.max(a, b);
            foreach ((float2[] points, float2 min, float2 max) in polylines)
            {
                if (math.any(max < lo) || math.any(min > hi)) continue;
                for (int k = 1; k < points.Length; k++)
                {
                    if (StrictCross(a, b, points[k - 1], points[k])) return false;
                }
            }
            return true;
        }

        private static bool StrictCross(float2 a1, float2 a2, float2 b1, float2 b2)
        {
            float Orient(float2 a, float2 b, float2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            float d1 = Orient(b1, b2, a1), d2 = Orient(b1, b2, a2), d3 = Orient(a1, a2, b1), d4 = Orient(a1, a2, b2);
            const float e = 1e-2f;
            return ((d1 > e && d2 < -e) || (d1 < -e && d2 > e)) && ((d3 > e && d4 < -e) || (d3 < -e && d4 > e));
        }
    }
}
