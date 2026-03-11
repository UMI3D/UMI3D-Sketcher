using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties.Material
{
    [NodeLabel("Object/Properties/Material/Set Material Property")]
    public class SetMaterialPropertyNode : AbstractNodeController
    {
        #region Fields

        private enum ShaderPropertyType { Float, Color }

        private OriginalMaterial material = null;

        private MaterialOverrider materialOverrider = null;

        private Coroutine animationCoroutine = null;

        private static Dictionary<AbstractRenderedNode, OriginalMaterial> materials = new();

        #endregion

        #region Methods

        public SetMaterialPropertyNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Node to set or animate material property of an object.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("").OnTrigger(Trigger).Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip(GraphEditorName.abstractAssetName + " which has the material to modify")
                    .Build(),
                CreateValueInAnchor("Property", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Material property name")
                    .Build(),
                CreateValueInAnchor("Type", typeof(ShaderPropertyType))
                    .ValueInteractable()
                    .Tooltip("Material property type")
                    .DefaultValue(ShaderPropertyType.Float)
                    .OnTrigger(SetType)
                    .Build(),
                CreateValueInAnchor("Time", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Time in seconds to change property. If 0, modification will be immediate.")
                    .DefaultValue(0)
                    .Build(),
                CreateValueInAnchor("Start Value", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Start value")
                    .Build(),
                CreateValueInAnchor("End Value", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Start value")
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateTriggerOutAnchor("Completed").Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            if (GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[1].Value)?.object3D is not AbstractRenderedNode node)
                return;

            string shaderProperty = GraphObjectConverter.TryConvert<string>(this.Inputs[2].Value);
            if (string.IsNullOrEmpty(shaderProperty))
                return;

            CreateOverrider(node);

            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(node.objectMaterialsOverrided.SetValue(true));
            if (!node.objectMaterialOverriders.GetValue().Contains(this.materialOverrider))
                transaction.AddIfNotNull(node.objectMaterialOverriders.Add(this.materialOverrider));
            if (!this.material.objectShaderProperties.GetValue().ContainsKey(shaderProperty))
                transaction.AddIfNotNull(this.material.objectShaderProperties.Add(shaderProperty, GetValue(0)));
            else
                transaction.AddIfNotNull(this.material.objectShaderProperties.SetValue(shaderProperty, GetValue(0)));

            TransactionHelper.Dispatch(transaction);

            if (this.animationCoroutine is not null)
            {
                TwinPlayer.StopCoroutine(this.animationCoroutine);
                this.animationCoroutine = null;
            }

            TwinPlayer.StartCoroutine(AnimateMaterialCoroutine(GraphObjectConverter.TryConvert<float>(this.Inputs[4].Value), shaderProperty));
        }

        private IEnumerator AnimateMaterialCoroutine(float animationTime, string shaderPropertyName)
        {
            this.Outputs[0].TriggerObservers();

            float refreshRate = .1f;

            var wait = new WaitForSeconds(refreshRate);
            int nbOfIntervals = animationTime == 0 ? 1 : (int)(animationTime / refreshRate);
            float progress;

            Transaction transaction;

            for (float i = 0; i < nbOfIntervals; i++)
            {
                progress = (i + 1) / nbOfIntervals;

                transaction = TransactionHelper.Create(false);

                if (this.material.objectShaderProperties.GetValue().ContainsKey(shaderPropertyName))
                    transaction.AddIfNotNull(this.material.objectShaderProperties.SetValue(shaderPropertyName, GetValue(progress)));

                TransactionHelper.Dispatch(transaction);

                yield return wait;
            }

            this.Outputs[1].TriggerObservers();

            this.animationCoroutine = null;
        }

        private void CreateOverrider(AbstractRenderedNode asset)
        {
            if (materials.ContainsKey(asset))
                this.material = materials[asset];
            else
            {
                this.material = OriginalMaterial.CreateInstance<OriginalMaterial>();
                this.material.name = "OriginalMaterial-SetMaterialPropertyNode-" + System.Guid.NewGuid().ToString();

                Transaction transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(this.material.GetLoadEntity());

                List<MaterialSO> preloaded = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials;
                if (!preloaded.Contains(this.material))
                    preloaded.Add(this.material);

                TransactionHelper.Dispatch(transaction);

                materials.Add(asset, this.material);
            }

            this.materialOverrider = new MaterialOverrider();
            this.materialOverrider.overrideAllMaterial = true;
            this.materialOverrider.newMaterial = this.material;
        }

        public override void OnDelete()
        {

            Transaction transaction = TransactionHelper.Create(true);

            foreach ((AbstractRenderedNode node, MaterialSO mat) in materials)
            {
                node.objectMaterialOverriders.SetValue(new());
                node.objectMaterialsOverrided.SetValue(false);

                transaction.AddIfNotNull(this.material.GetDeleteEntity());

                List<MaterialSO> preloaded = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials;
                if (preloaded.Contains(mat))
                    preloaded.Remove(mat);

            }

            TransactionHelper.Dispatch(transaction);

            materials.Clear(); // One node clears for everyone

            this.materialOverrider = null;
            this.material = null;
        }

        private object GetValue(float progress)
        {
            ShaderPropertyType type = GraphObjectConverter.TryConvert<ShaderPropertyType>(this.Inputs[3].Value);

            progress = Mathf.Clamp(progress, 0f, 1f);

            switch (type)
            {
                case ShaderPropertyType.Float:
                    return Mathf.Lerp(GraphObjectConverter.TryConvert<float>(this.Inputs[5].Value),
                        GraphObjectConverter.TryConvert<float>(this.Inputs[6].Value), progress);
                case ShaderPropertyType.Color:
                    return Color.Lerp(GraphObjectConverter.TryConvert<Color>(this.Inputs[5].Value),
                        GraphObjectConverter.TryConvert<Color>(this.Inputs[6].Value), progress).Dto();
                default:
                    break;
            }

            return null;
        }

        private void SetType(GraphAnchor anchor, object value)
        {
            ShaderPropertyType type = GraphObjectConverter.TryConvert<ShaderPropertyType>(value);

            if (anchor.Value.Equals(type))
                return;

            anchor.Value = type;

            foreach (GraphLink link in this.Inputs[5].Links)
                Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

            foreach (GraphLink link in this.Inputs[6].Links)
                Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

            switch (type)
            {
                case ShaderPropertyType.Float:
                    this.Inputs[5].Type = this.Inputs[6].Type = typeof(float).AssemblyQualifiedName.ToString();
                    this.Inputs[5].Value = 0f;
                    this.Inputs[6].Value = 1f;
                    break;
                case ShaderPropertyType.Color:
                    this.Inputs[5].Type = this.Inputs[6].Type = typeof(Color).AssemblyQualifiedName.ToString();
                    this.Inputs[5].Value = Color.black;
                    this.Inputs[6].Value = Color.white;
                    break;
                default:
                    break;
            }

            this.Inputs[5].Data = GraphObjectSerializer.TrySerialize(this.Inputs[5].Value);
            this.Inputs[6].Data = GraphObjectSerializer.TrySerialize(this.Inputs[6].Value);

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[5]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[6]);
        }

        #endregion
    }
}