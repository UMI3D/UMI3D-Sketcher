using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [SerializeField]
    private Camera cam;

    [Header("Display settings")]
    [SerializeField]
    [Tooltip("The grid won't be rendered if the camera is closer to the grid than clipStart distance")]
    private float clipStart = .01f;
    [Tooltip("The grid won't be rendered if the camera is farther to the grid than clipEnd distance")]
    [SerializeField]
    private float clipEnd = 150.0f;

    [Space]
    [Header("Grid settings")]
    [SerializeField]
    private Material gridMaterial;
    [SerializeField]
    public Material xAxisMat;
    [SerializeField]
    public Material zAxisMat;
    [SerializeField]
    private float gridSize = 1.0f;
    [SerializeField]
    private int nbOfGridLevels;
    [SerializeField]
    private Color colorGrid1;
    [SerializeField]
    private Color colorGrid2;

    private Material currentXAxisMat = null;
    public Material CurrentXAxisMat => this.currentXAxisMat;

    private Material currentZAxisMat = null;
    public Material CurrentZAxisMat => this.currentZAxisMat;

    private int gridCount = 0; // Number of grids to draw on each side of the look position(half size)
    private List<Material> materials;
    private readonly List<MeshFilter> gridMeshes = new();
    private Ray ray;
    private float rayDist;
    private Vector3 lookPosition;
    private Plane world = new(Vector3.up, Vector3.zero); //world plane to draw the grid on

    private bool isGridRendered = true;

    private void Start()
    {
        this.materials = new List<Material>();
        for (int i = 0; i < this.nbOfGridLevels; i++)
        {
            var mat = new Material(this.gridMaterial);
            if (i % 2 == 0)
                mat.SetColor("_Color", this.colorGrid1);
            else
                mat.SetColor("_Color", this.colorGrid2);

            mat.SetFloat("_MaxVisDistance", Mathf.Pow(10, i + 2) / 2);

            this.materials.Add(mat);

            var obj = new GameObject("Grid_" + i);
            obj.transform.SetParent(this.transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
            this.gridMeshes.Add(obj.AddComponent<MeshFilter>());
            MeshRenderer renderer = obj.AddComponent<MeshRenderer>();
            renderer.material = mat;
        }

        ComputeCameraCenter();
        DrawGrid();

        DrawAxis();
    }

    public void SetupAxisMaterials()
    {
        if (this.currentXAxisMat == null)
        {
            this.currentXAxisMat = new Material(this.xAxisMat);
            this.currentZAxisMat = new Material(this.zAxisMat);
        }
    }

    private void DrawAxis()
    {
        int[] indices = new int[] { 0, 1 };

        SetupAxisMaterials();

        //Xaxis
        var xAxisObj = new GameObject("Grid_X_Axis");
        xAxisObj.transform.SetParent(this.transform);
        xAxisObj.transform.localPosition = Vector3.zero;
        xAxisObj.transform.position = xAxisObj.transform.position + Vector3.up * 0.001f;
        xAxisObj.transform.localRotation = Quaternion.identity;
        xAxisObj.transform.localScale = Vector3.one;
        MeshFilter xMeshFilter = xAxisObj.AddComponent<MeshFilter>();
        MeshRenderer xMeshRenderer = xAxisObj.AddComponent<MeshRenderer>();
        xMeshRenderer.material = this.currentXAxisMat;

        var xMesh = new Mesh();
        var xVertices = new Vector3[] { new(-this.gridCount * this.gridSize * 2, 0, 0), new(this.gridCount * this.gridSize * 2, 0, 0) };
        xMesh.vertices = xVertices;
        xMesh.SetIndices(indices, MeshTopology.Lines, 0);
        xMeshFilter.mesh = xMesh;

        //Zaxis
        var zAxisObj = new GameObject("Grid_Z_Axis");
        zAxisObj.transform.SetParent(this.transform);
        zAxisObj.transform.localPosition = Vector3.zero;
        zAxisObj.transform.position = zAxisObj.transform.position + Vector3.up * 0.001f;
        zAxisObj.transform.localRotation = Quaternion.identity;
        zAxisObj.transform.localScale = Vector3.one;
        MeshFilter zMeshFilter = zAxisObj.AddComponent<MeshFilter>();
        MeshRenderer zMeshRenderer = zAxisObj.AddComponent<MeshRenderer>();
        zMeshRenderer.material = this.currentZAxisMat;

        var zMesh = new Mesh();
        var zVertices = new Vector3[] { new(0, 0, -this.gridCount * this.gridSize * 2), new(0, 0, this.gridCount * this.gridSize * 2) };
        zMesh.vertices = zVertices;
        zMesh.SetIndices(indices, MeshTopology.Lines, 0);
        zMeshFilter.mesh = zMesh;
    }

    // Update is called once per frame
    private void Update()
    {
        ComputeCameraCenter();

        CenterGrid();
    }

    private void ComputeCameraCenter()
    {
        this.ray = this.cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        this.world.Raycast(this.ray, out this.rayDist);
        this.lookPosition = this.ray.GetPoint(this.rayDist);

        this.gridCount = (int)(3.8f * this.rayDist + 21.5f);

        if ((this.rayDist < this.clipStart) || (this.rayDist > this.clipEnd))
            this.isGridRendered = false;
        else
            this.isGridRendered = true;
    }

    private void CenterGrid()
    {
        if (Vector3.Angle(this.cam.transform.forward, Vector3.ProjectOnPlane(this.cam.transform.forward, Vector3.up)) > 8)
        {
            for (int i = 0; i < this.gridMeshes.Count; i++)
            {
                var center = new Vector3(Round(this.lookPosition.x, 1, i), 0, Round(this.lookPosition.z, 1, i));
                this.gridMeshes[i].transform.position = center;
            }
        }
    }

    private void DrawGrid()
    {
        if (!this.isGridRendered)
            return;

        for (int i = 0; i < this.nbOfGridLevels; i++)
        {
            if (this.rayDist > Mathf.Pow(10, i + 2) || this.rayDist < Mathf.Pow(10, i - 1))
            {
                this.gridMeshes[i].mesh = null;
            }
            else
            {
                DrawGrid(i, this.gridCount, this.gridSize * Mathf.Pow(10, i), this.materials[i]);
            }
        }
    }

    private void DrawGrid(int j, int _gridCount, float _gridSize, Material _gridMaterial)
    {
        var rounedPos = new Vector3(Round(this.lookPosition.x, _gridSize), 0, Round(this.lookPosition.z, _gridSize));

        var mesh = new Mesh();
        var indices = new List<int>();
        var vertices = new List<Vector3>();
        int k = 0;

        //Gridlines
        for (int i = -_gridCount; i < _gridCount + 1; i++)
        {
            //xlines
            indices.Add(k);
            k++;
            vertices.Add(rounedPos + new Vector3(i * _gridSize, 0, _gridCount * _gridSize));
            indices.Add(k);
            k++;
            vertices.Add(rounedPos + new Vector3(i * _gridSize, 0, -_gridCount * _gridSize));

            // z lines
            indices.Add(k);
            k++;
            vertices.Add(rounedPos + new Vector3(_gridCount * _gridSize, 0, i * _gridSize));
            indices.Add(k);
            k++;
            vertices.Add(rounedPos + new Vector3(-_gridCount * _gridSize, 0, i * _gridSize));

        }

        mesh.vertices = vertices.ToArray();
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        this.gridMeshes[j].mesh = mesh;
    }

    private float Round(float x, float gridSize, int i = 1)
    {
        return Mathf.Round(x / (gridSize * Mathf.Pow(10, i))) * (gridSize * Mathf.Pow(10, i));
    }
}
