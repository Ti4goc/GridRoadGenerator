using System.Collections.Generic;
using System.Linq;
using GridRoadGenerator.Core;
using Unity.Mathematics;
using Xunit;

namespace GridRoadGenerator.Tests
{
    /// <summary>Taille des quarteirões en cases de zonage et anneaux réglés par leur espacement (retours utilisateurs, 0.4.2).</summary>
    public class ZoneCellsAndLayerSpacingTests
    {
        private static List<float3> Rectangle(float w, float h) => new List<float3>
        {
            new float3(0, 0, 0), new float3(w, 0, 0), new float3(w, 0, h), new float3(0, 0, h),
        };

        /// <summary>Espacement exact : toutes les rues intérieures parallèles sont exactement à l'espacement demandé.</summary>
        [Fact]
        public void ExactSpacing_KeepsTheRequestedBlockSize()
        {
            GridParameters p = GridParameters.Default;
            p.Mode = SpacingMode.FixedSpacing;
            p.SpacingMeters = 16f + 2f * 4 * 8f; // route de 16 m + 4 cases de chaque côté
            p.ExactSpacing = true;
            var segments = GridGenerator.GenerateGrid(Rectangle(1000f, 700f), p);
            // Rues "verticales" (x constant) : abscisses distinctes, hors périmètre.
            var xs = segments.Where(s => math.abs(s.Start.x - s.End.x) < 0.5f && s.Start.x > 1f && s.Start.x < 999f)
                .Select(s => (float)math.round(s.Start.x * 10f) / 10f).Distinct().OrderBy(x => x).ToList();
            Assert.True(xs.Count >= 5, $"{xs.Count} rues verticales");
            for (int i = 1; i < xs.Count; i++)
            {
                Assert.InRange(xs[i] - xs[i - 1], p.SpacingMeters - 0.2f, p.SpacingMeters + 0.2f);
            }
        }

        /// <summary>Sans espacement exact (comportement d'avant), l'espacement est étiré pour remplir la zone.</summary>
        [Fact]
        public void FixedSpacing_WithoutExact_IsUnchanged()
        {
            GridParameters p = GridParameters.Default;
            p.Mode = SpacingMode.FixedSpacing;
            p.SpacingMeters = 80f;
            int before = GridGenerator.GenerateGrid(Rectangle(1000f, 700f), p).Count;
            p.ExactSpacing = false;
            Assert.Equal(before, GridGenerator.GenerateGrid(Rectangle(1000f, 700f), p).Count);
        }

        [Fact]
        public void LayerSpacing_FewerRingsWhenFartherApart()
        {
            var shape = Rectangle(1200f, 900f);
            int tight = ConcentricGenerator.LayersForSpacing(shape, 50f);
            int loose = ConcentricGenerator.LayersForSpacing(shape, 200f);
            Assert.True(tight > loose, $"50 m : {tight} anneaux, 200 m : {loose}");
            Assert.InRange(loose, 1, ConcentricGenerator.MaxLayers(shape));
            int radialTight = ConcentricGenerator.RadialLayersForSpacing(shape, 6, 40f, 50f);
            int radialLoose = ConcentricGenerator.RadialLayersForSpacing(shape, 6, 40f, 200f);
            Assert.True(radialTight > radialLoose, $"Radial 50 m : {radialTight}, 200 m : {radialLoose}");
        }
    }
}
