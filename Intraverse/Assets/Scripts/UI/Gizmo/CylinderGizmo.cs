using UnityEngine;

/// <summary>
/// Helper class to draw cylinder gizmos.
/// </summary>
public static class CylinderGizmo
{
    /// <summary>
    /// Draw a cylinder.
    /// </summary>
    /// <param name="baseCenter"></param>
    /// <param name="radius"></param>
    /// <param name="height"></param>
    /// <param name="color"></param>
    /// <param name="nbOfLines"></param>
    public static void Draw(Vector3 baseCenter, float radius, float height, int nbOfLines = 10, int nbOfSegments = 100, Color color = default)
    {
        CircleGizmo.Draw(baseCenter, radius, nbOfSegments, Vector3.up, Vector3.up, color);
        CircleGizmo.Draw(baseCenter + Vector3.up * height, radius, nbOfSegments, Vector3.up, Vector3.up, color);

        for (int i = 0; i < nbOfLines; i++)
        {
            float angle = 2 * Mathf.PI * i / nbOfLines;
            Vector3 lineStartPositionOnCircle = radius * (Mathf.Cos(angle) * Vector3.forward + Mathf.Sin(angle) * Vector3.left);
            DotLineGizmo.DisplayLine(baseCenter + lineStartPositionOnCircle,
                                     baseCenter + lineStartPositionOnCircle + Vector3.up * height,
                                     material: GizmoDrawer.ModifiableMaterial, color: color);
        }
    }
}