using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Intraverse.Common.Extensions;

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
            nameInput = new CustomTextField(inspectorUi.Q<TextField>("nameInput"));
            nameInput.OnValueChanged += (value, b) =>
            {
                var message = new SetNameGateMessage { name = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Label input
            labelInput = new CustomTextField(inspectorUi.Q<TextField>("labelInput"));
            labelInput.OnValueChanged += (value, b) =>
            {
                var message = new SetLabelGateMessage { label = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Spawn Point Offset
            spawnPointOffsetInput = new CustomVector3Field("Offset", inspectorUi.Q<VisualElement>("spawnPointOffsetInput"));
            spawnPointOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            spawnPointOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            spawnPointOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetSpawnPointOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Spawn Point Radius
            spawnPointRadiusInput = new CustomFloatField(inspectorUi.Q<TextField>("spawnPointRadiusInput"));
            spawnPointRadiusInput.OnValueChanged += (value, b) =>
            {
                var message = new SetSpawnPointRadiusGateMessage { radius = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            //Player orientation
            spawnOrientationInput = new CustomFloatField(inspectorUi.Q<TextField>("spawnOrientationInput"));
            spawnOrientationInput.OnValueChanged += (angle, addUndo) =>
            {
                var message = new SetSpawnOrientationGateMessage { spawnOrientation = angle };
                SketchAPI.SendMessageToComponents(message, Components, addUndo);
            };

            // Is An Interaction
            isAnInteractionInput = new CustomToggleField(inspectorUi.Q<Toggle>("isAnInteractionInput"));
            isAnInteractionInput.OnValueChanged += (value) =>
            {
                var message = new SetIsAnInteractionGateMessage { isAnInteraction = value };
                SketchAPI.SendMessageToComponents(message, Components, true);
            };

            // Interaction Distance
            interactionDistanceInput = new CustomFloatField(inspectorUi.Q<TextField>("interactionDistanceInput"));
            interactionDistanceInput.OnValueChanged += (value, b) =>
            {
                var message = new SetInteractionDistanceGateMessage { interactionDistance = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Interaction Container
            interactionContainer = inspectorUi.Q<VisualElement>("interactionContainer");

            // None Collider Container
            noneColliderContainer = inspectorUi.Q<VisualElement>("noneColliderContainer");

            // Cylinder Collider Container
            cylinderColliderContainer = inspectorUi.Q<VisualElement>("cylinderColliderContainer");

            // Box Collider Container
            boxColliderContainer = inspectorUi.Q<VisualElement>("boxColliderContainer");

            // Multi Select Information Container
            multiSelectInteractionInformationContainer = inspectorUi.Q<VisualElement>("multiSelectInteractionInformationContainer");

            // Multi Select Information Container
            multiSelectColliderInformationContainer = inspectorUi.Q<VisualElement>("multiSelectColliderInformationContainer");

            // Cylinder Collider Offset
            cylinderColliderOffsetInput = new CustomVector3Field("Offset", inspectorUi.Q<VisualElement>("cylinderColliderOffsetInput"));
            cylinderColliderOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            cylinderColliderOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            cylinderColliderOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetCylinderColliderOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Cylinder Collider Radius
            cylinderColliderRadiusInput = new CustomFloatField(inspectorUi.Q<TextField>("cylinderColliderRadiusInput"));
            cylinderColliderRadiusInput.OnValueChanged += (value, b) =>
            {
                var message = new SetCylinderColliderRadiusGateMessage { radius = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Cylinder Collider Height
            cylinderColliderHeightInput = new CustomFloatField(inspectorUi.Q<TextField>("cylinderColliderHeightInput"));
            cylinderColliderHeightInput.OnValueChanged += (value, b) =>
            {
                var message = new SetCylinderColliderHeightGateMessage { height = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Box Collider Offset
            boxColliderOffsetInput = new CustomVector3Field("Offset", inspectorUi.Q<VisualElement>("boxColliderOffsetInput"));
            boxColliderOffsetInput.OnXChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetXGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            boxColliderOffsetInput.OnYChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetYGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };
            boxColliderOffsetInput.OnZChanged += (value, b) =>
            {
                var message = new SetBoxColliderOffsetZGateMessage { offset = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Box Collider Width
            boxColliderWidthInput = new CustomFloatField(inspectorUi.Q<TextField>("boxColliderWidthInput"));
            boxColliderWidthInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderWidthGateMessage { width = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Box Collider Height
            boxColliderHeightInput = new CustomFloatField(inspectorUi.Q<TextField>("boxColliderHeightInput"));
            boxColliderHeightInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderHeightGateMessage { height = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Cylinder Collider Depth
            boxColliderDepthInput = new CustomFloatField(inspectorUi.Q<TextField>("boxColliderDepthInput"));
            boxColliderDepthInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderDepthGateMessage { depth = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // Cylinder Collider Angle
            boxColliderAngleInput = new CustomFloatField(inspectorUi.Q<TextField>("boxColliderAngleInput"));
            boxColliderAngleInput.OnValueChanged += (value, b) =>
            {
                var message = new SetBoxColliderAngleGateMessage { angle = value };
                SketchAPI.SendMessageToComponents(message, Components, b);
            };

            // None Collider Button
            noneColliderButton = inspectorUi.Q<Button>("noneColliderButton");
            noneColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsCylinderColliderGateMessage() { isCylinderCollider = false }, Components, true);
                SketchAPI.SendMessageToComponents(new SetIsBoxColliderGateMessage() { isBoxCollider = false }, Components, false);
            };

            // Cylinder Collider Button
            cylinderColliderButton = inspectorUi.Q<Button>("cylinderColliderButton");
            cylinderColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsCylinderColliderGateMessage() { isCylinderCollider = true }, Components, true);
            };

            // Box Collider Button
            boxColliderButton = inspectorUi.Q<Button>("boxColliderButton");
            boxColliderButton.clicked += () =>
            {
                SketchAPI.SendMessageToComponents(new SetIsBoxColliderGateMessage() { isBoxCollider = true }, Components, true);
            };

            // Delete Component
            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private List<Vector3> spawnPointOffsets = new List<Vector3>();
        private List<float> spawnPointRadiuses = new List<float>();
        private List<float> playerOrientations = new List<float>();
        private List<bool> isAnInteractions = new List<bool>();
        private List<float> interactionDistances = new List<float>();
        private List<bool> isCylinderColliders = new List<bool>();
        private List<Vector3> cylinderColliderOffsets = new List<Vector3>();
        private List<float> cylinderColliderRadiuses = new List<float>();
        private List<float> cylinderColliderHeights = new List<float>();
        private List<bool> isBoxColliders = new List<bool>();
        private List<Vector3> boxColliderOffsets = new List<Vector3>();
        private List<float> boxColliderWidths = new List<float>();
        private List<float> boxColliderHeights = new List<float>();
        private List<float> boxColliderDepths = new List<float>();
        private List<float> boxColliderAngles = new List<float>();
        public override void UpdateUI()
        {
            InformationGateMessage message = null;

            var names = new List<string>();
            var labels = new List<string>();
            spawnPointOffsets.Clear();
            spawnPointRadiuses.Clear();
            playerOrientations.Clear();
            isAnInteractions.Clear();
            interactionDistances.Clear();
            isCylinderColliders.Clear();
            cylinderColliderOffsets.Clear();
            cylinderColliderRadiuses.Clear();
            cylinderColliderHeights.Clear();
            isBoxColliders.Clear();
            boxColliderOffsets.Clear();
            boxColliderWidths.Clear();
            boxColliderHeights.Clear();
            boxColliderDepths.Clear();
            boxColliderAngles.Clear();

            foreach (AbstractComponent component in Components)
            {
                message = component.GetInformation() as InformationGateMessage;

                names.Add(message.name);
                labels.Add(message.label);
                spawnPointOffsets.Add(message.spawnPointOffset);
                spawnPointRadiuses.Add(message.spawnPointRadius);
                playerOrientations.Add(message.spawnOrientation);
                isAnInteractions.Add(message.isAnInteraction);
                interactionDistances.Add(message.interactionDistance);
                isCylinderColliders.Add(message.isCylinderCollider);
                cylinderColliderOffsets.Add(message.cylinderColliderOffset);
                cylinderColliderRadiuses.Add(message.cylinderColliderRadius);
                cylinderColliderHeights.Add(message.cylinderColliderHeight);
                isBoxColliders.Add(message.isBoxCollider);
                boxColliderOffsets.Add(message.boxColliderOffset);
                boxColliderWidths.Add(message.boxColliderWidth);
                boxColliderHeights.Add(message.boxColliderHeight);
                boxColliderDepths.Add(message.boxColliderDepth);
                boxColliderAngles.Add(message.boxColliderAngle);
            }

            nameInput.SetValue(names);
            labelInput.SetValue(labels);
            spawnPointOffsetInput.SetValue(spawnPointOffsets);
            spawnPointRadiusInput.SetValue(spawnPointRadiuses);
            spawnOrientationInput.SetValue(playerOrientations);
            isAnInteractionInput.SetValue(isAnInteractions);
            interactionDistanceInput.SetValue(interactionDistances);
            cylinderColliderOffsetInput.SetValue(cylinderColliderOffsets);
            cylinderColliderRadiusInput.SetValue(cylinderColliderRadiuses);
            cylinderColliderHeightInput.SetValue(cylinderColliderHeights);
            boxColliderOffsetInput.SetValue(boxColliderOffsets);
            boxColliderWidthInput.SetValue(boxColliderWidths);
            boxColliderHeightInput.SetValue(boxColliderHeights);
            boxColliderDepthInput.SetValue(boxColliderDepths);
            boxColliderAngleInput.SetValue(boxColliderAngles);

            bool b1 = isCylinderColliders.All(b => !b) && isBoxColliders.All(b => !b);
            bool b2 = isCylinderColliders.All(b => b);
            bool b3 = isBoxColliders.All(b => b);

            SetCollider(noneColliderButton, noneColliderContainer, b1);
            SetCollider(cylinderColliderButton, cylinderColliderContainer, b2);
            SetCollider(boxColliderButton, boxColliderContainer, b3);
            multiSelectColliderInformationContainer.style.display = (!b1 && !b2 && !b3) ? DisplayStyle.Flex : DisplayStyle.None;

            if (isAnInteractions.All(b => b))
            {
                interactionContainer.Display();
                multiSelectInteractionInformationContainer.Hide();
            }
            else if (isAnInteractions.All(b => !b))
            {
                interactionContainer.Hide();
                multiSelectInteractionInformationContainer.Hide();
            }
            else
            {
                interactionContainer.Hide();
                multiSelectInteractionInformationContainer.Display();
            }
        }

        Color transparent = new Color(1, 1, 1, 0);
        Color visible = new Color(1, 1, 1, 1);
        private void SetCollider(Button button, VisualElement container, bool active)
        {
            container.style.display = active ? DisplayStyle.Flex : DisplayStyle.None;

            button.pickingMode = active ? PickingMode.Ignore : PickingMode.Position;

            button.style.borderBottomColor = active ? transparent : visible;
            button.style.borderLeftColor = active ? visible : transparent;
            button.style.borderRightColor = active ? visible : transparent;
            button.style.borderTopColor = active ? visible : transparent;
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
            if (isBoxColliders.Count(b => b) > 0)
                helper = new GameObject("helper");

            try
            {
                Transform currentSelected = null;

                for (int i = 0; i < SketchAPI.CurrentItemsSelected.Count; i++)
                {
                    currentSelected = SketchAPI.CurrentItemsSelected[i].transform;

                    scl = currentSelected.lossyScale;

                    Vector3 center = currentSelected.TransformPointUnscaled (new Vector3(spawnPointOffsets[i].x, spawnPointOffsets[i].y, spawnPointOffsets[i].z));
                    float orientationLenght = 1f;

                    if (spawnPointRadiuses[i] != 0)
                    {
                        CircleGizmo.Draw(center, spawnPointRadiuses[i], Mathf.Clamp(spawnPointRadiuses[i] * 5, 30, 100), Vector3.forward, Vector3.up, GizmoDrawer.DefaultMaterial);
                        orientationLenght = Mathf.Clamp(spawnPointRadiuses[i] / 5, .5f, 50f);
                    }
                    else
                    {
                        LineGizmo.Draw(center + Vector3.up * 0.5f, center + Vector3.down * 0.5f, GizmoDrawer.DefaultMaterial);
                        LineGizmo.Draw(center + Vector3.left * 0.5f, center + Vector3.right * 0.5f, GizmoDrawer.DefaultMaterial);
                        LineGizmo.Draw(center + Vector3.forward * 0.5f, center + Vector3.back * 0.5f, GizmoDrawer.DefaultMaterial);
                    }

                    //Draw orientation
                    SimpleArrowGizmo.Draw(center, Quaternion.Euler(0, playerOrientations[i], 0) * Vector3.forward, orientationLenght, 40, false, GizmoDrawer.DefaultMaterial);

                    Color gizmoColor = new Color(0, 85f / 255, 213f / 255);

                    if (isAnInteractions[i])
                    {
                        CircleGizmo.Draw(currentSelected.position, interactionDistances[i], 30, currentSelected.up, currentSelected.forward, gizmoColor);
                        CircleGizmo.Draw(currentSelected.position, interactionDistances[i], 30, currentSelected.up, currentSelected.right, gizmoColor);
                        CircleGizmo.Draw(currentSelected.position, interactionDistances[i], 30, currentSelected.right, currentSelected.up, gizmoColor);
                    }

                    if (isCylinderColliders[i])
                    {
                        GL.Color(Color.red);
                        center = currentSelected.TransformPoint(new Vector3(cylinderColliderOffsets[i].x, cylinderColliderOffsets[i].y, cylinderColliderOffsets[i].z));
                        Vector3 centerDown = center + currentSelected.TransformPoint(0, cylinderColliderHeights[i] / 2f, 0);
                        Vector3 centerUp = center + currentSelected.TransformPoint(0, -cylinderColliderHeights[i] / 2f, 0);

                        CircleGizmo.Draw(centerDown, scl.x * cylinderColliderRadiuses[i], Mathf.Clamp(cylinderColliderRadiuses[i] * 5, 30, 100), currentSelected.forward, currentSelected.up, GizmoDrawer.SecondMaterial);
                        CircleGizmo.Draw(centerUp, scl.x *  cylinderColliderRadiuses[i], Mathf.Clamp(cylinderColliderRadiuses[i] * 2, 30, 100), currentSelected.forward, currentSelected.up, GizmoDrawer.SecondMaterial);

                        int nb = (int)Mathf.Clamp(cylinderColliderRadiuses[i] * 5, 10, 100);
                        Vector3 off = Vector3.zero;

                        for (int j = 0; j < nb; j++)
                        {
                            Vector3 radius = Quaternion.AngleAxis(j * 360f/nb, currentSelected.up) * currentSelected.forward * scl.x * cylinderColliderRadiuses[i];
                            LineGizmo.Draw(centerDown + radius, centerUp + radius, GizmoDrawer.SecondMaterial);
                        }
                    }
                    else if (isBoxColliders[i])
                    {
                        helper.transform.SetParent(SketchAPI.CurrentItemsSelected[i].transform);

                        helper.transform.localPosition = boxColliderOffsets[i];
                        helper.transform.localRotation = Quaternion.Euler(0, boxColliderAngles[i], 0);
                        helper.transform.localScale = Vector3.one;

                        BoxGizmo.DisplayBox(helper.transform, helper.transform.position, Vector3.Scale(scl, new Vector3(boxColliderWidths[i], boxColliderHeights[i], boxColliderDepths[i])), Color.red, GizmoDrawer.SecondMaterial);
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