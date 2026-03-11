using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;

public static class DoubleArrowGizmo
{
    public static void DisplayGizmoAxe(Vector3 localPosition, Vector3 localDirection, int panelIndex = 0)
    {
        GizmoDrawer.DefaultMaterial.SetPass(0);
        GL.Begin(GL.LINES);
        GL.Color(Color.red);

        AssetGraphPanel panel = SketchAPI.CurrentItemsSelected[panelIndex];

        Vector3 position = panel.transform.TransformPoint(localPosition);
        Vector3 direction = localDirection == Vector3.zero ? Vector3.zero : panel.transform.TransformDirection(localDirection).normalized;
        Vector3 localForward = Vector3.zero;
        if (direction.z != 0)
            localForward = new Vector3(1, 1, -(direction.x + direction.y) / direction.z).normalized;
        else
        {
            if (direction.y != 0)
                localForward = new Vector3(1, -direction.x / direction.y, 1).normalized;
            else if (direction.x != 0)
                localForward = new Vector3(-direction.y / direction.x, 1, 1).normalized;
        }

        Vector3 localRight = Vector3.Cross(direction, localForward).normalized;

        //First arrow
        float arrowBase = .1f;
        float arrowLenght = .8f;
        GL.Vertex(position - localForward * arrowBase);
        GL.Vertex(position + localForward * arrowBase);

        GL.Vertex(position + localForward * arrowBase);
        GL.Vertex(position + localForward * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position + localForward * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position + localForward * 2.5f * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position + localForward * 2.5f * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position + direction * arrowLenght);

        GL.Vertex(position + direction * arrowLenght);
        GL.Vertex(position - localForward * 2.5f * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position - localForward * 2.5f * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position - localForward * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position - localForward * arrowBase);
        GL.Vertex(position - localForward * arrowBase + direction * .7f * arrowLenght);

        //SecondArrow
        GL.Vertex(position - localRight * arrowBase);
        GL.Vertex(position + localRight * arrowBase);

        GL.Vertex(position + localRight * arrowBase);
        GL.Vertex(position + localRight * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position + localRight * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position + localRight * 2.5f * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position + localRight * 2.5f * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position + direction * arrowLenght);

        GL.Vertex(position + direction * arrowLenght);
        GL.Vertex(position - localRight * 2.5f * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position - localRight * 2.5f * arrowBase + direction * .7f * arrowLenght);
        GL.Vertex(position - localRight * arrowBase + direction * .7f * arrowLenght);

        GL.Vertex(position - localRight * arrowBase);
        GL.Vertex(position - localRight * arrowBase + direction * .7f * arrowLenght);

        GL.End();
    }

    public static void DisplayGizmoAxe(List<Vector3> localPosition, List<Vector3> localDirection)
    {
        for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
            DisplayGizmoAxe(localPosition[i], localDirection[i], i);
    }
}
