using UnityEngine;

public static class BoxGizmo
{
    /// <summary>
    /// Draw a box in the view port
    /// </summary>
    /// <param name="transform">Used for rotation</param>
    /// <param name="center"></param>
    /// <param name="size"></param>
    /// <param name="color"></param>
    /// <param name="material"></param>
    public static void DisplayBox(Transform transform, Vector3 center, Vector3 size, Color color = default, Material material = null)
    {
        if (material == null)
            material = GizmoDrawer.DefaultMaterial;

        material.SetPass(0);

        LineGizmo.Draw(center - transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2,
            center - transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center - transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2,
            center - transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center - transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2,
            center - transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center - transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2,
            center - transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        //Top
        LineGizmo.Draw(center + transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2,
            center + transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2,
            center + transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2,
            center + transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2,
            center + transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        //Edges
        LineGizmo.Draw(center + transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2,
            center - transform.up * size.y / 2 - transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2,
            center - transform.up * size.y / 2 + transform.right * size.x / 2 - transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2,
            center - transform.up * size.y / 2 + transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
        LineGizmo.Draw(center + transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2,
            center - transform.up * size.y / 2 - transform.right * size.x / 2 + transform.forward * size.z / 2, material, color);
    }

    /// <summary>
    /// Draw a box in the view port
    /// </summary>
    /// <param name="transform">Used for rotation</param>
    /// <param name="center"></param>
    /// <param name="size"></param>
    /// <param name="color"></param>
    public static void DisplayBox(Transform transform, Vector3 center, Vector3 size, Color color)
    {
        DisplayBox(transform, center, size, color, GizmoDrawer.ModifiableMaterial);
    }
}
