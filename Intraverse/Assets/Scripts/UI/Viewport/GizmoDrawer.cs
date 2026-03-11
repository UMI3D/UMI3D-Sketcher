using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using inetum.unityUtils;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// This class is used to display the gizmo which enables users to scale/rotate and translate objects
/// It also allows developers to draw gizmo for their components.
/// </summary>
public class GizmoDrawer : inetum.unityUtils.SingleBehaviour<GizmoDrawer>
{
    [SerializeField]
    [Tooltip("Camera used to draw gizmos")]
    private Camera gizmoCamera;

    private void OnEnable()
    {
        RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
    }

    private void OnDisable()
    {
        RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
    }

    private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera == gizmoCamera)
        {
            if (isDisplayed)
                DrawGizmoLines();

            foreach (Action gizmoFunc in inspectorGizmoToDrawFunctions)
                gizmoFunc();

            foreach (ComponentViewportGizmoDrawer gizmo in sceneGizmoToDrawFunctions.Values)
                gizmo.DrawSceneGizmo();
        }
    }

    #region Custom Component Gizmo

    /// <summary>
    /// Primary material used to display gizmos.
    /// </summary>
    public Material defaultMaterial;

    /// <summary>
    /// Secondary material used to display gizmos.
    /// </summary>
    public Material secondMaterial;

    /// <summary>
    /// Material used to display gizmos. Its color can be customized.
    /// </summary>
    public Material modifiableMaterial;

    /// <summary>
    /// Primary material used to display gizmos.
    /// </summary>
    public static Material DefaultMaterial => Instance.defaultMaterial;

    /// <summary>
    /// Secondary material used to display gizmos.
    /// </summary>
    public static Material SecondMaterial => Instance.secondMaterial;

    /// <summary>
    /// Secondary material used to display gizmos.
    /// </summary>
    public static Material ModifiableMaterial => Instance.modifiableMaterial;

    /// <summary>
    /// List of gizmos to draw. Custom gizmos, generaly used to draw gizmos when a component is selected.
    /// </summary>
    private readonly List<Action> inspectorGizmoToDrawFunctions = new List<Action>();

    /// <summary>
    /// List of scene gizmos to draw.
    /// </summary>
    private readonly Dictionary<int, ComponentViewportGizmoDrawer> sceneGizmoToDrawFunctions = new Dictionary<int, ComponentViewportGizmoDrawer>();

    /// <summary>
    /// Adds an inspector gizmo to draw, these gizmo will only be display while the inspector is selected.
    /// For viewport gizmo, make you inspector inherit from <see cref="ComponentViewportGizmoDrawer"/>.
    /// </summary>
    /// <param name="openGLFunction"></param>
    public static void AddGizmoToDraw(Action openGLFunction)
    {
        Instance.inspectorGizmoToDrawFunctions.Add(openGLFunction);
    }

    /// <summary>
    /// Remove gizmo added with <see cref="AddGizmoToDraw(Action)"/>.
    /// </summary>
    /// <param name="drawer"></param>
    public static void RemoveGizmoToDraw(Action openGLFunction)
    {
        Instance.inspectorGizmoToDrawFunctions.Remove(openGLFunction);
    }

    /// <summary>
    /// Clears all gizmos added by <see cref="AddGizmoToDraw(Action)"/>.
    /// </summary>
    public static void ClearGizmoToDraw()
    {
        Instance.inspectorGizmoToDrawFunctions.Clear();
    }

    /// <summary>
    /// Registers a component which should draws a viewport gizmo.
    /// </summary>
    /// <param name="drawer"></param>
    public static void AddViewportGizmo(int id, ComponentViewportGizmoDrawer drawer)
    {
        if (!Instance.sceneGizmoToDrawFunctions.ContainsKey(id))
            Instance.sceneGizmoToDrawFunctions.Add(id, drawer);
    }

    /// <summary>
    /// Unregisters a component which should draws a viewport gizmo, added previously by <see cref="AddGizmoToDraw(Action)"/>.
    /// </summary>
    /// <param name="drawer"></param>
    public static void RemoveViewportGizmo(int id)
    {
        if (Instance.sceneGizmoToDrawFunctions.ContainsKey(id))
        {
            Instance.sceneGizmoToDrawFunctions[id].Clear();
            Instance.sceneGizmoToDrawFunctions.Remove(id);
        }
    }

    /// <summary>
    /// Updates gizmo data.
    /// </summary>
    /// <param name="component"></param>
    public static void UpdateViewportGizmo(AssetGraphPanel panel, AbstractComponent component)
    {
        if (Instance.sceneGizmoToDrawFunctions.ContainsKey(component.id))
            Instance.sceneGizmoToDrawFunctions[component.id].UpdateData(panel, component.GetInformation());
    }

    public static void ResetViewportGizmos()
    {
        Instance.sceneGizmoToDrawFunctions.Values.ForEach(g => g.Clear());
        Instance.sceneGizmoToDrawFunctions.Clear();
    }

    #endregion

    #region Translation/Scale/Rotation Gizmo

    #region Fields

    public Material matX;
    public Material matY;
    public Material matZ;
    public Material previewMat;

    public float arrowLineLenght;
    public float arrowLenght;
    public float arrowBaseLenght;
    public float circleRadius;

    public static bool isDisplayed = false;

    private Vector3 position = Vector3.zero;
    private Quaternion rotation = Quaternion.identity;
    private Vector3 scale = Vector3.one;

    private Vector3 hoveredAxis = Vector3.zero; // 0 : no selected. 1 : Hovered. Order : (x, y, z).
    private Vector3 rotatingAxis = Vector3.zero;

    private Vector3 translationDOF;

    #endregion

    #region Getter/Setter

    /// <summary>
    /// Sets the position of the gizmo
    /// </summary>
    /// <param name="position"></param>
    public static void SetPosition(Vector3 position)
    {
        Instance.position = position;
    }

    /// <summary>
    /// Sets the rotation of the gizmo
    /// </summary>
    /// <param name="rotation"></param>
    public static void SetRotation(Quaternion rotation)
    {
        Instance.rotation = rotation;
    }

    /// <summary>
    /// Sets the scale of the gizmo
    /// </summary>
    /// <param name="scale"></param>
    public static void SetScale(Vector3 scale)
    {
        Instance.scale = scale;
    }

    /// <summary>
    /// Rotates the gizmo
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="z"></param>
    public static void Rotate(float x, float y, float z)
    {
        Instance.rotation *= Quaternion.Euler(x, y, z);
    }

    /// <summary>
    /// Sets the hover status for each axis. 0 = not hovered. 1 = hovered
    /// </summary>
    /// <param name="hovered"></param>
    public static void SetHovered(Vector3 hovered)
    {
        Instance.hoveredAxis = hovered;
    }

    /// <summary>
    /// Sets the current axis use to perform a rotation
    /// </summary>
    /// <param name="rotating"></param>
    public static void SetRotatingAxis(Vector3 rotating)
    {
        Instance.rotatingAxis = rotating;
    }

    /// <summary>
    /// Sets the degrees of freedom for the translation axis. 1 = available axis. 0 = not available
    /// </summary>
    /// <param name="translationDOF"></param>
    public static void SetDOF(Vector3 translationDOF)
    {
        Instance.translationDOF = translationDOF;
    }

    #endregion

    #region Draw methods
    private void DrawGizmoLines()
    {
        GL.PushMatrix();

        //Y
        var m = Matrix4x4.TRS(position, rotation * Quaternion.Euler(0, 0, 0), Vector3.one * scale.y);
        GL.MultMatrix(m);
        if (translationDOF.y == 1)
        {
            if (hoveredAxis.y == 1)
                DrawArrow(previewMat);
            else
                DrawArrow(matY);
        }
        if (rotatingAxis.y == 1)
            DrawCirlce(previewMat, circleRadius, 90);

        //X
        m = Matrix4x4.TRS(position, rotation * Quaternion.Euler(0, 0, -90), Vector3.one * scale.x);
        GL.MultMatrix(m);
        if (translationDOF.x == 1)
        {
            if (hoveredAxis.x == 1)
                DrawArrow(previewMat);
            else
                DrawArrow(matX);
        }
        if (rotatingAxis.x == 1)
            DrawCirlce(previewMat, circleRadius, 90);

        //Z
        m = Matrix4x4.TRS(position, rotation * Quaternion.Euler(0, 90, 90), Vector3.one * scale.z);
        GL.MultMatrix(m);
        if (translationDOF.z == 1)
        {
            if (hoveredAxis.z == 1)
                DrawArrow(previewMat);
            else
                DrawArrow(matZ);
        }
        if (rotatingAxis.z == 1)
            DrawCirlce(previewMat, circleRadius, 90);

        GL.PopMatrix();
    }

    private void DrawArrow(Material mat)
    {
        GL.PushMatrix();
        mat.SetPass(0);

        GL.Begin(GL.LINES);
        GL.Color(Color.red);
        GL.Vertex(Vector3.zero);
        GL.Vertex(Vector3.up * arrowLineLenght);
        GL.End();

        GL.Begin(GL.QUADS);
        GL.Color(Color.red);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.End();

        GL.Begin(GL.TRIANGLES);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.Vertex3(0, arrowLineLenght + arrowLenght, 0);
        GL.End();

        GL.Begin(GL.TRIANGLES);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.Vertex3(0, arrowLineLenght + arrowLenght, 0);
        GL.End();

        GL.Begin(GL.TRIANGLES);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(0, arrowLineLenght + arrowLenght, 0);
        GL.End();

        GL.Begin(GL.TRIANGLES);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, -arrowBaseLenght / 2);
        GL.Vertex3(-arrowBaseLenght / 2, arrowLineLenght, arrowBaseLenght / 2);
        GL.Vertex3(0, arrowLineLenght + arrowLenght, 0);
        GL.End();

        GL.PopMatrix();
    }

    private void DrawCirlce(Material mat, float radius, int nbSegments = 10)
    {
        float deltaAngle = (float)(2 * Mathf.PI) / nbSegments;

        GL.PushMatrix();
        mat.SetPass(0);


        for (int i = 0; i < nbSegments; i++)
        {
            GL.Begin(GL.LINES);
            GL.Vertex(new Vector3(radius * Mathf.Cos(i * deltaAngle), 0, radius * Mathf.Sin(i * deltaAngle)));
            GL.Vertex(new Vector3(radius * Mathf.Cos((i + 1) * deltaAngle), 0, radius * Mathf.Sin((i + 1) * deltaAngle)));
            GL.End();
        }

        GL.PopMatrix();
    }
    #endregion

    #endregion
}
