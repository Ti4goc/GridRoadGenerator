using System;
using System.Collections.Generic;
using System.Linq;
using GridRoadGenerator.Core;
using Unity.Mathematics;
using Xunit;

namespace GridRoadGenerator.Tests
{
    /// <summary>Estrutura + enchimento : voies principales d'un motif, quarteirões remplis par un autre.</summary>
    public class InfillTests
    {
        private static readonly List<float3> Area = new List<float3>
        {
            new float3(0, 0, 0), new float3(1000, 0, 0), new float3(1000, 0, 800), new float3(0, 0, 800),
        };

        private static GridParameters Structure(string kind, InfillPattern infill)
        {
            GridParameters p = GridParameters.Default;
            p.Infill = infill;
            switch (kind)
            {
                case "radial":
                    p.ConcentricMode = true;
                    p.RadialMode = true;
                    break;
                case "concentric":
                    p.ConcentricMode = true;
                    break;
                case "superblock":
                    p.SuperblockMode = true;
                    break;
                case "grid":
                    p.Mode = SpacingMode.FixedSpacing;
                    p.SpacingMeters = 300f;
                    break;
            }
            return p;
        }

        private static bool Loop(string kind) => kind != "grid";

        public static IEnumerable<object[]> Cases()
        {
            foreach (string kind in new[] { "radial", "concentric", "superblock", "grid" })
            {
                foreach (InfillPattern infill in new[] { InfillPattern.Grid, InfillPattern.Tree, InfillPattern.Organic })
                {
                    if (kind == "grid" && infill == InfillPattern.Grid)
                    {
                        continue; // même espacement que la structure : sans intérêt
                    }
                    yield return new object[] { kind, infill };
                }
            }
        }

        [Theory]
        [MemberData(nameof(Cases))]
        public void Infill_FillsBlocksAndJoinsMainRoads(string kind, InfillPattern infill)
        {
            GridParameters p = Structure(kind, infill);
            var combined = GridGenerator.GenerateAny(Area, p, Loop(kind), out _);
            var main = combined.Where(s => s.IsAvenue || s.IsRoundabout).ToList();
            var streets = combined.Where(s => !s.IsAvenue && !s.IsRoundabout).ToList();
            Assert.NotEmpty(main);
            Assert.True(streets.Count > 0, $"{kind}+{infill} : {streets.Count} rues pour {main.Count} voies principales");

            // Un bout de rue posé sur une voie principale y est un vrai nœud (coupure), jamais au milieu d'un tronçon.
            var mainNodes = new HashSet<float3>(main.SelectMany(s => new[] { s.Start, s.End }));
            var mainCurves = main.Select(s => ConcentricGeneratorTests.GameCurve(s, 16)).ToList();
            foreach (float3 end in streets.SelectMany(s => new[] { s.Start, s.End }))
            {
                if (mainNodes.Contains(end))
                {
                    continue;
                }
                foreach (float2[] curve in mainCurves)
                {
                    for (int k = 1; k < curve.Length; k++)
                    {
                        float2 a = curve[k - 1], b = curve[k], ab = b - a;
                        float t = math.clamp(math.dot(end.xz - a, ab) / math.max(math.lengthsq(ab), 1e-6f), 0f, 1f);
                        Assert.True(math.distance(end.xz, a + ab * t) > 1f, $"{kind}+{infill} : rue posée sur une avenue sans carrefour en {end.xz}");
                    }
                }
            }
        }

        [Fact]
        public void NoInfill_IsUnchanged()
        {
            GridParameters p = Structure("radial", InfillPattern.None);
            int plain = GridGenerator.GenerateLoopGrid(Area, p).Count;
            Assert.Equal(plain, GridGenerator.GenerateAny(Area, p, true, out _).Count);
        }
    }
}
