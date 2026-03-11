using UnityEngine;

public class CrossGizmo : MonoBehaviour
{
    /// <summary>
    /// Draw 2d cross.
    /// </summary>
    /// <param name="center">Point to point</param>
    /// <param name="normal">Normal of the cross</param>
    /// <param name="size">Lenght of the arrow</param>
    public static void Draw2D(Vector3 center, Vector3 normal, float size, Material material = default, Color color = default)
    {
        if (material == default)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.PushMatrix();

        Matrix4x4 m = default;

        if (normal != default)
            m = Matrix4x4.TRS(center, Quaternion.LookRotation(normal), Vector3.one);
        else
            m = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);

        GL.MultMatrix(m);

        material.SetPass(0);

        GL.Begin(GL.LINES);
        {
            GL.Color(color);
            Vector3 start = -Vector3.right * size;
            Vector3 end = Vector3.right * size;
            GL.Vertex(start);
            GL.Vertex(end);

            start = -Vector3.up * size;
            end = Vector3.up * size;
            GL.Vertex(start);
            GL.Vertex(end);
        }
        GL.End();

        GL.PopMatrix();
    }

    public static void Draw2D(Vector3 center, Vector3 normal, float size, Color color)
    {
        Draw2D(center, normal, size, GizmoDrawer.ModifiableMaterial, color);
    }

    /// <summary>
    /// Draw 3d cross.
    /// </summary>
    /// <param name="center">Point to point</param>
    /// <param name="normal">Normal of the cross</param>
    /// <param name="size">Lenght of the arrow</param>
    public static void Draw3D(Vector3 center, float size, Material material = default, Vector3 normal = default, Vector3 forward = default, Color color = default)
    {
        GL.PushMatrix();

        Matrix4x4 m = default;

        if (normal != default)
        {
            m = Matrix4x4.TRS(center, Quaternion.LookRotation(forward, normal), Vector3.one);
        }
        else
        {
            m = Matrix4x4.TRS(center, Quaternion.identity, Vector3.one);
        }

        GL.MultMatrix(m);

        if (material == default)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.Begin(GL.LINES);
        {
            GL.Color(color);
            Vector3 start = -Vector3.right * size;
            Vector3 end = Vector3.right * size;
            GL.Vertex(start);
            GL.Vertex(end);

            start = -Vector3.up * size;
            end = Vector3.up * size;
            GL.Vertex(start);
            GL.Vertex(end);

            start = -Vector3.forward * size;
            end = Vector3.forward * size;
            GL.Vertex(start);
            GL.Vertex(end);
        }
        GL.End();

        GL.PopMatrix();
    }

    public static void Draw3D(Vector3 center, float size, Color color, Vector3 normal = default, Vector3 forward = default)
    {
        Draw3D(center, size, GizmoDrawer.ModifiableMaterial, normal, forward, color);
    }
}
