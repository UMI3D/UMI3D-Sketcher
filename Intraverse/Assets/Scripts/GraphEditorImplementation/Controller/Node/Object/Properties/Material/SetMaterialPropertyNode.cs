using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties.Material
{
    [NodeLabel("Object/Properties/Material/Set Material Property")]
    public class SetMaterialPropertyNode : AbstractUMI3DNodeController
    {
        #region Fields

        private GraphAnchor objectInAnchor, propertyNameInAnchor, propertyTypeInAnchor, animationTimeInAnchor,
            startValueInAnchor, endValueInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor, completedOutAnchor;

        private enum ShaderPropertyType { Float, Color }

        private OriginalMaterial material = null;

        private MaterialOverrider materialOverrider = null;

        private Coroutine animationCoroutine = null;

        private static Dictionary<AbstractRenderedNode, OriginalMaterial> materials = new();

        #endregion

        #region Methods

        public SetMaterialPropertyNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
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
                    .Build(out this.objectInAnchor),
                CreateValueInAnchor("Property", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Material property name")
                    .Build(out this.propertyNameInAnchor),
                CreateValueInAnchor("Type", typeof(ShaderPropertyType))
                    .ValueInteractable()
                    .Tooltip("Material property type")
                    .DefaultValue(ShaderPropertyType.Float)
                    .OnTrigger(SetType)
                    .Build(out this.propertyTypeInAnchor),
                CreateValueInAnchor("Time", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Time in seconds to change property. If 0, modification will be immediate.")
                    .DefaultValue(0)
                    .Build(out this.animationTimeInAnchor),
                CreateValueInAnchor("Start Value", typeof(float))
                    .ValueInteractable()
                    .Tooltip("Start value")
                    .Build(out this.startValueInAnchor),
                CreateValueInAnchor("End Value", typeof(float))
                    .ValueInteractable()
                    .Tooltip("End value")
                    .Build(out this.endValueInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(out this.triggerOutAnchor),
                CreateTriggerOutAnchor("Completed").Build(out this.completedOutAnchor)
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            if (this.objectInAnchor.TryConvertValue<AbstractAsset>() is not AbstractAsset a)
            {
                this.GraphController.Logger.LogWarning("[GraphEditor] SetMaterialPropertyNode: The provided asset is not a rendered object.");
                this.triggerOutAnchor.TriggerObservers();
                return;
            }

            if (a.object3D is not AbstractRenderedNode node)
            {
                this.GraphController.Logger.LogWarning("[GraphEditor] SetMaterialPropertyNode: The provided asset is not a rendered object.");
                this.triggerOutAnchor.TriggerObservers();
                return;
            }

            string shaderProperty = this.propertyNameInAnchor.TryConvertValue<string>();

            if (string.IsNullOrEmpty(shaderProperty))
            {
                this.GraphController.Logger.LogWarning("[GraphEditor] SetMaterialPropertyNode: shader property is empty.");
                this.triggerOutAnchor.TriggerObservers();
                return;
            }

            CreateOverrider(node);

            IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

            SetAsyncValue(node.objectMaterialsOverrided, true, users);
            AddToAsyncListValue(node.objectMaterialOverriders, this.materialOverrider, users);
            SetAsyncDictionary(this.material.objectShaderProperties, shaderProperty, GetValue(0), users, true);

            if (this.animationCoroutine is not null)
            {
                TwinPlayer.StopCoroutine(this.animationCoroutine);
                this.animationCoroutine = null;
            }

            TwinPlayer.StartCoroutine(AnimateMaterialCoroutine(this.animationTimeInAnchor.TryConvertValue<float>(), shaderProperty, users));
        }

        private void SetAsyncValue<T>(UMI3DAsyncProperty<T> property, T value, IEnumerable<UMI3DUser> users)
        {
            if (users == null)
            {
                this.TransactionDispatcher.AddIfNotNull(property.SetValue(value), true);
                this.TransactionDispatcher.AddIfNotNull(property.Sync(), true);
            }
            else
            {
                foreach (UMI3DUser u in users)
                {
                    this.TransactionDispatcher.AddIfNotNull(property.SetValue(u, value), true);
                }
            }
        }

        private void AddToAsyncListValue<T>(UMI3DAsyncListProperty<T> propertyList, T value, IEnumerable<UMI3DUser> users)
        {
            if (users == null)
            {
                if (!propertyList.GetValue().Contains(value))
                {
                    this.TransactionDispatcher.AddIfNotNull(propertyList.Add(value), true);
                    this.TransactionDispatcher.AddIfNotNull(propertyList.Sync(), true);
                }
            }
            else
            {
                foreach (UMI3DUser u in users)
                {
                    if (!propertyList.GetValue(u).Contains(value))
                        this.TransactionDispatcher.AddIfNotNull(propertyList.Add(u, value), true);
                }
            }
        }

        private void SetAsyncDictionary<K, T>(UMI3DAsyncDictionnaryProperty<K, T> propertyMap, K key, T value, IEnumerable<UMI3DUser> users, bool reliable)
        {
            if (users == null)
            {
                if (propertyMap.GetValue().ContainsKey(key))
                    this.TransactionDispatcher.AddIfNotNull(propertyMap.SetValue(key, value), reliable);
                else
                    this.TransactionDispatcher.AddIfNotNull(propertyMap.Add(key, value), reliable);

                this.TransactionDispatcher.AddIfNotNull(propertyMap.Sync(), reliable);
            }
            else
            {
                foreach (UMI3DUser u in users)
                {
                    if (propertyMap.GetValue(u).ContainsKey(key))
                        this.TransactionDispatcher.AddIfNotNull(propertyMap.SetValue(u, key, value), reliable);
                    else
                        this.TransactionDispatcher.AddIfNotNull(propertyMap.Add(u, key, value), reliable);
                }
            }
        }

        private IEnumerator AnimateMaterialCoroutine(float animationTime, string shaderPropertyName, IEnumerable<UMI3DUser> users)
        {
            this.triggerOutAnchor.TriggerObservers();

            float refreshRate = .1f;

            var wait = new WaitForSeconds(refreshRate);
            int nbOfIntervals = animationTime == 0 ? 1 : (int)(animationTime / refreshRate);
            float progress;

            for (float i = 0; i < nbOfIntervals; i++)
            {
                progress = (i + 1) / nbOfIntervals;

                SetAsyncDictionary(this.material.objectShaderProperties, shaderPropertyName, GetValue(progress), users, false);

                yield return wait;
            }

            this.completedOutAnchor.TriggerObservers();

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

                this.TransactionDispatcher.AddIfNotNull(this.material.GetLoadEntity(), true);

                List<MaterialSO> preloaded = UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials;
                if (!preloaded.Contains(this.material))
                    preloaded.Add(this.material);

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

                transaction.AddIfNotNull(this.material?.GetDeleteEntity());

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
            ShaderPropertyType type = this.propertyTypeInAnchor.TryConvertValue<ShaderPropertyType>();

            progress = Mathf.Clamp(progress, 0f, 1f);

            switch (type)
            {
                case ShaderPropertyType.Float:
                    return Mathf.Lerp(this.startValueInAnchor.TryConvertValue<float>(),
                        this.endValueInAnchor.TryConvertValue<float>(), progress);
                case ShaderPropertyType.Color:
                    return Color.Lerp(this.startValueInAnchor.TryConvertValue<Color>(),
                        this.endValueInAnchor.TryConvertValue<Color>(), progress).Dto();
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

            foreach (GraphLink link in this.startValueInAnchor.Links)
                this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

            foreach (GraphLink link in this.endValueInAnchor.Links)
                this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

            switch (type)
            {
                case ShaderPropertyType.Float:
                    this.startValueInAnchor.Type = this.endValueInAnchor.Type = typeof(float).AssemblyQualifiedName.ToString();
                    this.startValueInAnchor.Value = 0f;
                    this.endValueInAnchor.Value = 1f;
                    break;
                case ShaderPropertyType.Color:
                    this.startValueInAnchor.Type = this.endValueInAnchor.Type = typeof(Color).AssemblyQualifiedName.ToString();
                    this.startValueInAnchor.Value = Color.black;
                    this.endValueInAnchor.Value = Color.white;
                    break;
                default:
                    break;
            }

            this.startValueInAnchor.Data = ObjectSerializer.Serialize(this.startValueInAnchor.Value);
            this.endValueInAnchor.Data = ObjectSerializer.Serialize(this.endValueInAnchor.Value);

            NotifyViewSetEntity(this.startValueInAnchor);
            NotifyViewSetEntity(this.endValueInAnchor);
        }

        #endregion
    }
}