using UnityEngine;

public static class LineGizmo
{
    /// <summary>
    /// Draw a line in the viewport.
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="material"></param>
    /// <param name="color"></param>
    public static void Draw(Vector3 start, Vector3 end, Material material = null, Color color = default)
    {
        if (material == null)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.Begin(GL.LINES);
        {
            GL.Color(color);

            GL.Vertex(start);
            GL.Vertex(end);
        }

        GL.End();
    }

    /// <summary>
    /// Draw a line in the viewport.
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="color"></param>
    public static void Draw(Vector3 start, Vector3 end, Color color)
    {
        Draw(start, end, GizmoDrawer.ModifiableMaterial, color);
    }

    public static Vector3 FindPerpendicularVector(Vector3 v)
    {
        if (v.z != 0)
        {
            return new Vector3(1, 1, -(v.x + v.y) / v.z).normalized;
        }
        else if (v.x != 0)
        {
            return new Vector3(-v.y / v.x, 1, 1).normalized;
        }
        else if (v.y != 0)
        {
            return new Vector3(1, 0, 0).normalized;
        }
        else
        {
            return Vector3.zero;
        }
    }
}
