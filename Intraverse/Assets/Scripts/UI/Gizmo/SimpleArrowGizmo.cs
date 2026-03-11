using UnityEngine;

public class SimpleArrowGizmo : MonoBehaviour
{
    /// <summary>
    /// Draw an arrowhead.
    /// </summary>
    /// <param name="center">Apex of the arrowhead.</param>
    /// <param name="direction"></param>
    /// <param name="lenght"></param>
    /// <param name="angle">Apex half angle, in degrees</param>
    public static void Draw(Vector3 center, Vector3 direction, float lenght, float angle, bool isFilled, Material material = null, Color color = default)
    {
        if (material == null)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.PushMatrix();

        var m = Matrix4x4.TRS(center, direction != Vector3.zero ? Quaternion.LookRotation(direction) : Quaternion.identity, Vector3.one);
        GL.MultMatrix(m);

        if (!isFilled)
        {
            GL.Begin(GL.LINES);
            GL.Color(color);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) + Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) - Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);

            GL.End();
        }
        else
        {
            GL.Begin(GL.TRIANGLES);
            GL.Color(color);

            GL.Vertex(Vector3.zero);
            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) + Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);
            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) - Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);

            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) - Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);
            GL.Vertex((-Vector3.forward * Mathf.Cos(angle * Mathf.Deg2Rad) + Vector3.right * Mathf.Sin(angle * Mathf.Deg2Rad)) * lenght);
            GL.Vertex(Vector3.zero);

            GL.End();
        }

        GL.PopMatrix();
    }

    /// <summary>
    /// Draw an arrowhead.
    /// </summary>
    /// <param name="center">Apex of the arrowhead.</param>
    /// <param name="direction"></param>
    /// <param name="lenght"></param>
    /// <param name="angle">Apex half angle, in degrees</param>
    public static void Draw(Vector3 center, Vector3 direction, float length, float angle, bool isFilled, Color color)
    {
        Draw(center, direction, length, angle, isFilled, GizmoDrawer.ModifiableMaterial, color);
    }

    /// <summary>
    /// Draw an complete arrow.
    /// </summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="angle">Half apex angle of the arrowhead.</param>
    /// <param name="isFilled"></param>
    /// <param name="color"></param>
    /// <param name="arrowSidesLength">Length of the arrowhead sides.</param>
    public static void DrawFullArrow(Vector3 start, Vector3 end, float angle, bool isFilled, Color color, float arrowSidesLength = default)
    {
        if (arrowSidesLength <= 0)
            arrowSidesLength = (1f / 3f) * (end - start).magnitude * Mathf.Cos(angle * Mathf.Deg2Rad); // default value for arrow sides length, that scale with length

        LineGizmo.Draw(start, end, color);
        Draw(end, (end - start).normalized, arrowSidesLength, angle, isFilled, color);
    }
}