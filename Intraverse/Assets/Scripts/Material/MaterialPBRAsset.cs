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
            if (this.fields == null)
            {
                this.fields = Resources.Load<VisualTreeAsset>("CustomElements/customPBRMaterialInput").CloneTree();
                this.PBRMaterialInput = this.fields.Q<CustomPBRMaterialInput>();
                this.PBRMaterialInput.SetUp("");
                bindColor();
                bindTexture();
                bindSlider();
                bindVector();
            }

            return this.fields;
        }

        public override AbstractMaterialMessage GetMessage()
        {
            return new MaterialPBRMessage()
            {
                mainId = this.mainId,
                cubeId = this.cubeId,
                normalId = this.normalId,
                channelId = this.channelId,
                metalic = this.metalic,
                normal = this.normal,
                smoothness = this.smoothness,
                mainTilling = this.mainTilling,
                cubeTilling = this.cubeTilling,
                normalTilling = this.normalTilling,
                channelTilling = this.channelTilling,
                globalTilling = this.globalTilling,
                mainOffset = this.mainOffset,
                cubeOffset = this.cubeOffset,
                normalOffset = this.normalOffset,
                channelOffset = this.channelOffset,
                globalOffset = this.globalOffset,
                mainColor = this.mainColor,
                emissiveColor = this.emissiveColor,
            };
        }

        public override void SetInspector(AbstractMaterialMessage message)
        {
            base.SetInspector(message);
            this.PBRMaterialInput.SetValue(new List<MaterialPBRMessage> { message as MaterialPBRMessage });
            ReceiveMessage(message);
        }

        private void ReceiveMessage(AbstractComponentMessage message)
        {
            switch (message)
            {
                case MaterialPBRMessage mat:
                    this.mainId = mat.mainId;
                    this.cubeId = mat.cubeId;
                    this.normalId = mat.normalId;
                    this.channelId = mat.channelId;
                    this.metalic = mat.metalic;
                    this.normal = mat.normal;
                    this.smoothness = mat.smoothness;
                    this.mainTilling = mat.mainTilling;
                    this.cubeTilling = mat.cubeTilling;
                    this.normalTilling = mat.normalTilling;
                    this.channelTilling = mat.channelTilling;
                    this.globalTilling = mat.globalTilling;
                    this.mainOffset = mat.mainOffset;
                    this.cubeOffset = mat.cubeOffset;
                    this.normalOffset = mat.normalOffset;
                    this.channelOffset = mat.channelOffset;
                    this.globalOffset = mat.globalOffset;
                    this.mainColor = mat.mainColor;
                    this.emissiveColor = mat.emissiveColor;
                    break;
                case SetSliderValueMessage slider:
                    switch (slider.type)
                    {
                        case SliderType.metalic:
                            this.metalic = slider.v;
                            break;
                        case SliderType.normal:
                            this.normal = slider.v;
                            break;
                        case SliderType.smoothness:
                            this.smoothness = slider.v;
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
                                    this.mainTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.mainOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.cubeTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.cubeOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.normalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.normalOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.channelTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.channelOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.globalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.globalOffset.x = vector.x;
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
                                    this.mainTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.mainOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.cubeTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.cubeOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.normalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.normalOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.channelTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.channelOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.globalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.globalOffset.y = vector.y;
                                    break;
                            }

                            break;
                    }

                    break;
                case SetMainColorMessage color:
                    this.mainColor = color.color;
                    break;
                case SetMainColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            this.mainColor.R = color.v;
                            break;
                        case ColorType.g:
                            this.mainColor.G = color.v;
                            break;
                        case ColorType.b:
                            this.mainColor.B = color.v;
                            break;
                        case ColorType.a:
                            this.mainColor.A = color.v;
                            break;
                    }

                    break;
                case SetEmissiveColorMessage color:
                    this.emissiveColor = color.color;
                    break;
                case SetEmissiveColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            this.emissiveColor.R = color.v;
                            break;
                        case ColorType.g:
                            this.emissiveColor.G = color.v;
                            break;
                        case ColorType.b:
                            this.emissiveColor.B = color.v;
                            break;
                        case ColorType.a:
                            this.emissiveColor.A = color.v;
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

            this.PBRMaterialInput.Tilling.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.Tilling.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.Offset.OnValueXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.global, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.Offset.OnValueYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.global, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };
        }

        private void bindSlider()
        {
            this.PBRMaterialInput.MetalicSlider.OnValueChanged += (v, b) =>
            {

                var message = new SetSliderValueMessage { type = SliderType.metalic, v = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.SmoothnessSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.smoothness, v = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.NormalMapSlider.OnValueChanged += (v, b) =>
            {
                var message = new SetSliderValueMessage { type = SliderType.normal, v = v }; // à la base pas de v*100
                ReceiveMessage(message);
            };
        }

        private void bindTexture()
        {
            this.PBRMaterialInput.MainTexture.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.main, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainTexture.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainTexture.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainTexture.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.main, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainTexture.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.main, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.CubeMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.cube, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.CubeMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.CubeMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.CubeMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.cube, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.CubeMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.cube, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.NormalMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.normal, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.NormalMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.NormalMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.NormalMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.normal, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.NormalMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.normal, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.ChannelMap.OnValueChanged += (v) =>
            {
                var message = new SetTextureMessage { mapType = TextureType.channel, iconId = (v as ResourceItem)?.Id ?? "" };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.ChannelMap.Tilling.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.tilling, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.ChannelMap.Tilling.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.tilling, y = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.ChannelMap.Offset.OnXChanged += (v, b) =>
            {
                var message = new SetVectorXMessage { mapType = TextureType.channel, type = VectorType.offset, x = v };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.ChannelMap.Offset.OnYChanged += (v, b) =>
            {
                var message = new SetVectorYMessage { mapType = TextureType.channel, type = VectorType.offset, y = v };
                ReceiveMessage(message);
            };
        }

        private void bindColor()
        {
            this.PBRMaterialInput.MainColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.r, v = red };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.g, v = green };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.b, v = blue };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetMainColorVarMessage { type = ColorType.a, v = alpha };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.MainColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetMainColorMessage { color = newColor };
                ReceiveMessage(message);
            };

            this.PBRMaterialInput.EmissiveColorInput.OnRedChannelChanged += (red, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.r, v = red };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnGreenChannelChanged += (green, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.g, v = green };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnBlueChannelChanged += (blue, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.b, v = blue };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnAlphaChannelChanged += (alpha, b) =>
            {
                var message = new SetEmissiveColorVarMessage { type = ColorType.a, v = alpha };
                ReceiveMessage(message);
            };
            this.PBRMaterialInput.EmissiveColorInput.OnValueChanged += (newColor, b) =>
            {
                var message = new SetEmissiveColorMessage { color = newColor };
                ReceiveMessage(message);
            };
        }
    }

    [MaterialLabel("PBR Material")]
    public class MaterialPBRAsset : MaterialAsset
    {

        public Dictionary<string, object> shaderProperties = new();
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
                mainId = this.mainId,
                cubeId = this.cubeId,
                normalId = this.normalId,
                channelId = this.channelId,
                metalic = this.metalic,
                normal = this.normal,
                smoothness = this.smoothness,
                mainTilling = this.mainTilling,
                cubeTilling = this.cubeTilling,
                normalTilling = this.normalTilling,
                channelTilling = this.channelTilling,
                globalTilling = this.globalTilling,
                mainOffset = this.mainOffset,
                cubeOffset = this.cubeOffset,
                normalOffset = this.normalOffset,
                channelOffset = this.channelOffset,
                globalOffset = this.globalOffset,
                mainColor = this.mainColor,
                emissiveColor = this.emissiveColor,
            };
        }

        public override void ReceiveMessage(AbstractMaterialMessage message)
        {
            switch (message)
            {
                case MaterialPBRMessage mat:
                    this.mainId = mat.mainId;
                    this.cubeId = mat.cubeId;
                    this.normalId = mat.normalId;
                    this.channelId = mat.channelId;
                    this.metalic = mat.metalic;
                    this.normal = mat.normal;
                    this.smoothness = mat.smoothness;
                    this.mainTilling = mat.mainTilling;
                    this.cubeTilling = mat.cubeTilling;
                    this.normalTilling = mat.normalTilling;
                    this.channelTilling = mat.channelTilling;
                    this.globalTilling = mat.globalTilling;
                    this.mainOffset = mat.mainOffset;
                    this.cubeOffset = mat.cubeOffset;
                    this.normalOffset = mat.normalOffset;
                    this.channelOffset = mat.channelOffset;
                    this.globalOffset = mat.globalOffset;
                    this.mainColor = mat.mainColor;
                    this.emissiveColor = mat.emissiveColor;
                    break;
                case SetSliderValueMessage slider:
                    switch (slider.type)
                    {
                        case SliderType.metalic:
                            this.metalic = slider.v;
                            break;
                        case SliderType.normal:
                            this.normal = slider.v;
                            break;
                        case SliderType.smoothness:
                            this.smoothness = slider.v;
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
                                    this.mainTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.mainOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.cubeTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.cubeOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.normalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.normalOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.channelTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.channelOffset.x = vector.x;
                                    break;
                            }

                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.globalTilling.x = vector.x;
                                    break;
                                case VectorType.offset:
                                    this.globalOffset.x = vector.x;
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
                                    this.mainTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.mainOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.cube:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.cubeTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.cubeOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.normal:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.normalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.normalOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.channel:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.channelTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.channelOffset.y = vector.y;
                                    break;
                            }

                            break;
                        case TextureType.global:
                            switch (vector.type)
                            {
                                case VectorType.tilling:
                                    this.globalTilling.y = vector.y;
                                    break;
                                case VectorType.offset:
                                    this.globalOffset.y = vector.y;
                                    break;
                            }

                            break;
                    }

                    break;
                case SetMainColorMessage color:
                    this.mainColor = color.color;
                    break;
                case SetMainColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            this.mainColor.R = color.v;
                            break;
                        case ColorType.g:
                            this.mainColor.G = color.v;
                            break;
                        case ColorType.b:
                            this.mainColor.B = color.v;
                            break;
                        case ColorType.a:
                            this.mainColor.A = color.v;
                            break;
                    }

                    break;
                case SetEmissiveColorMessage color:
                    this.emissiveColor = color.color;
                    break;
                case SetEmissiveColorVarMessage color:
                    switch (color.type)
                    {
                        case ColorType.r:
                            this.emissiveColor.R = color.v;
                            break;
                        case ColorType.g:
                            this.emissiveColor.G = color.v;
                            break;
                        case ColorType.b:
                            this.emissiveColor.B = color.v;
                            break;
                        case ColorType.a:
                            this.emissiveColor.A = color.v;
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

            material.newMaterial = this.pbr;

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
            bool newPbr = this.pbr == null;

            if (newPbr)
            {
                this.pbr = ScriptableObject.CreateInstance<PBRMaterial>();
                this.pbr.alphaMode = MaterialSO.AlphaMode.OPAQUE;
            }

            //Set all values and add them to the operation list
            ops.Add(this.pbr.objectBaseColorFactor.SetValue(this.mainColor));
            ops.Add(this.pbr.objectEmissiveFactor.SetValue(this.emissiveColor));

            ops.Add(this.pbr.objectMetallicFactor.SetValue(this.metalic));
            ops.Add(this.pbr.objectRoughnessFactor.SetValue(1 - this.smoothness));

            ops.Add(this.pbr.objectTextureTilingOffset.SetValue(this.globalOffset));
            ops.Add(this.pbr.objectTextureTilingScale.SetValue(this.globalTilling));

            MaterialMemory.GetMaterialFromMaterialSO(this.pbr, (m) => { });// update material;

            if (newPbr)
            {
                transaction.AddIfNotNull(this.pbr.GetLoadEntity());
                TransactionHelper.Dispatch(transaction);

                UMI3DEnvironment.Instance.GetComponentInChildren<UMI3DScene>().PreloadedMaterials.Add(this.pbr);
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