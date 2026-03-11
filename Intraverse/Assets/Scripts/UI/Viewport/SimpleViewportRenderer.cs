using DigitalTwinMaker.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class SimpleViewportRenderer : AbstractViewportRenderer
    {
        #region Fields

        private readonly Renderer renderer;

        /// <summary>
        /// If the object is composed by more than 1 submmesh, a copy with all submeshes merged is created.
        /// This renderer is the one linked with the copy
        /// </summary>
        private MeshRenderer subRenderer;

        /// <summary>
        /// Mesh filter associated to <see cref="subRenderer"/>.
        /// </summary>
        private MeshFilter subRendererMeshFilter;

        private readonly Collider collider;

        private readonly Material[] defaultMaterials;

        #endregion

        #region Methods

        public SimpleViewportRenderer(Renderer rend, AssetGraphPanel panel)
        {
            if (rend != null && rend.enabled) //The case when rend == null is used to handle a bug
            {
                renderer = rend;
                defaultMaterials = renderer.sharedMaterials.ToArray();

                //Makes this object clickable
                ClickableObject clickable = renderer.gameObject.AddComponent<ClickableObject>();
                clickable.panel = panel;

                if (renderer.gameObject.TryGetComponent<MeshCollider>(out MeshCollider c))
                {
                    collider = c;
                }
                else if (renderer is SkinnedMeshRenderer skinnedMesh)
                {
                    MergeSubMeshes(skinnedMesh.sharedMesh);
                    TrackBones(skinnedMesh);

                    if (subRenderer != null)
                    {
                        collider = subRenderer.gameObject.AddComponent<MeshCollider>();
                        GameObject.Destroy(clickable);
                        clickable = subRenderer.gameObject.AddComponent<ClickableObject>();
                        clickable.panel = panel;
                    }
                    else
                    {
                        collider = renderer.gameObject.AddComponent<BoxCollider>();
                    }
                }
                else if (renderer.gameObject.GetComponent<MeshFilter>() != null && (renderer.gameObject.GetComponent<MeshFilter>().sharedMesh?.isReadable ?? false))
                {
                    collider = renderer.gameObject.AddComponent<MeshCollider>();
                }
                else
                {
                    collider = renderer.gameObject.AddComponent<BoxCollider>();

                    SketchAPI.Log($"3D Object: {renderer.gameObject.name} - Hierarchical Name: {panel.GetData().Label}.The object's mesh was not accessible. The object's collider has been automatically changed to a box type.Collisions with this object may not work as intended.", LOG_SEVERITY.Medium);
                }

                renderer.gameObject.layer = SelectionController.DefaultObjectMask;

                MeshFilter filter = rend.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null && filter.sharedMesh.subMeshCount > 1)
                    MergeSubMeshes(filter.sharedMesh);

            }
            else
            {
                Debug.LogWarning(panel.GetName() + " has no enabled renderer");
            }

            if (Application.isBatchMode)
            {
                try
                {
                    if (renderer != null)
                        renderer.enabled = false;

                    if (subRenderer != null)
                        subRenderer.enabled = false;
                }
                catch (Exception e)
                {
                    Debug.LogError("Couldn't disable renderer.\n" + e.StackTrace);
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override Bounds GetBounds()
        {
            return renderer != null ? renderer.bounds : default(Bounds);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Highlight()
        {
            if (!isHighlight && renderer != null)
            {
                isHighlight = true;
                renderer.gameObject.layer = SelectionController.SelectionOutlineMask;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnHighlight()
        {
            if (isHighlight && renderer != null)
            {
                isHighlight = false;
                renderer.gameObject.layer = SelectionController.DefaultObjectMask;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Preview()
        {
            if (!isHovered && renderer != null)
            {
                isHovered = true;
                renderer.gameObject.layer = SelectionController.HoverOutlineMask;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void UnPreview()
        {
            if (isHovered && renderer != null)
            {
                isHovered = false;
                renderer.gameObject.layer = SelectionController.DefaultObjectMask;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="mat"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void ApplyMaterial(Renderer r, Material mat, bool notOverrideHighlight = false)
        {
            if (r == null)
                return;

            var materials = r.sharedMaterials.ToList();

            materials.Add(mat);
            r.materials = materials.ToArray();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void ApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {
            if (r == null)
                return;

            var mats = r.sharedMaterials.ToList();

            mats.AddRange(materials);
            r.materials = mats.ToArray();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="mat"></param>
        /// <param name="notOverrideHighlight"></param>
        protected override void UnApplyMaterial(Renderer r, Material mat, bool notOverrideHighlight = false)
        {
            if (r == null)
                return;

            var materials = r.sharedMaterials.ToList();

            materials.Remove(mat);
            r.materials = materials.ToArray();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="r"></param>
        /// <param name="notOverrideHighlight"></param>
        /// <param name="materials"></param>
        protected override void UnApplyMaterials(Renderer r, bool notOverrideHighlight, params Material[] materials)
        {
            if (r == null)
                return;

            var mats = r.sharedMaterials.ToList();

            foreach (Material m in materials)
            {
                if (!mats.Remove(m))
                {
                    //Debug.LogWarning("Impossible to remove " + m);
                }
            }

            r.materials = mats.ToArray();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="isIsolated"></param>
        public override void Display(bool value, bool isIsolated = false)
        {
            if (renderer != null && !Application.isBatchMode)
            {
                renderer.enabled = value;

                MakeObjectSelectable(value && !isIsolated);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="materialOverriders"></param>
        public override void SetMaterialsOverrider(List<MaterialOverrider> materialOverriders)
        {
            SetMaterialsOverrider(materialOverriders, defaultMaterials.ToArray());
        }

        private string ColorToString(Color? color) 
        { 
            return color == null ? "NULL" : $"({color?.r},{color?.g},{color?.b},{color?.a})"; 
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="materialOverridersSource"></param>
        /// <param name="materials"></param>
        private void SetMaterialsOverrider(List<MaterialOverrider> materialOverridersSource, Material[] materials)
        {
            if (renderer == null)
                return;

            if (materialOverridersSource == null || materialOverridersSource.Count() < 1)
            {
                renderer.materials = materials;
            }
            else
            {
                var materialOverriders = new List<MaterialOverrider>(materialOverridersSource);
                MaterialMemory.GetMaterialFromMaterialSO(materialOverriders[0]?.newMaterial,
                   (material) =>
                   {
                       if (materialOverriders.Count > 0)
                       {
                           if (material != default)
                           {
                               if (materialOverriders[0].overidedMaterials.Contains("ANY_mat"))
                               {
                                   OverrideMaterial(renderer, material, materials, defaultMaterials, (s) => true);
                               }
                               else
                               {
                                   foreach (string matKey in materialOverriders[0].overidedMaterials)
                                   {
                                       OverrideMaterial(renderer, material, materials, defaultMaterials, (s) => s.Equals(matKey) || (s.Equals(matKey + " (Instance)")));
                                   }
                               }
                           }

                           materialOverriders.RemoveAt(0);
                       }

                       SetMaterialsOverrider(materialOverriders, materials);
                   }
               );
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="renderer"></param>
        /// <param name="newMat"></param>
        /// <param name="mats"></param>
        /// <param name="oldMats"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        private void OverrideMaterial(Renderer renderer, Material newMat, Material[] mats, Material[] oldMats, Func<string, bool> filter)
        {
            int count = mats.Count();

            for (int i = 0; i < count; i++)
            {
                if (filter(mats[i].name) || (oldMats != null && oldMats[i] != null && filter(oldMats[i].name)))
                {
                    mats[i] = newMat;
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="value"></param>
        public override void MakeObjectSelectable(bool value)
        {
            collider.enabled = value;
        }

        /// <summary>
        ///  Creates a copy of the mesh, with all submeshes merged for the outline.
        /// </summary>
        /// <param name="mesh"></param>
        private void MergeSubMeshes(Mesh mesh)
        {
            if (mesh == null || mesh.subMeshCount <= 1 || !mesh.isReadable)
                return;

            try
            {
                var go = new GameObject(renderer.gameObject.name + "-subrenderer")
                {
                    layer = SelectionController.DefaultObjectMask
                };
                go.transform.SetParent(renderer.transform);
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;

                subRendererMeshFilter = go.AddComponent<MeshFilter>();
                var subMesh = (Mesh)GameObject.Instantiate(mesh);

                var triangles = new List<int>();

                for (int i = 0; i < subMesh.subMeshCount; i++)
                {
                    var t = new List<int>();

                    subMesh.GetTriangles(t, i);
                    triangles.AddRange(t);
                }

                subMesh.subMeshCount = 1;
                subMesh.SetTriangles(triangles, 0);

                subRendererMeshFilter.mesh = subMesh;
                subRenderer = go.AddComponent<MeshRenderer>();
                subRenderer.sharedMaterials = new Material[0];
            }
            catch (Exception e)
            {
                Debug.LogError("Error while trying to merge all submeshes of " + mesh.name + " : " + e);
            }
        }

        private Coroutine trackBoneCoroutine;

        /// <summary>
        /// Tracks each bone of the skinned mesh to rebake the mesh used for the outline if a bone has moved.
        /// </summary>
        /// <param name="skinMesh"></param>
        private void TrackBones(SkinnedMeshRenderer skinMesh)
        {
            Transform[] bones = skinMesh.bones;

            foreach (Transform bone in bones)
                bone.hasChanged = false;

            trackBoneCoroutine = UIManager.StartCoroutine(TrackBoneCoroutine(bones, skinMesh));
        }

        /// <summary>
        /// Coroutine associate do <see cref="TrackBones(SkinnedMeshRenderer)"/>.
        /// </summary>
        /// <param name="bones"></param>
        /// <param name="skinMesh"></param>
        /// <returns></returns>
        private IEnumerator TrackBoneCoroutine(Transform[] bones, SkinnedMeshRenderer skinMesh)
        {
            var wait = new WaitForSeconds(1 / 10f);

            while (true)
            {
                bool needRebake = false;

                foreach (Transform bone in bones)
                {
                    if (bone.hasChanged)
                    {
                        bone.hasChanged = false;
                        needRebake = true;
                        break;
                    }
                }

                if (needRebake)
                {
                    ReBakeSubRendererMesh(skinMesh);
                }

                yield return wait;
            }
        }

        private void ReBakeSubRendererMesh(SkinnedMeshRenderer skinMesh)
        {
            if (subRendererMeshFilter == null)
                return;

            GameObject.Destroy(subRendererMeshFilter.mesh);

            var subMesh = new Mesh();
            skinMesh.BakeMesh(subMesh);

            var triangles = new List<int>();

            for (int i = 0; i < subMesh.subMeshCount; i++)
            {
                var t = new List<int>();

                subMesh.GetTriangles(t, i);
                triangles.AddRange(t);
            }

            subMesh.subMeshCount = 1;
            subMesh.SetTriangles(triangles, 0);

            subRendererMeshFilter.mesh = subMesh;

            if (collider is MeshCollider meshCollider)
                meshCollider.sharedMesh = subMesh;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Clear()
        {
            if (trackBoneCoroutine != null)
            {
                UIManager.StopCoroutine(trackBoneCoroutine);
            }
        }

        #endregion
    }
}