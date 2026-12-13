using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace GridRoadGenerator.Core
{
    /// <summary>Motif d'enchimento posé dans chaque quarteirão d'une structure (voir GenerateAny).</summary>
    public enum InfillPattern
    {
        None = 0,
        Grid = 1,
        Tree = 2,
        Organic = 3,
    }

    /// <summary>
    /// Deux motifs qui se complètent (retour utilisateur, « estrutura + enchimento ») : le motif choisi
    /// dessine les voies principales (Radial, Concêntrico, Super-quarteirão, Grelha), posées en réseau
    /// Avenida ; un second motif (Grelha, Árvore, Orgânico) remplit chaque quarteirão fermé entre ces
    /// voies et le périmètre. Les rues du remplissage qui arrivent sur une voie principale la coupent en
    /// un vrai carrefour (nœud partagé), loin des carrefours existants.
    /// </summary>
    public static partial class GridGenerator
    {
        /// <summary>Surface minimale (m²) d'un quarteirão pour être rempli.</summary>
        private const float InfillMinFaceArea = 4000f;
        /// <summary>Distance (m) en deçà de laquelle un bout de rue est considéré posé sur une voie principale.</summary>
        private const float InfillAttachDistance = 3f;
        /// <summary>Un carrefour créé sur une voie principale reste à cette distance (m) des autres, sinon il s'y raccroche.</summary>
        private const float InfillJunctionSpacing = 14f;

        /// <summary>Point d'entrée unique (croquis et pose) : motif choisi, plus son enchimento s'il y en a un.</summary>
        public static List<RoadSegmentDef> GenerateAny(IReadOnlyList<float3> positions, GridParameters parameters, bool loop, out RoundaboutInfo roundabout)
        {
            lock (Sync)
            {
                roundabout = default;
                List<RoadSegmentDef> segments = loop
                    ? GenerateLoopGridUnlocked(positions, parameters)
                    : GenerateGridUnlocked(positions, parameters, out _, out roundabout);
                if (parameters.Infill == InfillPattern.None || !SupportsInfill(parameters, loop) || segments.Count == 0 || positions.Count < 3)
                {
                    return segments;
                }
                return AddInfill(segments, positions, parameters);
            }
        }

        /// <summary>Motifs qui servent de structure : Radial, Concêntrico, Super-quarteirão, et la Grelha simple.</summary>
        public static bool SupportsInfill(GridParameters parameters, bool loop) => loop
            ? parameters.ConcentricMode || parameters.SuperblockMode
            : !(parameters.TreeMode || parameters.OrganicMode || parameters.ContourMode || parameters.MixedMode)
                && parameters.Infill != InfillPattern.Grid; // Grelha dans la Grelha : même espacement, sans intérêt

        /// <summary>Réglages du motif d'enchimento : ceux du joueur pour ce motif, sans la structure.</summary>
        public static GridParameters InfillParameters(GridParameters parameters)
        {
            GridParameters infill = parameters;
            infill.Infill = InfillPattern.None;
            infill.ConcentricMode = false;
            infill.RadialMode = false;
            infill.SuperblockMode = false;
            infill.MixedMode = false;
            infill.ContourMode = false;
            infill.TreeMode = parameters.Infill == InfillPattern.Tree;
            infill.OrganicMode = parameters.Infill == InfillPattern.Organic;
            infill.AvenueColumnEnabled = false;
            infill.AvenueRowEnabled = false;
            // Grelha : quarteirões de taille fixe (un nombre de colonnes par quarteirão n'a pas de sens).
            infill.Mode = SpacingMode.FixedSpacing;
            return infill;
        }

        private static List<RoadSegmentDef> AddInfill(List<RoadSegmentDef> generated, IReadOnlyList<float3> positions, GridParameters parameters)
        {
            // Structure : voies traversantes seulement, en réseau Avenida (la rotonde garde le sien).
            var structure = new List<RoadSegmentDef>(generated.Count);
            foreach (RoadSegmentDef s in generated)
            {
                if (s.IsPedestrian || s.IsCulDeSacEnd || s.IsLocal)
                {
                    continue;
                }
                RoadSegmentDef main = s;
                if (!main.IsRoundabout)
                {
                    main.IsAvenue = true;
                }
                structure.Add(main);
            }
            if (structure.Count == 0)
            {
                return generated;
            }

            float y = 0f;
            foreach (float3 p in positions)
            {
                y += p.y;
            }
            y /= positions.Count;

            List<List<float2>> faces = StructureFaces(structure, positions);
            GridParameters infillParameters = InfillParameters(parameters);
            var infill = new List<RoadSegmentDef>();
            foreach (List<float2> face in faces)
            {
                var facePositions = new List<float3>(face.Count);
                foreach (float2 p in face)
                {
                    facePositions.Add(new float3(p.x, y, p.y));
                }
                try
                {
                    foreach (RoadSegmentDef street in GenerateGridUnlocked(facePositions, infillParameters, out _, out _))
                    {
                        // Tout l'enchimento en réseau Rua (la rue principale de l'Orgânico comprise).
                        RoadSegmentDef local = street;
                        local.IsAvenue = false;
                        infill.Add(local);
                    }
                }
                catch (Exception)
                {
                    // Quarteirão dégénéré pour ce motif : laissé vide.
                }
            }
            ConnectInfill(structure, infill);
            RemoveSharpInfillJoins(structure, infill);
            structure.AddRange(infill);
            return structure;
        }

        /// <summary>Angle minimal (degrés) entre deux tronçons d'un même carrefour créé par l'enchimento.</summary>
        private const float InfillMinJoinAngle = 32f;
        /// <summary>Longueur minimale (m) d'un tronçon d'enchimento.</summary>
        private const float InfillMinPiece = 18f;

        /// <summary>
        /// Log en jeu : deux rues d'enchimento raccrochées au même carrefour d'avenue sous un angle trop
        /// fermé (un tronçon de 17 m) étaient refusées en InvalidShape. Tout tronçon d'enchimento trop
        /// court, ou qui fait un angle trop fermé avec un autre tronçon à l'un de ses bouts, est retiré
        /// (le plus court d'abord), jusqu'à ce qu'il n'en reste plus.
        /// </summary>
        private static void RemoveSharpInfillJoins(List<RoadSegmentDef> structure, List<RoadSegmentDef> infill)
        {
            float minCos = math.cos(math.radians(InfillMinJoinAngle));
            for (int guard = 0; guard < 200; guard++)
            {
                // Directions sortantes de chaque nœud (avenues et enchimento).
                var outgoing = new Dictionary<long, List<(float2 dir, int infillIndex)>>();
                void Add(float3 node, float2 dir, int index)
                {
                    long key = NodeKey(node);
                    if (!outgoing.TryGetValue(key, out var list))
                    {
                        outgoing[key] = list = new List<(float2, int)>();
                    }
                    list.Add((math.normalizesafe(dir), index));
                }
                foreach (RoadSegmentDef s in structure)
                {
                    Add(s.Start, CurveTangent(s, 0f).xz, -1);
                    Add(s.End, -CurveTangent(s, 1f).xz, -1);
                }
                for (int i = 0; i < infill.Count; i++)
                {
                    Add(infill[i].Start, CurveTangent(infill[i], 0f).xz, i);
                    Add(infill[i].End, -CurveTangent(infill[i], 1f).xz, i);
                }
                int worst = -1;
                float worstLength = float.MaxValue;
                for (int i = 0; i < infill.Count; i++)
                {
                    RoadSegmentDef s = infill[i];
                    float length = CurveLength(s);
                    bool bad = length < InfillMinPiece;
                    foreach ((float3 node, float2 dir) in new[] { (s.Start, math.normalizesafe(CurveTangent(s, 0f).xz)), (s.End, math.normalizesafe(-CurveTangent(s, 1f).xz)) })
                    {
                        if (bad)
                        {
                            break;
                        }
                        foreach ((float2 other, int index) in outgoing[NodeKey(node)])
                        {
                            if (index != i && math.dot(dir, other) > minCos)
                            {
                                bad = true;
                                break;
                            }
                        }
                    }
                    if (bad && length < worstLength)
                    {
                        worst = i;
                        worstLength = length;
                    }
                }
                if (worst < 0)
                {
                    return;
                }
                infill.RemoveAt(worst);
            }
        }

        // ------------------------------------------------------------------
        // Quarteirões : faces du graphe plan (voies principales + périmètre)
        // ------------------------------------------------------------------

        private static List<List<float2>> StructureFaces(List<RoadSegmentDef> structure, IReadOnlyList<float3> positions)
        {
            var ids = new Dictionary<long, int>();
            var points = new List<float2>();
            var neighbours = new List<HashSet<int>>();
            int Node(float2 p)
            {
                long key = ((long)math.round(p.x * 2f) << 32) ^ (uint)(int)math.round(p.y * 2f);
                if (!ids.TryGetValue(key, out int id))
                {
                    id = points.Count;
                    ids[key] = id;
                    points.Add(p);
                    neighbours.Add(new HashSet<int>());
                }
                return id;
            }
            void Edge(int a, int b)
            {
                if (a != b)
                {
                    neighbours[a].Add(b);
                    neighbours[b].Add(a);
                }
            }

            // Voies principales (courbes échantillonnées).
            var ends = new List<int>();
            foreach (RoadSegmentDef s in structure)
            {
                int pieces = s.IsArc ? 8 : 1;
                int previous = Node(s.Start.xz);
                ends.Add(previous);
                for (int k = 1; k <= pieces; k++)
                {
                    int current = k == pieces ? Node(s.End.xz) : Node(CurvePoint(s, (float)k / pieces).xz);
                    Edge(previous, current);
                    previous = current;
                }
                ends.Add(previous);
            }

            // Périmètre, avec les bouts de voies principales posés dessus.
            int n = positions.Count;
            for (int i = 0; i < n; i++)
            {
                float2 a = positions[i].xz, b = positions[(i + 1) % n].xz;
                float2 ab = b - a;
                float len2 = math.max(math.lengthsq(ab), 1e-6f);
                var onEdge = new List<(float t, int id)> { (0f, Node(a)), (1f, Node(b)) };
                foreach (int end in ends)
                {
                    float2 p = points[end];
                    float t = math.dot(p - a, ab) / len2;
                    if (t > 0f && t < 1f && math.distance(p, a + ab * t) < InfillAttachDistance)
                    {
                        onEdge.Add((t, end));
                    }
                }
                onEdge.Sort((u, v) => u.t.CompareTo(v.t));
                for (int k = 1; k < onEdge.Count; k++)
                {
                    Edge(onEdge[k - 1].id, onEdge[k].id);
                }
            }

            // Bouts pendants retirés (ils ne ferment aucun quarteirão).
            bool pruned = true;
            while (pruned)
            {
                pruned = false;
                for (int v = 0; v < points.Count; v++)
                {
                    if (neighbours[v].Count == 1)
                    {
                        foreach (int w in neighbours[v])
                        {
                            neighbours[w].Remove(v);
                        }
                        neighbours[v].Clear();
                        pruned = true;
                    }
                }
            }

            // Voisins triés par angle ; chaque demi-arête u→v est suivie de v→w, w juste avant u dans
            // l'ordre trigonométrique autour de v : on parcourt la face à gauche, les quarteirões
            // ont une aire positive, la face extérieure une aire négative.
            var sorted = new List<int>[points.Count];
            for (int v = 0; v < points.Count; v++)
            {
                var list = new List<int>(neighbours[v]);
                float2 o = points[v];
                list.Sort((p, q) => math.atan2(points[p].y - o.y, points[p].x - o.x).CompareTo(math.atan2(points[q].y - o.y, points[q].x - o.x)));
                sorted[v] = list;
            }
            var visited = new HashSet<(int, int)>();
            var faces = new List<List<float2>>();
            for (int u0 = 0; u0 < points.Count; u0++)
            {
                foreach (int v0 in sorted[u0])
                {
                    if (visited.Contains((u0, v0)))
                    {
                        continue;
                    }
                    var face = new List<float2>();
                    int u = u0, v = v0, guard = 0;
                    while (visited.Add((u, v)) && guard++ < 5000)
                    {
                        face.Add(points[u]);
                        List<int> around = sorted[v];
                        int index = around.IndexOf(u);
                        int w = around[(index - 1 + around.Count) % around.Count];
                        u = v;
                        v = w;
                    }
                    if (face.Count >= 3 && SignedArea(face) >= InfillMinFaceArea)
                    {
                        faces.Add(face);
                    }
                }
            }
            return faces;
        }

        // ------------------------------------------------------------------
        // Raccords : les rues du remplissage coupent les voies principales
        // ------------------------------------------------------------------

        private static void ConnectInfill(List<RoadSegmentDef> structure, List<RoadSegmentDef> infill)
        {
            // Carrefours existants des voies principales (bouts) et créés (coupures).
            var junctions = new List<float3>();
            foreach (RoadSegmentDef s in structure)
            {
                junctions.Add(s.Start);
                junctions.Add(s.End);
            }
            var samples = new List<float3[]>(structure.Count);
            foreach (RoadSegmentDef s in structure)
            {
                int count = s.IsArc ? 24 : 1;
                var pts = new float3[count + 1];
                for (int k = 0; k <= count; k++)
                {
                    pts[k] = CurvePoint(s, (float)k / count);
                }
                samples.Add(pts);
            }

            var cuts = new Dictionary<int, List<float>>();
            var moved = new Dictionary<long, float3>();
            float3 Resolve(float3 end)
            {
                long key = NodeKey(end);
                if (moved.TryGetValue(key, out float3 known))
                {
                    return known;
                }
                float3 result = end;
                // Sur une voie principale ?
                int best = -1;
                float bestT = 0f, bestDistance = InfillAttachDistance;
                for (int s = 0; s < samples.Count; s++)
                {
                    float3[] pts = samples[s];
                    for (int k = 0; k + 1 < pts.Length; k++)
                    {
                        float2 a = pts[k].xz, b = pts[k + 1].xz, ab = b - a;
                        float local = math.clamp(math.dot(end.xz - a, ab) / math.max(math.lengthsq(ab), 1e-6f), 0f, 1f);
                        float d = math.distance(end.xz, a + ab * local);
                        if (d < bestDistance)
                        {
                            bestDistance = d;
                            best = s;
                            bestT = (k + local) / (pts.Length - 1);
                        }
                    }
                }
                if (best >= 0)
                {
                    float3 onRoad = CurvePoint(structure[best], bestT);
                    float3 nearest = default;
                    float nearestDistance = float.MaxValue;
                    foreach (float3 j in junctions)
                    {
                        float d = math.distance(j.xz, onRoad.xz);
                        if (d < nearestDistance)
                        {
                            nearestDistance = d;
                            nearest = j;
                        }
                    }
                    if (nearestDistance < InfillJunctionSpacing)
                    {
                        result = nearest;
                    }
                    else
                    {
                        if (!cuts.TryGetValue(best, out List<float> list))
                        {
                            cuts[best] = list = new List<float>();
                        }
                        list.Add(bestT);
                        junctions.Add(onRoad);
                        result = onRoad;
                    }
                }
                moved[key] = result;
                return result;
            }
            for (int i = 0; i < infill.Count; i++)
            {
                RoadSegmentDef s = infill[i];
                s.Start = Resolve(s.Start);
                s.End = Resolve(s.End);
                infill[i] = s;
            }

            // Voies principales coupées aux nouveaux carrefours.
            if (cuts.Count == 0)
            {
                return;
            }
            var result = new List<RoadSegmentDef>(structure.Count + cuts.Count * 2);
            for (int i = 0; i < structure.Count; i++)
            {
                if (!cuts.TryGetValue(i, out List<float> list))
                {
                    result.Add(structure[i]);
                    continue;
                }
                RoadSegmentDef s = structure[i];
                list.Sort();
                float from = 0f;
                for (int k = 0; k <= list.Count; k++)
                {
                    float to = k < list.Count ? list[k] : 1f;
                    RoadSegmentDef piece = s;
                    piece.Start = k == 0 ? s.Start : CurvePoint(s, from);
                    piece.End = k == list.Count ? s.End : CurvePoint(s, to);
                    if (s.IsArc)
                    {
                        piece.StartTangent = math.normalizesafe(CurveTangent(s, from));
                        piece.EndTangent = math.normalizesafe(CurveTangent(s, to));
                    }
                    result.Add(piece);
                    from = to;
                }
            }
            structure.Clear();
            structure.AddRange(result);
        }
    }
}
