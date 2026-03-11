using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using DigitalTwinMaker.Viewport;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentManipulationGrabInspector : ComponentAbstractManipulationInspector
    {
        private AssetGraphPanel currentInspectedPanel;
        private CustomAssetInput referentialFrameInput;
        private CustomDropdownMenu<ManipulationOperationGrabReleaseMode> releaseModeInput;

        public ComponentManipulationGrabInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        #region Component Abstract Manipulation Inspector

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void AddOperation()
        {
            var message = new InformationOperationGrabMessage { targetPosition = this.currentInspectedPanel.transform.position, targetRotation = this.currentInspectedPanel.transform.rotation };
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="operationUI"></param>
        /// <param name="message"></param>
        protected override void BindSpecificOperationUI(VisualElement operationUI, InformationManipulationOperationMessage message)
        {
            if (message is InformationOperationGrabMessage grabOperation)
            {
                var distanceTolerance = new CustomFloatField(operationUI.Q<TextField>("distanceTolerance"));
                distanceTolerance.SetValue(new List<float> { grabOperation.distanceTolerance });
                distanceTolerance.OnValueChanged += (t, b) =>
                {
                    grabOperation.distanceTolerance = t;
                };

                var rotationTolerance = new CustomFloatField(operationUI.Q<TextField>("rotationTolerance"));
                rotationTolerance.SetValue(new List<float> { grabOperation.rotationTolerance });
                rotationTolerance.OnValueChanged += (t, b) =>
                {
                    grabOperation.rotationTolerance = t;
                };

                var checkRotation = new CustomToggleField(operationUI.Q<Toggle>("checkRotationToggle"));
                checkRotation.SetValue(grabOperation.checkRotation);
                checkRotation.OnValueChanged += (v) =>
                {
                    grabOperation.checkRotation = v;
                    if (!v)
                        operationUI.Q<VisualElement>("rotationToleranceContainer").style.display = DisplayStyle.None;
                    else
                        operationUI.Q<VisualElement>("rotationToleranceContainer").style.display = DisplayStyle.Flex;
                };
                if (checkRotation.Value)
                    operationUI.Q<VisualElement>("rotationToleranceContainer").style.display = DisplayStyle.Flex;
                else
                    operationUI.Q<VisualElement>("rotationToleranceContainer").style.display = DisplayStyle.None;

                this.referentialFrameInput = operationUI.Q<VisualElement>("referentialFrameInput").Q<CustomAssetInput>();
                this.referentialFrameInput.SetUp("Destination reference", CheckIfFrameIsAllowed, "Add reference from scene hierarchy");
                this.referentialFrameInput.SetValueWithoutNotify(UIManager.Instance.inspectorPanel.FindPanel(grabOperation.referentialFrameId));
                this.referentialFrameInput.OnValueChanged += (v) =>
                {
                    if (v is not AssetGraphPanel panel)
                    {
                        grabOperation.referentialFrameId = -1;
                        grabOperation.referentialAssociatedProductId = -1;
                        grabOperation.referentialFrameName = string.Empty;
                    }
                    else if (panel.type == GraphPanelType.Part)
                    {
                        grabOperation.referentialFrameId = -1;
                        grabOperation.referentialAssociatedProductId = (panel.GetData() as GenericPart).Product.id;
                        grabOperation.referentialFrameName = panel.GetName();
                    }
                    else
                    {
                        grabOperation.referentialFrameId = panel.Id;
                        grabOperation.referentialAssociatedProductId = -1;
                        grabOperation.referentialFrameName = string.Empty;
                    }
                };
            }
        }

        /// <summary>
        /// Check if a referential frame is allowed.
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        private bool CheckIfFrameIsAllowed(IDragForAssetInput asset)
        {
            if (asset is not AssetGraphPanel panel)
            {
                this.referentialFrameInput.DisplayErrorMessage("You can only drag an asset from the scene");
                return false;
            }

            if (panel == this.currentInspectedPanel)
            {
                this.referentialFrameInput.DisplayErrorMessage("An asset can not be its own referential frame.");
                return false;
            }

            if (this.currentInspectedPanel.type == GraphPanelType.Part)
            {
                if (panel.type == GraphPanelType.Product)
                {
                    bool res = (panel.GetData() as GenericProduct).id == (this.currentInspectedPanel.GetData() as GenericPart).Product.id;
                    if (!res)
                    {
                        this.referentialFrameInput.DisplayErrorMessage("Please, choose an object which is part of the same hierarchical object.");
                    }

                    return res;
                }
                else if (panel.type == GraphPanelType.Part)
                {
                    bool res = (panel.GetData() as GenericPart).Product.id == (this.currentInspectedPanel.GetData() as GenericPart).Product.id;
                    if (!res)
                    {
                        this.referentialFrameInput.DisplayErrorMessage("Please, choose an object which is part of the same hierarchical object.");
                    }

                    return res;
                }
                else
                {
                    this.referentialFrameInput.DisplayErrorMessage("Please, choose an object which is part of the same hierarchical object.");
                    return false;
                }
            }
            else
            {
                return true;
            }
        }

        private Coroutine editGhostCoroutine = null;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="messageValues"></param>
        public override void DisplayOperations(List<List<InformationManipulationOperationMessage>> messageValues)
        {
            if (messageValues.Count > 1)
            {
            }
            else
            {
                List<InformationManipulationOperationMessage> operations = messageValues[0];

                foreach (InformationManipulationOperationMessage op in operations)
                {
                    TemplateContainer operationUI = this.operationTreeAsset.CloneTree();
                    BindOperationUI(operationUI, op);

                    var grabOp = op as InformationOperationGrabMessage;

                    VisualElement entry = this.operationEntry.CloneTree();
                    Label label = entry.Q<Label>();
                    label.text = string.IsNullOrEmpty(op.name) ? "New operation" : op.name;
                    var editGhostButton = new Button { text = "" };
                    editGhostButton.AddToClassList("enableComponentGizmoBtn");
                    editGhostButton.clickable.clicked += () =>
                    {
                        ComponentGizmo.ComponentData = new GrabComponentData(typeof(InformationOperationGrabMessage), grabOp.id);

                        ComponentGizmo.EnableGizmo();
                        ComponentGizmo.SetTranslationDOF(Vector3.one);
                        ComponentGizmo.SetRotationDOF(Vector3.one);
                        ComponentGizmo.EnableScaleModification(false);
                        ComponentGizmo.SetPosition(grabOp.targetPosition);
                        ComponentGizmo.SetRotation(grabOp.targetRotation);
                        if (this.editGhostCoroutine != null)
                            UIManager.StopCoroutine(this.editGhostCoroutine);
                        this.editGhostCoroutine = UIManager.StartCoroutine(EditGhostTransform(grabOp));
                    };
                    label.parent.Insert(1, editGhostButton);
                    entry.Q<Button>("editOperation").clickable.clicked += () => UIManager.Instance.operationMakerPopUp.OpenAndSetUpPopUp(this, op, operationUI);
                    entry.Q<Button>("removeOperation").clickable.clicked += () => SketchAPI.SendMessageToComponents(new RemoveManipulationOperationMessage { operationId = op.id }, this.Components, true);
                    this.operationContainer.Add(entry);

                    if (ComponentGizmo.ComponentData is GrabComponentData data && ComponentGizmo.IsEnabled)
                    {
                        if (data.type == typeof(InformationOperationGrabMessage) && data.id == grabOp.id)
                        {
                            ComponentGizmo.SetPosition(grabOp.targetPosition);
                            ComponentGizmo.SetRotation(grabOp.targetRotation);
                        }
                    }
                }
            }
        }

        private IEnumerator EditGhostTransform(InformationOperationGrabMessage grabMsg)
        {
            Vector3 lastPosition = ComponentGizmo.Position;
            Quaternion lastRotation = ComponentGizmo.Rotation;

            var wait = new WaitForSeconds(1 / 20f);
            bool hasAddedUndoAction = false;

            while (true)
            {
                if (UIManager.Instance.currentCursorMode == ModeCursor.Move)
                {
                    ComponentGizmo.DisableGizmo();
                    UIManager.StopCoroutine(this.editGhostCoroutine);
                }

                bool hasChanged = false;

                if (Vector3.Distance(ComponentGizmo.Position, lastPosition) > 0.001f)
                {
                    hasChanged = true;
                    lastPosition = ComponentGizmo.Position;
                }

                if (Quaternion.Angle(ComponentGizmo.Rotation, lastRotation) > 0.001f)
                {
                    hasChanged = true;
                    lastRotation = ComponentGizmo.Rotation;
                }

                if (hasChanged)
                {
                    grabMsg.targetPosition = ComponentGizmo.Position;
                    grabMsg.targetRotation = ComponentGizmo.Rotation;

                    var msg = new SetGrabOperationTarget { operationId = grabMsg.id, targetPosition = ComponentGizmo.Position, targetRotation = ComponentGizmo.Rotation };
                    SketchAPI.SendMessageToComponents(msg, this.Components, !hasAddedUndoAction);
                    hasAddedUndoAction = true;
                }

                yield return wait;
            }
        }

        #endregion

        #region Abstract Component Inspector

        public override void BindUI()
        {
            base.BindUI();

            this.releaseModeInput = new CustomDropdownMenu<ManipulationOperationGrabReleaseMode>("Release mode", this.inspectorUi.Q<VisualElement>("releaseModeInput"));
            this.releaseModeInput.OnValueChanged += mode =>
            {
                var message = new SetManipulationGrabAutoRelease { releaseMode = mode };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            };
        }

        public override void UpdateUI()
        {
            base.UpdateUI();
            var releaseModeValues = new List<ManipulationOperationGrabReleaseMode>();

            foreach (AbstractComponent component in this.Components)
            {
                var message = component.GetInformation() as InformationManipulationGrabMessage;
                releaseModeValues.Add(message.releaseMode);
            }

            this.releaseModeInput.SetValues(releaseModeValues);
        }

        public override void Display(VisualElement parent)
        {
            this.currentInspectedPanel = SketchAPI.CurrentItemsSelected[0];
            base.Display(parent);
        }

        public override void Hide()
        {
            base.Hide();

            ComponentGizmo.DisableGizmo();

            if (this.editGhostCoroutine != null)
            {
                UIManager.StopCoroutine(this.editGhostCoroutine);
            }

            ComponentGizmo.ComponentData = null;
        }

        #endregion

        private class GrabComponentData
        {
            public Type type;
            public string id;

            public GrabComponentData(Type t, string str)
            {
                this.type = t;
                this.id = str;
            }
        }
    }
}