using UnityEngine;

public static class CircleGizmo
{
    /// <summary>
    /// Draw a circle.
    /// </summary>
    /// <param name="center"></param>
    /// <param name="radius"></param>
    /// <param name="nbOfSegments"> Number of segments used to draw the circle. Minimum 3.</param>
    /// <param name="upward"></param>
    /// <param name="normal"></param>
    /// <param name="material"></param>
    public static void Draw(Vector3 center, float radius, float nbOfSegments, Vector3 upward, Vector3 normal, Material material = default, Color color = default)
    {
        GL.PushMatrix();

        var m = Matrix4x4.TRS(center, Quaternion.LookRotation(normal, upward), Vector3.one);
        GL.MultMatrix(m);

        if (material == default)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        GL.Begin(GL.LINES);
        {
            GL.Color(color);

            float theta = Mathf.Deg2Rad * 360 / nbOfSegments;

            for (int i = 0; i < nbOfSegments; i++)
            {
                Vector3 start = Vector3.right * radius * Mathf.Cos(i * theta) + Vector3.up * radius * Mathf.Sin(i * theta);
                Vector3 end = Vector3.right * radius * Mathf.Cos((i + 1) * theta) + Vector3.up * radius * Mathf.Sin((i + 1) * theta);

                GL.Vertex(start);
                GL.Vertex(end);
            }
        }
        GL.End();

        GL.PopMatrix();
    }

    /// <summary>
    /// Draw a circle.
    /// </summary>
    /// <param name="center"></param>
    /// <param name="radius"></param>
    /// <param name="nbOfSegments"> Number of segments used to draw the circle. Minimum 3.</param>
    /// <param name="upward"></param>
    /// <param name="normal"></param>
    /// <param name="color"></param>
    public static void Draw(Vector3 center, float radius, float nbOfSegments, Vector3 upward, Vector3 normal, Color color)
    {
        Draw(center, radius, nbOfSegments, upward, normal, GizmoDrawer.ModifiableMaterial, color);
    }

    /// <summary>
    /// Draw a part of a circle.
    /// </summary>
    /// <param name="center"></param>
    /// <param name="radius"></param>
    /// <param name="nbOfSegments"></param>
    /// <param name="normal"></param>
    /// <param name="forward"></param>
    /// <param name="material"></param>
    /// <param name="angleRange"></param>
    public static void Draw(Vector3 center, float radius, int nbOfSegments, Vector3 forward, Vector3 normal, Material material = default, float angleRange = 15, bool drawStartAndEndPoints = false, float limitSize = 0.5f, Color color = default)
    {
        GL.PushMatrix();

        var m = Matrix4x4.TRS(center, Quaternion.LookRotation(forward, normal), Vector3.one);
        GL.MultMatrix(m);

        if (material == default)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        float theta = Mathf.Deg2Rad * angleRange / nbOfSegments;
        
        GL.Begin(GL.LINES);
        {
            GL.Color(color);

            for (int i = 0; i < nbOfSegments; i++)
            {
                Vector3 start = Vector3.forward * radius * Mathf.Cos(i * theta) + Vector3.right * radius * Mathf.Sin(i * theta);
                Vector3 end = Vector3.forward * radius * Mathf.Cos((i + 1) * theta) + Vector3.right * radius * Mathf.Sin((i + 1) * theta);

                GL.Vertex(start);
                GL.Vertex(end);

                if (drawStartAndEndPoints)
                {
                    if (i == 0)
                    {
                        Vector3 perpendicular = Quaternion.AngleAxis(90, Vector3.up) * (end - start);
                        GL.Vertex(start + perpendicular * limitSize);
                        GL.Vertex(start - perpendicular * limitSize);
                        GL.Vertex(start + Vector3.up * limitSize * perpendicular.magnitude);
                        GL.Vertex(start - Vector3.up * limitSize * perpendicular.magnitude);
                    }
                    else if (i == nbOfSegments - 1)
                    {
                        Vector3 perpendicular = Quaternion.AngleAxis(90, Vector3.up) * (end - start);
                        GL.Vertex(end + perpendicular * limitSize);
                        GL.Vertex(end - perpendicular * limitSize);
                        GL.Vertex(end + Vector3.up * limitSize * perpendicular.magnitude);
                        GL.Vertex(end - Vector3.up * limitSize * perpendicular.magnitude);
                    }
                }
            }
        }
        GL.End();

        //Draw arrow
        if (drawStartAndEndPoints)
        {
            int i = nbOfSegments - 1;
            Vector3 start = Vector3.forward * radius * Mathf.Cos(i * theta) + Vector3.right * radius * Mathf.Sin(i * theta);
            Vector3 end = Vector3.forward * radius * Mathf.Cos((i + 1) * theta) + Vector3.right * radius * Mathf.Sin((i + 1) * theta);

            Vector3 perpendicular = Quaternion.AngleAxis(30, Vector3.up) * (start - end);
            Vector3 perpendicular2 = Quaternion.AngleAxis(-30, Vector3.up) * (start - end);

            GL.Begin(GL.TRIANGLES);
            {
                GL.Color(color);

                GL.Vertex(end);
                GL.Vertex(end + perpendicular * limitSize);
                GL.Vertex(end + perpendicular2 * limitSize);

                GL.Vertex(end + perpendicular2 * limitSize);
                GL.Vertex(end + perpendicular * limitSize);
                GL.Vertex(end);
            }
            GL.End();
        }



        GL.PopMatrix();
    }

    /// <summary>
    /// Draw a part of a circle.
    /// </summary>
    public static void Draw(Vector3 center, float radius, int nbOfSegments, Vector3 forward, Vector3 normal, float angleRange, Color color, bool drawStartAndEndPoints = false, float limitSize = 0.5f)
    {
        Draw(center, radius, nbOfSegments, forward, normal, GizmoDrawer.ModifiableMaterial, angleRange, drawStartAndEndPoints, limitSize, color);
    }
}
