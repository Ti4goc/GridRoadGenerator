using System.Collections.Generic;
using Unity.Mathematics;

namespace GridRoadGenerator.Core
{
    /// <summary>Forme de la courbure des rues de la Grelha (voir ApplyGridCurvature).</summary>
    public enum CurveStyle
    {
        /// <summary>Bombée d'un seul côté sur toute la longueur de la rue.</summary>
        Arc = 0,
        /// <summary>D'un côté sur la première moitié, de l'autre sur la seconde (forme en S).</summary>
        SCurve = 1,
    }

    /// <summary>
    /// Courbure des rues de la Grelha (option de la première version, « grelha em S », retirée avec le
    /// motif Adaptativo puis rétablie) : chaque rue entre deux carrefours devient une courbe, les
    /// carrefours ne bougent pas. En S, la tangente tourne du même angle aux deux bouts de chaque
    /// rue : les rues d'une même ligne s'enchaînent sans cassure, en vagues régulières.
    /// </summary>
    public static partial class GridGenerator
    {
        /// <summary>Décalage latéral maximal des points de contrôle, en fraction de la longueur de la rue, à 100 %.</summary>
        public const float MaxCurveBulgeFraction = 0.12f;

        /// <summary>
        /// Rend courbes les rues droites de la grille (ni impasses, ni avenue, ni rotonde, ni chemins) :
        /// points de contrôle à 1/3 et 2/3 de la rue, décalés sur le côté de curvature % × 12 % de sa
        /// longueur, du même côté (arc) ou de côtés opposés (S). Le jeu refait la courbe depuis les
        /// tangentes (RoadSegmentDef.IsArc, NetUtils.FitCurve).
        /// </summary>
        internal static void ApplyGridCurvature(List<RoadSegmentDef> segments, float curvature, CurveStyle style)
        {
            if (curvature <= 0f)
            {
                return;
            }
            float fraction = math.min(curvature, 100f) / 100f * MaxCurveBulgeFraction;
            for (int i = 0; i < segments.Count; i++)
            {
                RoadSegmentDef s = segments[i];
                if (s.IsArc || s.IsCulDeSacEnd || s.IsLocal || s.IsAvenue || s.IsRoundabout || s.IsPedestrian)
                {
                    continue;
                }
                float3 chord = s.End - s.Start;
                float length = math.length(chord.xz);
                if (length < 1f)
                {
                    continue;
                }
                float2 dir = chord.xz / length;
                float3 side = new float3(-dir.y, 0f, dir.x) * (length * fraction);
                float3 b = s.Start + chord / 3f + side;
                float3 c = s.Start + chord * (2f / 3f) + (style == CurveStyle.SCurve ? -side : side);
                s.IsArc = true;
                s.StartTangent = math.normalizesafe(b - s.Start);
                s.EndTangent = math.normalizesafe(s.End - c);
                segments[i] = s;
            }
        }
    }
}
