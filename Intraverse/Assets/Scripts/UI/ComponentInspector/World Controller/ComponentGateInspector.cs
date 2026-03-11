using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
#if UNITY_REFERENCES
using Intraverse.Common.Extensions;
#endif
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentGateInspector : AbstractModifierInspector
    {
        private CustomTextField nameInput;
        private CustomTextField labelInput;

        private CustomVector3Field spawnPointOffsetInput;
        private CustomFloatField spawnPointRadiusInput;
        private CustomFloatField spawnOrientationInput;

        private CustomToggleField isAnInteractionInput;
        private CustomFloatField interactionDistanceInput;

        private Button noneColliderButton;
        private Button cylinderColliderButton;
        private Button boxColliderButton;

        private CustomVector3Field cylinderColliderOffsetInput;
        private CustomFloatField cylinderColliderRadiusInput;
        private CustomFloatField cylinderColliderHeightInput;

        private CustomVector3Field boxColliderOffsetInput;
        private CustomFloatField boxColliderWidthInput;
        private CustomFloatField boxColliderHeightInput;
        private CustomFloatField boxColliderDepthInput;
        private CustomFloatField boxColliderAngleInput;

        private VisualElement interactionContainer;
        private VisualElement multiSelectInteractionInformationContainer;

        private VisualElement noneColliderContainer;
        private VisualElement cylinderColliderContainer;
        private VisualElement boxColliderContainer;
        private VisualElement multiSelectColliderInformationContainer;

        public ComponentGateInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }

        public override void BindUI()
        {
            // Text input
            this.nameInput = new CustomTextField(this.inspectorUi.Q<TextField>("nameInput"));
            this.nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameGateMessage { name = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Label input
            this.labelInput = new CustomTextField(this.inspectorUi.Q<TextField>("labelInput"));
            this.labelInput.OnValueChanged += (value, b) =>
            {
                var message = new SetLabelGateMessage { label = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Spawn Point Offset
            this.spawnPointOffsetInput = new CustomVector3Field("Offset", this.inspectorUi.Q<VisualElement>("spawnPointOffsetInput"));
            this.spawnPointOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.spawnPointOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.spawnPointOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Spawn Point Radius
            this.spawnPointRadiusInput = new CustomFloatField(this.inspectorUi.Q<TextField>("spawnPointRadiusInput"));
            this.spawnPointRadiusInput.OnValueChanged += (value, b) =>
            {
                var message = new SetSpawnPointRadiusGateMessage { radius = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            //Player orientation
            this.spawnOrientationInput = new CustomFloatField(this.inspectorUi.Q<TextField>("spawnOrientationInput"));
            this.spawnOrientationInput.OnValueChanged += (angle, addUndo) =>
            {
                var message = new SetSpawnOrientationGateMessage { spawnOrientation = angle };
                SketchAPI.SendMessageToComponents(message, this.Components, addUndo);
            };

            // Is An Interaction
            this.isAnInteractionInput = new CustomToggleField(this.inspectorUi.Q<Toggle>("isAnInteractionInput"));
            this.isAnInteractionInput.OnValueChanged += (value) =>
            {
                var message = new SetIsAnInteractionGateMessage { isAnInteraction = value };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };

            // Interaction Distance
            this.interactionDistanceInput = new CustomFloatField(this.inspectorUi.Q<TextField>("interactionDistanceInput"));
            this.interactionDistanceInput.OnValueChanged += (value, b) =>
            {
                var message = new SetInteractionDistanceGateMessage { interactionDistance = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Interaction Container
            this.interactionContainer = this.inspectorUi.Q<VisualElement>("interactionContainer");

            // None Collider Container
            this.noneColliderContainer = this.inspectorUi.Q<VisualElement>("noneColliderContainer");

            // Cylinder Collider Container
            this.cylinderColliderContainer = this.inspectorUi.Q<VisualElement>("cylinderColliderContainer");

            // Box Collider Container
            this.boxColliderContainer = this.inspectorUi.Q<VisualElement>("boxColliderContainer");

            // Multi Select Information Container
            this.multiSelectInteractionInformationContainer = this.inspectorUi.Q<VisualElement>("multiSelectInteractionInformationContainer");

            // Multi Select Information Container
            this.multiSelectColliderInformationContainer = this.inspectorUi.Q<VisualElement>("multiSelectColliderInformationContainer");

            // Cylinder Collider Offset
            this.cylinderColliderOffsetInput = new CustomVector3Field("Offset", this.inspectorUi.Q<VisualElement>("cylinderColliderOffsetInput"));
            this.cylinderColliderOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.cylinderColliderOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.cylinderColliderOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Cylinder Collider Radius
            this.cylinderColliderRadiusInput = new CustomFloatField(this.inspectorUi.Q<TextField>("cylinderColliderRadiusInput"));
            this.cylinderColliderRadiusInput.OnValueChanged += (value, b) =>
            {
                var message = new SetCylinderColliderRadiusGateMessage { radius = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Cylinder Collider Height
            this.cylinderColliderHeightInput = new CustomFloatField(this.inspectorUi.Q<TextField>("cylinderColliderHeightInput"));
            this.cylinderColliderHeightInput.OnValueChanged += (value, b) =>
            {
                var message = new SetCylinderColliderHeightGateMessage { height = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Box Collider Offset
            this.boxColliderOffsetInput = new CustomVector3Field("Offset", this.inspectorUi.Q<VisualElement>("boxColliderOffsetInput"));
            this.boxColliderOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.boxColliderOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };
            this.boxColliderOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Box Collider Width
            this.boxColliderWidthInput = new CustomFloatField(this.inspectorUi.Q<TextField>("boxColliderWidthInput"));
            this.boxColliderWidthInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderWidthGateMessage { width = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Box Collider Height
            this.boxColliderHeightInput = new CustomFloatField(this.inspectorUi.Q<TextField>("boxColliderHeightInput"));
            this.boxColliderHeightInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderHeightGateMessage { height = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Cylinder Collider Depth
            this.boxColliderDepthInput = new CustomFloatField(this.inspectorUi.Q<TextField>("boxColliderDepthInput"));
            this.boxColliderDepthInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderDepthGateMessage { depth = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // Cylinder Collider Angle
            this.boxColliderAngleInput = new CustomFloatField(this.inspectorUi.Q<TextField>("boxColliderAngleInput"));
            this.boxColliderAngleInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderAngleGateMessage { angle = value };
                SketchAPI.SendMessageToComponents(message, this.Components, b);
            };

            // None Collider Button
            this.noneColliderButton = this.inspectorUi.Q<Button>("noneColliderButton");
            this.noneColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsCylinderColliderGateMessage() { isCylinderCollider = false }, this.Components, true);
                SketchAPI.SendMessageToComponents(new SetIsBoxColliderGateMessage() { isBoxCollider = false }, this.Components, false);
            };

            // Cylinder Collider Button
            this.cylinderColliderButton = this.inspectorUi.Q<Button>("cylinderColliderButton");
            this.cylinderColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsCylinderColliderGateMessage() { isCylinderCollider = true }, this.Components, true);
            };

            // Box Collider Button
            this.boxColliderButton = this.inspectorUi.Q<Button>("boxColliderButton");
            this.boxColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsBoxColliderGateMessage() { isBoxCollider = true }, this.Components, true);
            };

            // Delete Component
            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private List<Vector3> spawnPointOffsets = new();
        private List<float> spawnPointRadiuses = new();
        private List<float> playerOrientations = new();
        private List<bool> isAnInteractions = new();
        private List<float> interactionDistances = new();
        private List<bool> isCylinderColliders = new();
        private List<Vector3> cylinderColliderOffsets = new();
        private List<float> cylinderColliderRadiuses = new();
        private List<float> cylinderColliderHeights = new();
        private List<bool> isBoxColliders = new();
        private List<Vector3> boxColliderOffsets = new();
        private List<float> boxColliderWidths = new();
        private List<float> boxColliderHeights = new();
        private List<float> boxColliderDepths = new();
        private List<float> boxColliderAngles = new();
        public override void UpdateUI()
        {
            InformationGateMessage message = null;

            var names = new List<string>();
            var labels = new List<string>();
            this.spawnPointOffsets.Clear();
            this.spawnPointRadiuses.Clear();
            this.playerOrientations.Clear();
            this.isAnInteractions.Clear();
            this.interactionDistances.Clear();
            this.isCylinderColliders.Clear();
            this.cylinderColliderOffsets.Clear();
            this.cylinderColliderRadiuses.Clear();
            this.cylinderColliderHeights.Clear();
            this.isBoxColliders.Clear();
            this.boxColliderOffsets.Clear();
            this.boxColliderWidths.Clear();
            this.boxColliderHeights.Clear();
            this.boxColliderDepths.Clear();
            this.boxColliderAngles.Clear();

            foreach (AbstractComponent component in this.Components)
            {
                message = component.GetInformation() as InformationGateMessage;

                names.Add(message.name);
                labels.Add(message.label);
                this.spawnPointOffsets.Add(message.spawnPointOffset);
                this.spawnPointRadiuses.Add(message.spawnPointRadius);
                this.playerOrientations.Add(message.spawnOrientation);
                this.isAnInteractions.Add(message.isAnInteraction);
                this.interactionDistances.Add(message.interactionDistance);
                this.isCylinderColliders.Add(message.isCylinderCollider);
                this.cylinderColliderOffsets.Add(message.cylinderColliderOffset);
                this.cylinderColliderRadiuses.Add(message.cylinderColliderRadius);
                this.cylinderColliderHeights.Add(message.cylinderColliderHeight);
                this.isBoxColliders.Add(message.isBoxCollider);
                this.boxColliderOffsets.Add(message.boxColliderOffset);
                this.boxColliderWidths.Add(message.boxColliderWidth);
                this.boxColliderHeights.Add(message.boxColliderHeight);
                this.boxColliderDepths.Add(message.boxColliderDepth);
                this.boxColliderAngles.Add(message.boxColliderAngle);
            }

            this.nameInput.SetValue(names);
            this.labelInput.SetValue(labels);
            this.spawnPointOffsetInput.SetValue(this.spawnPointOffsets);
            this.spawnPointRadiusInput.SetValue(this.spawnPointRadiuses);
            this.spawnOrientationInput.SetValue(this.playerOrientations);
            this.isAnInteractionInput.SetValue(this.isAnInteractions);
            this.interactionDistanceInput.SetValue(this.interactionDistances);
            this.cylinderColliderOffsetInput.SetValue(this.cylinderColliderOffsets);
            this.cylinderColliderRadiusInput.SetValue(this.cylinderColliderRadiuses);
            this.cylinderColliderHeightInput.SetValue(this.cylinderColliderHeights);
            this.boxColliderOffsetInput.SetValue(this.boxColliderOffsets);
            this.boxColliderWidthInput.SetValue(this.boxColliderWidths);
            this.boxColliderHeightInput.SetValue(this.boxColliderHeights);
            this.boxColliderDepthInput.SetValue(this.boxColliderDepths);
            this.boxColliderAngleInput.SetValue(this.boxColliderAngles);

            bool b1 = this.isCylinderColliders.All(b => !b) && this.isBoxColliders.All(b => !b);
            bool b2 = this.isCylinderColliders.All(b => b);
            bool b3 = this.isBoxColliders.All(b => b);

            SetCollider(this.noneColliderButton, this.noneColliderContainer, b1);
            SetCollider(this.cylinderColliderButton, this.cylinderColliderContainer, b2);
            SetCollider(this.boxColliderButton, this.boxColliderContainer, b3);
            this.multiSelectColliderInformationContainer.style.display = (!b1 && !b2 && !b3) ? DisplayStyle.Flex : DisplayStyle.None;

            if (this.isAnInteractions.All(b => b))
            {
                this.interactionContainer.Display();
                this.multiSelectInteractionInformationContainer.Hide();
            }
            else if (this.isAnInteractions.All(b => !b))
            {
                this.interactionContainer.Hide();
                this.multiSelectInteractionInformationContainer.Hide();
            }
            else
            {
                this.interactionContainer.Hide();
                this.multiSelectInteractionInformationContainer.Display();
            }
        }

        Color transparent = new(1, 1, 1, 0);
        Color visible = new(1, 1, 1, 1);
        private void SetCollider(Button button, VisualElement container, bool active)
        {
            container.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;

            button.pickingMode = active ? PickingMode.Ignore : PickingMode.Position;

            button.style.borderBottomColor = active ? this.transparent : this.visible;
            button.style.borderLeftColor = active ? this.visible : this.transparent;
            button.style.borderRightColor = active ? this.visible : this.transparent;
            button.style.borderTopColor = active ? this.visible : this.transparent;
        }

        public override void Display(VisualElement parent)
        {
            base.Display(parent);
            GizmoDrawer.AddGizmoToDraw(DisplayGizmoHelper);
        }

        public override void Hide()
        {
            base.Hide();
            GizmoDrawer.RemoveGizmoToDraw(DisplayGizmoHelper);
        }

        private void DisplayGizmoHelper()
        {
            Vector3 scl;

            GameObject helper = null;
            if (this.isBoxColliders.Count(b => b) > 0)
                helper = new GameObject("helper");

            try
            {
                Transform currentSelected = null;

                for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
                {
                    currentSelected = SketchAPI.CurrentItemsSelected[i].transform;

                    scl = currentSelected.lossyScale;

                    Vector3 center =
#if UNITY_REFERENCES
                        currentSelected.TransformPointUnscaled(new Vector3(this.spawnPointOffsets[i].x, this.spawnPointOffsets[i].y, this.spawnPointOffsets[i].z));
#else
                        new();
#endif
                    float orientationLenght = 1f;

                    if (this.spawnPointRadiuses[i] != 0)
                    {
                        CircleGizmo.Draw(center, this.spawnPointRadiuses[i], Mathf.Clamp(this.spawnPointRadiuses[i] * 5, 30, 100), Vector3.forward, Vector3.up, GizmoDrawer.DefaultMaterial);
                        orientationLenght = Mathf.Clamp(this.spawnPointRadiuses[i] / 5, .5f, 50f);
                    }
                    else
                    {
                        LineGizmo.Draw(center + Vector3.up * 0.5f, center + Vector3.down * 0.5f, GizmoDrawer.DefaultMaterial);
                        LineGizmo.Draw(center + Vector3.left * 0.5f, center + Vector3.right * 0.5f, GizmoDrawer.DefaultMaterial);
                        LineGizmo.Draw(center + Vector3.forward * 0.5f, center + Vector3.back * 0.5f, GizmoDrawer.DefaultMaterial);
                    }

                    //Draw orientation
                    SimpleArrowGizmo.Draw(center, Quaternion.Euler(0, this.playerOrientations[i], 0) * Vector3.forward, orientationLenght, 40, false, GizmoDrawer.DefaultMaterial);

                    Color gizmoColor = new(0, 85f / 255, 213f / 255);

                    if (this.isAnInteractions[i])
                    {
                        CircleGizmo.Draw(currentSelected.position, this.interactionDistances[i], 30, currentSelected.up, currentSelected.forward, gizmoColor);
                        CircleGizmo.Draw(currentSelected.position, this.interactionDistances[i], 30, currentSelected.up, currentSelected.right, gizmoColor);
                        CircleGizmo.Draw(currentSelected.position, this.interactionDistances[i], 30, currentSelected.right, currentSelected.up, gizmoColor);
                    }

                    if (this.isCylinderColliders[i])
                    {
                        GL.Color(Color.red);
                        center = currentSelected.TransformPoint(new Vector3(this.cylinderColliderOffsets[i].x, this.cylinderColliderOffsets[i].y, this.cylinderColliderOffsets[i].z));
                        Vector3 centerDown = center + currentSelected.TransformPoint(0, this.cylinderColliderHeights[i] / 2f, 0);
                        Vector3 centerUp = center + currentSelected.TransformPoint(0, -this.cylinderColliderHeights[i] / 2f, 0);

                        CircleGizmo.Draw(centerDown, scl.x * this.cylinderColliderRadiuses[i], Mathf.Clamp(this.cylinderColliderRadiuses[i] * 5, 30, 100), currentSelected.forward, currentSelected.up, GizmoDrawer.SecondMaterial);
                        CircleGizmo.Draw(centerUp, scl.x * this.cylinderColliderRadiuses[i], Mathf.Clamp(this.cylinderColliderRadiuses[i] * 2, 30, 100), currentSelected.forward, currentSelected.up, GizmoDrawer.SecondMaterial);

                        int nb = (int)Mathf.Clamp(this.cylinderColliderRadiuses[i] * 5, 10, 100);
                        Vector3 off = Vector3.zero;

                        for (int j = 0; j < nb; j++)
                        {
                            Vector3 radius = Quaternion.AngleAxis(j * 360f / nb, currentSelected.up) * currentSelected.forward * scl.x * this.cylinderColliderRadiuses[i];
                            LineGizmo.Draw(centerDown + radius, centerUp + radius, GizmoDrawer.SecondMaterial);
                        }
                    }
                    else if (this.isBoxColliders[i])
                    {
                        helper.transform.SetParent(SketchAPI.CurrentItemsSelected[i].transform);

                        helper.transform.localPosition = this.boxColliderOffsets[i];
                        helper.transform.localRotation = Quaternion.Euler(0, this.boxColliderAngles[i], 0);
                        helper.transform.localScale = Vector3.one;

                        BoxGizmo.DisplayBox(helper.transform, helper.transform.position, Vector3.Scale(scl, new Vector3(this.boxColliderWidths[i], this.boxColliderHeights[i], this.boxColliderDepths[i])), Color.red, GizmoDrawer.SecondMaterial);
                    }
                }
            }
            catch
            {

            }

            if (helper != null)
                UnityEngine.Object.Destroy(helper);
        }
    }
}