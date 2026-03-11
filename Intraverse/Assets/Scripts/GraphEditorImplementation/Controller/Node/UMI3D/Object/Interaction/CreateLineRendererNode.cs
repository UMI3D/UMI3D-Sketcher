using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Create Line")]
    public class CreateLineRendererNode : AbstractUMI3DNodeController
    {
        GraphAnchor material, thickness, positions;
        GraphAnchor line;

        private GameObject eventGameObject;
        private UMI3DLineRenderer lineRenderer;

        public CreateLineRendererNode(IGraphController controller, ITransactionDispatcher transactionDispatcher)
            : base(controller, transactionDispatcher)
        {
            CreateInteraction();
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create a drawing interaction that can be added to " + GraphEditorName.umi3dNodeName + " or tool.";
            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Material", typeof(MaterialSO))
                    .Tooltip("Material of the Line")
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.material),
                CreateValueInAnchor("Thickness", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Color of the Line")
                    .DefaultValue(0.1f)
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.thickness),
                CreateValueInAnchor("Positions", typeof(IEnumerable<Vector3>))
                    .ValueInteractable()
                    .Tooltip("Collection of point composing the line")
                    .DefaultValue(null)
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.positions)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Line", typeof(UMI3DLineRenderer))
                    .Tooltip("Interaction created")
                    .Build(out this.line)
            };
        }

        private void ApplyMaterialProperties(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            ApplyMaterialProperties(true);
        }

        private void ApplyMaterialProperties(bool sendTransaction)
        {
            if (this.GraphController.Context is null)
                return;

            MaterialSO color = GraphObjectConverter.TryConvert<MaterialSO>(this.material.Value);
            if (color != null)
            {
                this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.objectMaterialsOverrided.SetValue(true), sendTransaction);
                this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.objectMaterialOverriders.SetValue(new() { new MaterialOverrider() { overrideAllMaterial = true, newMaterial = color } }), sendTransaction);
            }

            float thickness = GraphObjectConverter.TryConvert<float>(this.thickness.Value);
            this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.objectStartWidth.SetValue(thickness), sendTransaction);
            this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.objectEndWidth.SetValue(thickness), sendTransaction);

            IEnumerable<Vector3> positions = GraphObjectConverter.TryConvert<IEnumerable<Vector3>>(this.positions.Value) ?? new List<Vector3>();
            if (positions != null)
                this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.objectPositions.SetValue(positions.ToList()), sendTransaction);
        }

        private void CreateInteraction()
        {
            if (this.GraphController.Context is null)
                return;

            this.eventGameObject = new GameObject("CreateLineRendererNode-" + this.Inputs[1].Value?.ToString() + "-" + (this.GraphController.Context as MonoBehaviour)?.name);
            UMI3DScene scene = Object.FindAnyObjectByType<UMI3DScene>();
            this.eventGameObject.transform.SetParent(scene.transform);

            // 1. Create Line
            this.lineRenderer = this.eventGameObject.AddComponent<UMI3DLineRenderer>();

            ApplyMaterialProperties(false);

            this.TransactionDispatcher.AddIfNotNull(this.lineRenderer.GetLoadEntity(), true);
#if UNITY_REFERENCES
            GraphEditorController.globalAssetsCreated.Insert(0, this.eventGameObject);
#endif
            this.line.Value = this.lineRenderer;
        }

        public override void OnDelete()
        {
            if (this.eventGameObject == null || !UMI3DEnvironment.Exists)
                return;

            foreach (UMI3DLoadableEntity item in this.eventGameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            {
                this.TransactionDispatcher.AddIfNotNull(item.GetDeleteEntity(), true);

                if (Application.isPlaying)
                {
                    if (item is MonoBehaviour mono)
                        Object.Destroy(mono);
                }
                else
                {
                    if (item is MonoBehaviour mono)
                        Object.DestroyImmediate(mono);
                }
            }

            if (Application.isPlaying)
                Object.Destroy(this.eventGameObject);
            else
                Object.DestroyImmediate(this.eventGameObject);
        }
    }
}
