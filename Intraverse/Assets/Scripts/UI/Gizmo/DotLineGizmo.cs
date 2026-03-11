using UnityEngine;

public static class DotLineGizmo
{
    /// <summary>
    /// Draw a dotted line in the viewport
    /// </summary>
    /// <param name="startPoint"></param>
    /// <param name="endPoint"></param>
    /// <param name="dotWidth"></param>
    /// <param name="spaceWidth"></param>
    public static void DisplayLine(Vector3 startPoint, Vector3 endPoint, float dotWidth = 0.005f, float spaceWidth = 0.005f, Material material = null, Color color = default)
    {
        if (material == null)
            material = color == default ? GizmoDrawer.DefaultMaterial : GizmoDrawer.ModifiableMaterial;

        material.SetPass(0);

        GL.Begin(GL.LINES);
        {
            GL.Color(color);

            int nbOfDots = (int)((endPoint - startPoint).magnitude / (dotWidth + spaceWidth));

            if ((endPoint - startPoint).magnitude - nbOfDots * (dotWidth + spaceWidth) > dotWidth)
                nbOfDots++;

            Vector3 direction = (endPoint - startPoint).normalized;

            for (int i = 0; i < nbOfDots; i++)
            {
                Vector3 start = startPoint + i * (dotWidth + spaceWidth) * direction;
                GL.Vertex(start);
                GL.Vertex(start + direction * dotWidth);
            }
        }

        GL.End();
    }

    /// <summary>
    /// Draw a dotted line in the viewport
    /// </summary>
    /// <param name="startPoint"></param>
    /// <param name="endPoint"></param>
    /// <param name="dotWidth"></param>
    /// <param name="spaceWidth"></param>
    public static void Draw(Vector3 startPoint, Vector3 endPoint, float dotWidth, float spaceWidth, Color color)
    {
        DisplayLine(startPoint, endPoint, dotWidth, spaceWidth, GizmoDrawer.ModifiableMaterial, color);
    }
}
