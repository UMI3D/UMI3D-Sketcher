using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.MaterialAsset
{
    [MaterialAssetInspector(typeof(MaterialPBRAsset))]
    public class MaterialPBRAssetInspector : MaterialAssetInspector
    {
        private string mainId, cubeId, normalId, channelId;
        private float metalic, normal, smoothness;
        private Vector2 mainTilling = Vector2.one, cubeTilling = Vector2.one, normalTilling = Vector2.one, channelTilling = Vector2.one, globalTilling = Vector2.one;
        private Vector2 mainOffset = Vector2.zero, cubeOffset = Vector2.zero, normalOffset = Vector2.zero, channelOffset = Vector2.zero, globalOffset = Vector2.zero;
        private Gfi.Utils.Json.SerializableColor mainColor = Color.white;
        private Gfi.Utils.Json.SerializableColor emissiveColor = new Color(0, 0, 0, 1);
        private VisualElement fields;
        private CustomPBRMaterialInput PBRMaterialInput;

        public override void Clear()
        {
            base.Clear();
        }

        public override VisualElement GetInspector()
        {
            if (fields == null)
            {
                fields = Resources.Load<VisualTreeAsset>("CustomElements/customPBRMaterialInput").CloneTree();
                PBRMaterialInput = fields.Q<CustomPBRMaterialInput>();
                PBRMaterialInput.SetUp("");
                bindColor();
                bindTexture();
                bindSlider();
                bindVector();
            }

            return fields;
        }

        public override AbstractMaterialMessage GetMessage()
        {
            return new MaterialPBRMessage()
            {
                mainId = mainId,
                cubeId = cubeId,
                normalId = normalId,
                channelId = channelId,
                metalic = metalic,
                normal = normal,
                smoothness = smoothness,
                mainTilling = mainTilling,
                cubeTilling = cubeTilling,
                normalTilling = normalTilling,
                channelTilling = channelTilling,
                globalTilling = globalTilling,
                mainOffset = mainOffset,
                cubeOffset = cubeOffset,
                normalOffset = normalOffset,
                channelOffset = channelOffset,
                globalOffset = globalOffset,
                mainColor = mainColor,
                emissiveColor = emissiveColor,
            };
        }

        public override void SetInspector(AbstractMaterialMessage message)
        {
            base.SetInspector(message);
            PBRMaterialInput.SetValue(new List<MaterialPBRMessage> { message as MaterialPBRMessage });
            ReceiveMessage(message);
        }

        private void ReceiveMessage(AbstractComponentMessage message)
        {
            switch (message)
            {
                case MaterialPBRMessage mat:
                    mainId = mat.mainId;
                    cubeId = mat.cubeId;
                    normalId = mat.normalId;
                    channelId = mat.channelId;
                    metalic = mat.metalic;
                    normal = mat.normal;
                    smoothness = mat.smoothness;
                    mainTilling = mat.mainTilling;
                    cubeTilling = mat.cubeTilling;
                    normalTilling = mat.normalTilling;
                    channelTilling = mat.channelTilling;
                    globalTilling = mat.globalTilling;
                    mainOffset = mat.mainOffset;
                    cubeOffset = mat.cubeOffset;
                    normalOffset = mat.normalOffset;
                    channelOffset = mat.channelOffset;
                    globalOffset = mat.globalOffset;
                    mainColor = mat.mainColor;
                    emissiveColor = mat.emissiveColor;
                    break;
                case SetSliderValueMessage slider:
                    switch (slider.type)
                    {
                        case SliderType.metalic:
                            metalic = slider.v;
                            break;
                        case SliderType.normal:
                            normal = slider.v;
                            break;
                        case SliderType.smoothness:
                            smoothness = slider.v;
                            break;
                    }
                    break;
                case SetVectorXMessage vector:
                    switch (vector.mapType)
                    {
                        case TextureType.main:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    mainTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    mainOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    cubeTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    cubeOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    normalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    normalOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    channelTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    channelOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    globalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    globalOffset.x = vector.x;
                                    break;
                            }
                            break;
                    }
                    break;
                case SetVectorYMessage vector:
                    switch (vector.mapType)
                    {
                        case TextureType.main:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    mainTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    mainOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    cubeTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    cubeOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    normalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    normalOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    channelTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    channelOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    globalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    globalOffset.y = vector.y;
                                    break;
                            }
                            break;
                    }
                    break;
                case SetMainColorMessage color:
                    mainColor = color.color;
                    break;
                case SetMainColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            mainColor.R = color.v;
                            break;
                        case ColorType.g:
                            mainColor.G = color.v;
                            break;
                        case ColorType.b:
                            mainColor.B = color.v;
                            break;
                        case ColorType.a:
                            mainColor.A = color.v;
                            break;
                    }
                    break;
                case SetEmissiveColorMessage color:
                    emissiveColor = color.color;
                    break;
                case SetEmissiveColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            emissiveColor.R = color.v;
                            break;
                        case ColorType.g:
                            emissiveColor.G = color.v;
                            break;
                        case ColorType.b:
                            emissiveColor.B = color.v;
                            break;
                        case ColorType.a:
                            emissiveColor.A = color.v;
                            break;
                    }
                    break;
                default:
                    Debug.Log($"TODO Case {message.GetType().Name}");
                    return;
            }
        }

        private void bindVector()
        {

            PBRMaterialInput.Tilling.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.Tilling.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };


            PBRMaterialInput.Offset.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.Offset.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };
        }

        private void bindSlider()
        {
            PBRMaterialInput.MetalicSlider.OnValueChanged += (v, b) =>
            {
               
                var message = new SetSliderValueMessage { type = SliderType.metalic, v = v };
                ReceiveMessage(message);
            };

            PBRMaterialInput.SmoothnessSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.smoothness, v = v };
                ReceiveMessage(message);
            };

            PBRMaterialInput.NormalMapSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.normal, v = v }; // à la base pas de v*100
                ReceiveMessage(message);
            };
        }

        private void bindTexture()
        {
            PBRMaterialInput.MainTexture.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.main, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainTexture.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainTexture.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainTexture.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainTexture.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            PBRMaterialInput.CubeMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.cube, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            PBRMaterialInput.CubeMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.CubeMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.CubeMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.CubeMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            PBRMaterialInput.NormalMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.normal, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            PBRMaterialInput.NormalMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.NormalMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.NormalMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.NormalMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            PBRMaterialInput.ChannelMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.channel, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            PBRMaterialInput.ChannelMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.ChannelMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.ChannelMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            PBRMaterialInput.ChannelMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };
        }

        private void bindColor()
        {
            PBRMaterialInput.MainColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.r, v = red };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.g, v = green };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.b, v = blue };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.a, v = alpha };
                ReceiveMessage(message);
            };
            PBRMaterialInput.MainColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetMainColorMessage { color = newColor };
                ReceiveMessage(message);
            };

            PBRMaterialInput.EmissiveColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.r, v = red };
                ReceiveMessage(message);
            };
            PBRMaterialInput.EmissiveColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.g, v = green };
                ReceiveMessage(message);
            };
            PBRMaterialInput.EmissiveColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.b, v = blue };
                ReceiveMessage(message);
            };
            PBRMaterialInput.EmissiveColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.a, v = alpha };
                ReceiveMessage(message);
            };
            PBRMaterialInput.EmissiveColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetEmissiveColorMessage { color = newColor };
                ReceiveMessage(message);
            };
        }

    }

    [MaterialLabel("PBR Material")]
    public class MaterialPBRAsset : MaterialAsset
    {

        public Dictionary<string, object> shaderProperties = new Dictionary<string, object>();
        private string mainId, cubeId, normalId, channelId;
        private float metalic, normal, smoothness;
        private Vector2 mainTilling = Vector2.one, cubeTilling = Vector2.one, normalTilling = Vector2.one, channelTilling = Vector2.one, globalTilling = Vector2.one;
        private Vector2 mainOffset = Vector2.zero, cubeOffset = Vector2.zero, normalOffset = Vector2.zero, channelOffset = Vector2.zero, globalOffset = Vector2.zero;
        private Gfi.Utils.Json.SerializableColor mainColor = Color.white;
        private Gfi.Utils.Json.SerializableColor emissiveColor = new Color(0, 0, 0, 1);
        private PBRMaterial pbr = null;

        public override AbstractMaterialMessage GetMessage()
        {
            return new MaterialPBRMessage()
            {
                mainId = mainId,
                cubeId = cubeId,
                normalId = normalId,
                channelId = channelId,
                metalic = metalic,
                normal = normal,
                smoothness = smoothness,
                mainTilling = mainTilling,
                cubeTilling = cubeTilling,
                normalTilling = normalTilling,
                channelTilling = channelTilling,
                globalTilling = globalTilling,
                mainOffset = mainOffset,
                cubeOffset = cubeOffset,
                normalOffset = normalOffset,
                channelOffset = channelOffset,
                globalOffset = globalOffset,
                mainColor = mainColor,
                emissiveColor = emissiveColor,
            };
        }

        public override void ReceiveMessage(AbstractMaterialMessage message)
        {
            switch (message)
            {
                case MaterialPBRMessage mat:
                    mainId = mat.mainId;
                    cubeId = mat.cubeId;
                    normalId = mat.normalId;
                    channelId = mat.channelId;
                    metalic = mat.metalic;
                    normal = mat.normal;
                    smoothness = mat.smoothness;
                    mainTilling = mat.mainTilling;
                    cubeTilling = mat.cubeTilling;
                    normalTilling = mat.normalTilling;
                    channelTilling = mat.channelTilling;
                    globalTilling = mat.globalTilling;
                    mainOffset = mat.mainOffset;
                    cubeOffset = mat.cubeOffset;
                    normalOffset = mat.normalOffset;
                    channelOffset = mat.channelOffset;
                    globalOffset = mat.globalOffset;
                    mainColor = mat.mainColor;
                    emissiveColor = mat.emissiveColor;
                    break;
                case SetSliderValueMessage slider:
                    switch (slider.type)
                    {
                        case SliderType.metalic:
                            metalic = slider.v;
                            break;
                        case SliderType.normal:
                            normal = slider.v;
                            break;
                        case SliderType.smoothness:
                            smoothness = slider.v;
                            break;
                    }
                    break;
                case SetVectorXMessage vector:
                    switch (vector.mapType)
                    {
                        case TextureType.main:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    mainTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    mainOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    cubeTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    cubeOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    normalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    normalOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    channelTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    channelOffset.x = vector.x;
                                    break;
                            }
                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    globalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    globalOffset.x = vector.x;
                                    break;
                            }
                            break;
                    }
                    break;
                case SetVectorYMessage vector:
                    switch (vector.mapType)
                    {
                        case TextureType.main:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    mainTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    mainOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    cubeTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    cubeOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    normalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    normalOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    channelTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    channelOffset.y = vector.y;
                                    break;
                            }
                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    globalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    globalOffset.y = vector.y;
                                    break;
                            }
                            break;
                    }
                    break;
                case SetMainColorMessage color:
                    mainColor = color.color;
                    break;
                case SetMainColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            mainColor.R = color.v;
                            break;
                        case ColorType.g:
                            mainColor.G = color.v;
                            break;
                        case ColorType.b:
                            mainColor.B = color.v;
                            break;
                        case ColorType.a:
                            mainColor.A = color.v;
                            break;
                    }
                    break;
                case SetEmissiveColorMessage color:
                    emissiveColor = color.color;
                    break;
                case SetEmissiveColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            emissiveColor.R = color.v;
                            break;
                        case ColorType.g:
                            emissiveColor.G = color.v;
                            break;
                        case ColorType.b:
                            emissiveColor.B = color.v;
                            break;
                        case ColorType.a:
                            emissiveColor.A = color.v;
                            break;
                    }
                    break;
                default:
                    Debug.Log($"TODO Case {message?.GetType().Name}");
                    return;
            }
            InitPbr();
            PlayAPI.OnMaterialModified(this);
            MaterialUpdated();
        }



        protected override MaterialAsset Clone_CreateEmptyMaterial()
        {
            return new MaterialPBRAsset();
        }

        protected override MaterialOverrider CreateMaterialOverrider(List<string> overridedMaterials)
        {
            var material = new MaterialOverrider
            {
                overidedMaterials = overridedMaterials
            };

            InitPbr();

            material.newMaterial = pbr;

            return material;
        }

        protected override void UpdateMaterial(MaterialOverrider overrider, List<string> overridedMaterials)
        {
            overrider.overidedMaterials = overridedMaterials;
            MaterialUpdated();
        }

        public override void UnregisterMaterial(MaterialOverrider overrider)
        {

        }

        private void InitPbr()
        {
            Transaction transaction = TransactionHelper.Create(true);
            var ops = new List<Operation>();
            bool newPbr = pbr == null;

            if (newPbr)
            {
                pbr = ScriptableObject.CreateInstance<PBRMaterial>();
                pbr.alphaMode = MaterialSO.AlphaMode.OPAQUE;
            }


            //Set all values and add them to the operation list
            ops.Add(pbr.objectBaseColorFactor.SetValue(mainColor));
            ops.Add(pbr.objectEmissiveFactor.SetValue(emissiveColor));

            ops.Add(pbr.objectMetallicFactor.SetValue(metalic));
            ops.Add(pbr.objectRoughnessFactor.SetValue(1 - smoothness));

            ops.Add(pbr.objectTextureTilingOffset.SetValue(globalOffset));
            ops.Add(pbr.objectTextureTilingScale.SetValue(globalTilling));

            MaterialMemory.GetMaterialFromMaterialSO(pbr, (m) => { });// update material;

            if (newPbr)
            {
                transaction.AddIfNotNull(pbr.GetLoadEntity());
                TransactionHelper.Dispatch(transaction);

                UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials.Add(pbr);
            }
            else
            {
                transaction.AddIfNotNull(ops);
                TransactionHelper.Dispatch(transaction);
            }
        }

    }

    public class MaterialPBRMessage : AbstractMaterialMessage
    {
        public string mainId, cubeId, normalId, channelId;
        public float metalic, normal, smoothness;
        public Vector2 mainTilling, cubeTilling, normalTilling, channelTilling, globalTilling;
        public Vector2 mainOffset, cubeOffset, normalOffset, channelOffset, globalOffset;
        public Gfi.Utils.Json.SerializableColor mainColor;
        public Gfi.Utils.Json.SerializableColor emissiveColor;
    }

    public enum TextureType { none, main, cube, normal, channel, global }
    public enum SliderType { none, metalic, normal, smoothness }
    public enum VectorType { tilling, offset }
    public enum ColorType { r, g, b, a }

    public class SetSliderValueMessage : AbstractMaterialMessage
    {
        public SliderType type;
        public float v;
    }

    public class SetVectorXMessage : AbstractMaterialMessage
    {
        public TextureType mapType;
        public VectorType type;
        public float x;
    }

    public class SetVectorYMessage : AbstractMaterialMessage
    {
        public TextureType mapType;
        public VectorType type;
        public float y;
    }

    public class SetTextureMessage : AbstractMaterialMessage
    {
        public TextureType mapType;
        public string iconId;
    }

    public class SetMainColorMessage : AbstractMaterialMessage
    {
        public Gfi.Utils.Json.SerializableColor color;
    }

    public class SetMainColorVarMessage : AbstractMaterialMessage
    {
        public ColorType type;
        public float v;
    }

    public class SetEmissiveColorMessage : AbstractMaterialMessage
    {
        public Gfi.Utils.Json.SerializableColor color;
    }

    public class SetEmissiveColorVarMessage : AbstractMaterialMessage
    {
        public ColorType type;
        public float v;
    }
}