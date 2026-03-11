using UnityEngine;

public static class TriangleGizmo
{
    /// <summary>
    /// Draw a triangle.
    /// </summary>
    /// <param name="apexPosition"></param>
    /// <param name="direction"></param>
    /// <param name="normal"></param>
    /// <param name="baseLength"></param>
    /// <param name="height"></param>
    /// <param name="isFilled"></param>
    /// <param name="material"></param>
    /// <param name="color"></param>
    public static void Draw(Vector3 apexPosition, Vector3 direction, Vector3 normal, float baseLength, float height, bool isFilled, Material material = null, Color color = default)
    {
        if (material == null)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.PushMatrix();

        var m = Matrix4x4.TRS(apexPosition, Quaternion.LookRotation(direction, normal), Vector3.one);
        GL.MultMatrix(m);

        float apexHalfAngle = Mathf.Atan2(baseLength / 2f, height);
        float hypothenuseLength = Mathf.Sqrt((baseLength * baseLength) / 4f + height * height);

        if (!isFilled)
        {
            GL.Begin(GL.LINES);
            GL.Color(color);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) + Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) - Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);

            GL.End();
        }
        else
        {
            GL.Begin(GL.TRIANGLES);
            GL.Color(color);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) + Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);
            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) - Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);

            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) - Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);
            GL.Vertex((-Vector3.forward * Mathf.Cos(apexHalfAngle) + Vector3.right * Mathf.Sin(apexHalfAngle)) * hypothenuseLength);
            GL.Vertex(Vector3.zero);

            GL.End();
        }

        GL.PopMatrix();
    }

    /// <summary>
    /// Draw a triangle.
    /// </summary>
    /// <param name="apexPosition"></param>
    /// <param name="direction"></param>
    /// <param name="normal"></param>
    /// <param name="baseLength"></param>
    /// <param name="height"></param>
    /// <param name="isFilled"></param>
    /// <param name="color"></param>
    public static void Draw(Vector3 apexPosition, Vector3 direction, Vector3 normal, float baseLength, float height, bool isFilled, Color color)
    {
        Draw(apexPosition, direction, normal, baseLength, height, isFilled, GizmoDrawer.ModifiableMaterial, color);
    }
}
