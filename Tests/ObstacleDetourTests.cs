using System.Collections.Generic;
using System.Linq;
using GridRoadGenerator.Core;
using Unity.Mathematics;
using Xunit;

namespace GridRoadGenerator.Tests
{
    /// <summary>Obstacles de la zone libre : raccourcir, contourner, sinon retirer et finir en impasse.</summary>
    public class ObstacleDetourTests
    {
        private static readonly List<float3> Area = new List<float3>
        {
            new float3(0, 0, 0), new float3(600, 0, 0), new float3(600, 0, 400), new float3(0, 0, 400),
        };

        private static List<RoadSegmentDef> Grid()
        {
            GridParameters p = GridParameters.Default;
            p.Mode = SpacingMode.FixedSpacing;
            p.SpacingMeters = 100f;
            return GridGenerator.GenerateGrid(Area, p);
        }

        private static System.Func<float3, bool> Box(float2 centre, float2 half) =>
            p => math.abs(p.x - centre.x) <= half.x && math.abs(p.z - centre.y) <= half.y;

        /// <summary>Un petit bâtiment sur une rue : la rue le contourne, rien n'est retiré.</summary>
        [Fact]
        public void SmallBuilding_IsBypassed()
        {
            List<RoadSegmentDef> segments = Grid();
            // Bâtiment centré sur une rue intérieure, entre deux carrefours.
            RoadSegmentDef target = segments.First(s => math.distance(s.Start.xz, s.End.xz) > 80f
                && s.Start.x > 50 && s.Start.x < 550 && s.Start.z > 50 && s.Start.z < 350);
            float2 mid = (target.Start.xz + target.End.xz) * 0.5f;
            var blocked = Box(mid, new float2(8f, 8f));
            int before = segments.Count;
            ObstacleDetour.Report report = ObstacleDetour.Resolve(segments, Area, ObstacleDetour.DefaultSample, blocked);
            Assert.Equal(1, report.Detoured);
            Assert.Equal(0, report.Removed);
            Assert.Equal(before + 1, segments.Count);
            AssertNothingBlocked(segments, blocked);
        }

        /// <summary>Un lac qui couvre plusieurs rues : retirées, les rues coupées finissent en impasse ou disparaissent, rien ne reste dedans.</summary>
        [Fact]
        public void Lake_RemovesAndFinishesCutStreets()
        {
            List<RoadSegmentDef> segments = Grid();
            var blocked = Box(new float2(300f, 200f), new float2(90f, 70f));
            ObstacleDetour.Report report = ObstacleDetour.Resolve(segments, Area, ObstacleDetour.DefaultSample, blocked);
            Assert.True(report.Removed > 0, report.ToString());
            AssertNothingBlocked(segments, blocked);
            // Aucun bout pendant sans cercle de retournement créé par le retrait.
            var degree = new Dictionary<(int, int), int>();
            foreach (RoadSegmentDef s in segments)
            {
                foreach (float3 p in new[] { s.Start, s.End })
                {
                    var k = ((int)math.round(p.x * 2), (int)math.round(p.z * 2));
                    degree[k] = degree.TryGetValue(k, out int d) ? d + 1 : 1;
                }
            }
            foreach (RoadSegmentDef s in segments)
            {
                bool interiorStart = s.Start.x > 5 && s.Start.x < 595 && s.Start.z > 5 && s.Start.z < 395;
                if (interiorStart && degree[((int)math.round(s.Start.x * 2), (int)math.round(s.Start.z * 2))] == 1)
                {
                    Assert.Fail($"Bout pendant en ({s.Start.x:0}, {s.Start.z:0})");
                }
            }
        }

        /// <summary>Sans obstacle : rien ne change.</summary>
        [Fact]
        public void NoObstacle_NoChange()
        {
            List<RoadSegmentDef> segments = Grid();
            int before = segments.Count;
            ObstacleDetour.Report report = ObstacleDetour.Resolve(segments, Area, ObstacleDetour.DefaultSample, _ => false);
            Assert.Equal(before, segments.Count);
            Assert.Equal(0, report.Detoured + report.Removed + report.Shortened + report.CulDeSacs);
        }

        /// <summary>Un obstacle près du bout d'une impasse : la rue est raccourcie, le cercle suit.</summary>
        [Fact]
        public void ObstacleNearCulDeSacTip_Shortens()
        {
            var segments = new List<RoadSegmentDef>
            {
                new RoadSegmentDef(new float3(0, 0, 200), new float3(300, 0, 200), true),
                new RoadSegmentDef(new float3(300, 0, 200), new float3(600, 0, 200), true),
                new RoadSegmentDef(new float3(300, 0, 200), new float3(300, 0, 350), false, isCulDeSacEnd: true),
            };
            var blocked = Box(new float2(300f, 340f), new float2(10f, 10f));
            ObstacleDetour.Report report = ObstacleDetour.Resolve(segments, Area, ObstacleDetour.DefaultSample, blocked);
            Assert.Equal(1, report.Shortened);
            RoadSegmentDef tip = segments.Single(s => s.IsCulDeSacEnd);
            Assert.True(tip.End.z < 330f && tip.End.z > 250f, $"bout en {tip.End.z}");
            AssertNothingBlocked(segments, blocked);
        }

        private static void AssertNothingBlocked(List<RoadSegmentDef> segments, System.Func<float3, bool> blocked)
        {
            foreach (RoadSegmentDef s in segments)
            {
                foreach (float3 p in ObstacleDetour.DefaultSample(s))
                {
                    Assert.False(blocked(p), $"Tronçon ({s.Start.x:0},{s.Start.z:0})→({s.End.x:0},{s.End.z:0}) dans l'obstacle");
                }
            }
        }
    }
}
