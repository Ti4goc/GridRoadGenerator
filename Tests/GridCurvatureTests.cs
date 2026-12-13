using System.Collections.Generic;
using System.Linq;
using GridRoadGenerator.Core;
using GridRoadGenerator.Localization;
using Unity.Mathematics;
using Xunit;

namespace GridRoadGenerator.Tests
{
    /// <summary>Grelha : courbure des rues en arc ou en S (option de la première version, rétablie).</summary>
    public class GridCurvatureTests
    {
        private static readonly List<float3> Area = new List<float3>
        {
            new float3(0, 0, 0), new float3(800, 0, 0), new float3(800, 0, 600), new float3(0, 0, 600),
        };

        private static GridParameters Params(float curvature, CurveStyle style)
        {
            GridParameters p = GridParameters.Default;
            p.Mode = SpacingMode.FixedSpacing;
            p.SpacingMeters = 100f;
            p.GridCurvature = curvature;
            p.GridCurveStyle = style;
            return p;
        }

        [Fact]
        public void ZeroCurvature_IsUnchanged()
        {
            var straight = GridGenerator.GenerateGrid(Area, GridParameters.Default);
            var zero = GridGenerator.GenerateGrid(Area, Params(0f, CurveStyle.SCurve));
            Assert.All(zero, s => Assert.False(s.IsArc));
            Assert.Equal(GridGenerator.GenerateGrid(Area, Params(0f, CurveStyle.Arc)).Count, zero.Count);
            Assert.NotEmpty(straight);
        }

        /// <summary>Mêmes carrefours avec ou sans courbure : seule la forme entre eux change.</summary>
        [Theory]
        [InlineData(CurveStyle.Arc)]
        [InlineData(CurveStyle.SCurve)]
        public void Curvature_KeepsJunctions(CurveStyle style)
        {
            var straight = GridGenerator.GenerateGrid(Area, Params(0f, style));
            var curved = GridGenerator.GenerateGrid(Area, Params(100f, style));
            Assert.Equal(straight.Count, curved.Count);
            for (int i = 0; i < straight.Count; i++)
            {
                Assert.Equal(straight[i].Start, curved[i].Start);
                Assert.Equal(straight[i].End, curved[i].End);
            }
            Assert.Contains(curved, s => s.IsArc);
        }

        /// <summary>En S, deux rues qui se suivent sur la même ligne gardent la même direction au carrefour (pas de cassure).</summary>
        [Fact]
        public void SCurve_StreetsFlowIntoEachOther()
        {
            var curved = GridGenerator.GenerateGrid(Area, Params(100f, CurveStyle.SCurve)).Where(s => s.IsArc).ToList();
            int checkedJoints = 0;
            foreach (RoadSegmentDef a in curved)
            {
                foreach (RoadSegmentDef b in curved)
                {
                    bool sameLine = math.abs(math.dot(math.normalize((a.End - a.Start).xz), math.normalize((b.End - b.Start).xz))) > 0.999f;
                    if (!a.End.Equals(b.Start) || !sameLine)
                    {
                        continue;
                    }
                    Assert.True(math.dot(a.EndTangent.xz, b.StartTangent.xz) > 0.999f, $"cassure en {a.End.xz}");
                    checkedJoints++;
                }
            }
            Assert.True(checkedJoints > 5, $"{checkedJoints} raccords vérifiés");
        }

        [Fact]
        public void Translations_CoverAllLocales()
        {
            foreach (KeyValuePair<string, string[]> entry in CurvatureTranslations.All)
            {
                Assert.Equal(CurvatureTranslations.Keys.Length, entry.Value.Length);
                Assert.All(entry.Value, text => Assert.False(string.IsNullOrWhiteSpace(text), entry.Key));
            }
            Assert.Equal(LayerSpacingTranslations.All.Count, CurvatureTranslations.All.Count);
            Assert.All(LayerSpacingTranslations.All.Keys, locale => Assert.True(CurvatureTranslations.All.ContainsKey(locale), locale));
        }
    }
}
