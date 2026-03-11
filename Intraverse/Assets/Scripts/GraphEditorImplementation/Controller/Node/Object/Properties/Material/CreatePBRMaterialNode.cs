using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties.Material
{
    [NodeLabel("Object/Properties/Material/Create PBR Material")]
    public class CreatePBRMaterialNode : AbstractUMI3DNodeController
    {
        private UMI3DScene scene;

        private PBRMaterial material;

        public CreatePBRMaterialNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
            if (!Application.isPlaying)
                return;

            this.material = PBRMaterial.CreateInstance<PBRMaterial>();
            this.material.name = "CreatePBRMaterialNode-Material-" + System.Guid.NewGuid();

            UMI3DScene scene = TwinPlayer.Instance.root.GetComponentInChildren<UMI3DScene>();

            if (scene is not null && this.GraphController.Context is not null)
            {
                Transaction t = TransactionHelper.Create(true);
                t.AddIfNotNull(this.material.GetLoadEntity());
                t.Dispatch();

                this.scene = scene;
                scene.PreloadedMaterials.Add(this.material);
            }

            ApplyMaterialProperties();
        }

        protected override void DefineNode() => this.Node.Tooltip = "Create a PBR material that can be applied to 3D object with Set Material Property node.";

        public override void OnDelete()
        {
            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(this.material.GetDeleteEntity());
            t.Dispatch();

            if (this.scene is not null)
            {
                this.scene.PreloadedMaterials.Remove(this.material);
                this.scene = null;
            }

            this.material = null;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Alpha mode", typeof(MaterialSO.AlphaMode))
                    .DefaultValue(MaterialSO.AlphaMode.OPAQUE)
                    .ValueInteractable()
                    .Tooltip("Alpha mode : opaque, mask or blend")
                    .OnTrigger(SetParameter)
                    .Build(),
                CreateValueInAnchor("Base color", typeof(Color))
                    .DefaultValue(Color.white)
                    .ValueInteractable()
                    .Tooltip("Albedo color")
                    .OnTrigger(SetParameter)
                    .Build(),
                CreateValueInAnchor("Base color texture", typeof(ResourceInformation))
                    .ValueInteractable()
                    .Tooltip("Albedo texture")
                    .OnTrigger(SetParameter)
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Build(),
                CreateValueInAnchor("Metallic", typeof(float))
                    .DefaultValue(0.0f)
                    .ValueInteractable()
                    .OnTrigger(SetParameterClamp)
                    .Tooltip("Defines how metallic the surface is. In range [0; 1]")
                    .Build(),
                CreateValueInAnchor("Metallic Map", typeof(ResourceInformation))
                    .DefaultValue(0.0f)
                    .ValueInteractable()
                    .OnTrigger(SetParameter)
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Tooltip("Defines how metallic the surface is")
                    .Build(),
                CreateValueInAnchor("Roughness", typeof(float))
                    .DefaultValue(0.5f)
                    .ValueInteractable()
                    .OnTrigger(SetParameterClamp)
                    .Tooltip("Defines how rough or smooth the surface is. In range [0; 1].")
                    .Build(),
                CreateValueInAnchor("Roughness Map", typeof(ResourceInformation))
                    .DefaultValue(0.5f)
                    .ValueInteractable()
                    .OnTrigger(SetParameter)
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Tooltip("Defines how rough or smooth the surface is with a texture")
                    .Build(),
                CreateValueInAnchor("Emissive", typeof(Color))
                    .DefaultValue(Color.black)
                    .OnTrigger(SetParameter)
                    .ValueInteractable()
                    .Tooltip("Defines if surface emits lights.")
                    .Build(),
                CreateValueInAnchor("Normal map", typeof(ResourceInformation))
                    .ValueInteractable()
                    .OnTrigger(SetParameter)
                    .Tooltip("Normal map")
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Build(),
                CreateValueInAnchor("Occlusion map", typeof(ResourceInformation))
                    .ValueInteractable()
                    .OnTrigger(SetParameter)
                    .Tooltip("Greyscale image, with white indicating areas that should receive full indirect lighting, and black indicating no indirect lighting")
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Build(),
                CreateValueInAnchor("Tiling scale", typeof(Vector2))
                    .ValueInteractable()
                    .DefaultValue(Vector2.one)
                    .OnTrigger(SetParameter)
                    .Tooltip("Tiling scale to scale of textures")
                    .Build(),
                CreateValueInAnchor("Tiling offset", typeof(Vector2))
                    .ValueInteractable()
                    .Tooltip("Tiling offset to move of textures")
                    .DefaultValue(Vector2.zero)
                    .OnTrigger(SetParameter)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Material", typeof(MaterialSO)).Build()
            };
        }

        private void SetParameter(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            ApplyMaterialProperties();
        }

        private void SetParameterClamp(GraphAnchor anchor, object value)
        {
            anchor.Value = Mathf.Clamp(GraphObjectConverter.TryConvert<float>(value), 0f, 1f);
            ApplyMaterialProperties();
        }

        private void ApplyMaterialProperties()
        {
            if (this.GraphController.Context is null)
                return;

            this.material.alphaMode = GraphObjectConverter.TryConvert<MaterialSO.AlphaMode>(this.Inputs[0].Value);

            this.TransactionDispatcher.AddIfNotNull(this.material.objectBaseColorFactor.SetValue(GraphObjectConverter.TryConvert<Color>(this.Inputs[1].Value)), true);
            this.TransactionDispatcher.AddIfNotNull(SetTexture(GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[2].Value), this.material.objectMaintexture), true);

            this.TransactionDispatcher.AddIfNotNull(this.material.objectMetallicFactor.SetValue(GraphObjectConverter.TryConvert<float>(this.Inputs[3].Value)), true);
            this.TransactionDispatcher.AddIfNotNull(SetTexture(GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[4].Value), this.material.objectMetallicTexture), true);
            this.TransactionDispatcher.AddIfNotNull(this.material.objectRoughnessFactor.SetValue(GraphObjectConverter.TryConvert<float>(this.Inputs[5].Value)), true);
            this.TransactionDispatcher.AddIfNotNull(SetTexture(GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[6].Value), this.material.objectRoughnessTexture), true);
            this.TransactionDispatcher.AddIfNotNull(this.material.objectEmissiveFactor.SetValue(GraphObjectConverter.TryConvert<Color>(this.Inputs[7].Value)), true);

            this.TransactionDispatcher.AddIfNotNull(SetTexture(GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[8].Value), this.material.objectNormalTexture), true);
            this.TransactionDispatcher.AddIfNotNull(SetTexture(GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[9].Value), this.material.objectOcclusionTexture), true);

            this.TransactionDispatcher.AddIfNotNull(this.material.objectTextureTilingScale.SetValue(GraphObjectConverter.TryConvert<Vector2>(this.Inputs[10].Value)), true);
            this.TransactionDispatcher.AddIfNotNull(this.material.objectTextureTilingOffset.SetValue(GraphObjectConverter.TryConvert<Vector2>(this.Inputs[11].Value)), true);

            this.Outputs[0].Value = this.material;
        }

        private HashSet<string> imgExtensions = new() { ".png", ".jpg", ".jpeg", ".tif", ".exr" };

        private Operation SetTexture(ResourceInformation info, UMI3DAsyncProperty<UMI3DTextureResource> property)
        {
            if (info is not null)
            {
                List<UMI3DResourceFile> variants = new();

                foreach (KeyValuePair<string, string> pair in info.formatPaths)
                {
                    if (!this.imgExtensions.Contains(System.IO.Path.GetExtension(pair.Value)))
                        continue;

                    var variant = new UMI3DResourceFile();
                    variant.format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value));
                    variant.isLocalFile = true;

                    variant.path = pair.Value;

                    variant.extension = System.IO.Path.GetExtension(pair.Value);

                    variants.Add(variant);
                }

                return property.SetValue(new UMI3DTextureResource
                {
                    variants = variants
                });
            }

            return property.SetValue(new UMI3DTextureResource
            {
                variants = new()
            });
        }

        private Operation SetTexture(ResourceInformation info, UMI3DAsyncProperty<UMI3DScalableTextureResource> property)
        {
            if (info is not null)
            {
                List<UMI3DResourceFile> variants = new();

                foreach (KeyValuePair<string, string> pair in info.formatPaths)
                {
                    if (!this.imgExtensions.Contains(System.IO.Path.GetExtension(pair.Value)))
                        continue;

                    var variant = new UMI3DResourceFile();
                    variant.format = TwinPlayer.GetFormat(pair.Key, System.IO.Path.GetExtension(pair.Value));
                    variant.isLocalFile = true;

                    variant.path = pair.Value;

                    variant.extension = System.IO.Path.GetExtension(pair.Value);

                    variants.Add(variant);
                }

                return property.SetValue(new UMI3DScalableTextureResource
                {
                    variants = variants
                });
            }

            return property.SetValue(new UMI3DScalableTextureResource
            {
                variants = new()
            });
        }
    }
}
