#if UNITY_REFERENCES
using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static Intraverse.Common.GenericUIElement.CustomElement.GenericObjectDropdownField;

namespace Intraverse.GraphEditor.Implementation.View
{
    public class IntraverseInputFactoryModule : InputFieldFactoryModule
    {
        private readonly IEventController eventController;

        public IntraverseInputFactoryModule(IEventController eventController)
        {
            this.eventController = eventController;

            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone is not GenericObjectDropdownField dropdown || droppedObject is null)
                    return;

                switch (droppedObject)
                {
                    case AssetGraphPanel panel:

                        Type t = dropdown.userData as Type;

                        if (t == typeof(AbstractAsset))
                        {
                            dropdown.Value = panel.GetData();
                        }
                        else if (t == typeof(AbstractComponent))
                        {
                            dropdown.Value = panel.Components.Values.FirstOrDefault();
                        }

                        break;
                    case ResourceItem item:
                        if ((dropdown.userData as Type) != typeof(ResourceItem))
                            return;

                        dropdown.Value = item.GetInformation();
                        break;
                    default:
                        break;
                }
            };
        }

        /// <inheritdoc/>
        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):
                    return true;
                default:
                    return false;
            }
        }

        public override VisualElement GenerateInput(Type type, Action<object> onValueChanged, string filter, object context)
        {
            VisualElement input = null;

            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):

                    input = new GenericObjectDropdownField(new AssetDropDownUpdater());

                    (input as GenericObjectDropdownField).SetValueWithoutNotify((object)null);
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(AbstractAsset);

                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):

                    input = new GenericObjectDropdownField(new ResourceDropDownUpdater(filter));

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(ResourceItem);

                    (input as GenericObjectDropdownField).SetValueWithoutNotify((object)null);
                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):

                    input = new GenericObjectDropdownField(new ProcessOperationDropdownUpdater(this.eventController));

                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):

                    input = new GenericObjectDropdownField(new ComponentDropdownUpdater(filter));

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(AbstractComponent);

                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):

                    input = new GenericObjectDropdownField(new PoseDropdownUpdater());

                    (input as GenericObjectDropdownField).OnValueChanged += (newValue) => onValueChanged?.Invoke(newValue);

                    break;
                default:
                    break;
            }

            return input;
        }

        public override void SetValueForInput(Type type, VisualElement input, object value)
        {
            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(value);
                    break;
                default:
                    break;
            }
        }

        public override void SetValuesForInput(Type type, VisualElement input, IEnumerable<object> values)
        {
            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):
                    (input as GenericObjectDropdownField)?.SetValueWithoutNotify(values);
                    break;
                default:
                    break;
            }
        }

        #region Dropdown Updater

        public class AssetDropDownUpdater : AbstractDropDownUpdaterStrategy
        {
            public override void Register()
            {
                SketchAPI.OnAssetAdded += NotifyChoicesChanged;
                SketchAPI.OnAssetRemoved += NotifyChoicesChanged;
                SketchAPI.OnAssetLabelModified += NotifyChoicesChanged;
            }

            public override void Unregister()
            {
                SketchAPI.OnAssetAdded -= NotifyChoicesChanged;
                SketchAPI.OnAssetRemoved -= NotifyChoicesChanged;
                SketchAPI.OnAssetLabelModified -= NotifyChoicesChanged;
            }

            private void NotifyChoicesChanged(AbstractAsset _) => NotifyChoicesChanged();

            private void NotifyChoicesChanged(int id) => NotifyChoicesChanged();

            private void NotifyChoicesChanged(int id, string label) => NotifyChoicesChanged();

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                values.Add(null);
                labels.Add("---");

                foreach (AssetGraphPanel asset in UIManager.Instance.inspectorPanel.AssetGraphPanels.OrderBy(a => a.GetName()))
                {
                    values.Add(asset.GetData());
                    string label = asset.GetName();

                    if (asset.GetParent() is not null && asset.GetParent() != SceneGraphPanel.Instance)
                        label += $" ({(asset.GetParent().GetName())})";

                    labels.Add(label);
                }
            }
        }

        public class ResourceDropDownUpdater : AbstractDropDownUpdaterStrategy
        {
            private string filter;

            public ResourceDropDownUpdater(string filter) => this.filter = filter;

            public override void Register()
            {
                SketchAPI.OnResourceAdded += NotifyChoicesChanged;
                SketchAPI.OnResourceModified += NotifyChoicesChanged;
                SketchAPI.OnResourceDeleted += NotifyChoicesChanged;
            }

            public override void Unregister()
            {
                SketchAPI.OnResourceAdded -= NotifyChoicesChanged;
                SketchAPI.OnResourceModified -= NotifyChoicesChanged;
                SketchAPI.OnResourceDeleted -= NotifyChoicesChanged;
            }

            private void NotifyChoicesChanged(ResourceInformation _) => NotifyChoicesChanged();

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                values.Add(null);
                labels.Add("---");

                HashSet<string> authorizedExtensions = new();
                bool useFilter = false;

                if (!string.IsNullOrEmpty(this.filter))
                {
                    if (this.filter.StartsWith(GraphEditorFilter.extensionFilter))
                    {
                        useFilter = true;
                        authorizedExtensions = new(this.filter[GraphEditorFilter.extensionFilter.Length..].Split(";"));
                    }
                    else
                    {
                        UnityEngine.Debug.LogWarning("Filter not supported " + this.filter);
                    }
                }

                foreach (AbstractAssetItem asset in UIManager.Instance.assetsPanel.ResourceItems.OrderBy(a => a.AssetName))
                {
                    if (asset is not ResourceItem resource)
                        continue;

                    if (!useFilter || (useFilter && authorizedExtensions.Contains(System.IO.Path.GetExtension(resource.GetInformation().filePath))))
                    {
                        values.Add(resource.GetInformation());
                        labels.Add(resource.AssetName);
                    }
                }
            }
        }

        public class ProcessOperationDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private IEventController eventController;

            public ProcessOperationDropdownUpdater(IEventController eventController)
            {
                this.eventController = eventController;
            }

            public override void Register() => this.eventController.OnCollectionChanged += NotifyChoicesChanged;

            public override void Unregister() => this.eventController.OnCollectionChanged -= NotifyChoicesChanged;

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add("---");
                values.Add(null);
                foreach (ProcessOperationEvent ev in this.eventController.GetEventsOfType<ProcessOperationEvent>().OrderBy(ev => ev.Name))
                {
                    values.Add(ev);
                    labels.Add(ev.Name);
                }
            }
        }

        public class ComponentDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            private string filter;

            public ComponentDropdownUpdater(string filter) => this.filter = filter;

            public override void Register()
            {
                SketchAPI.OnAssetComponentAdded += NotifyChoicesChanged;
                SketchAPI.OnAssetComponentRemoved += NotifyChoicesChanged;
                SketchAPI.OnAssetLabelModified += NotifyChoicesChanged;
            }

            public override void Unregister()
            {
                SketchAPI.OnAssetComponentAdded -= NotifyChoicesChanged;
                SketchAPI.OnAssetComponentRemoved -= NotifyChoicesChanged;
                SketchAPI.OnAssetLabelModified -= NotifyChoicesChanged;
            }

            private void NotifyChoicesChanged(int assetId, AbstractComponent component) => NotifyChoicesChanged();

            private void NotifyChoicesChanged(int assetId, string label) => NotifyChoicesChanged();

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add("---");
                values.Add(null);

                List<Type> authorizedComponentTypes = new();
                bool useFilter = false;

                if (!string.IsNullOrEmpty(this.filter))
                {
                    if (this.filter.StartsWith(InputFieldFactory.TYPE_FILTER))
                    {
                        useFilter = true;

                        foreach (string typeStr in this.filter[InputFieldFactory.TYPE_FILTER.Length..].Split(";"))
                        {
                            var t = Type.GetType(typeStr);

                            if (t is not null)
                                authorizedComponentTypes.Add(t);
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogWarning("Filter not supported " + this.filter);
                    }
                }

                foreach ((AbstractComponent component, string componentName, Type type, string assetName) in SketchAPI.GetComponentInstances())
                {

                    if (!useFilter || (useFilter && authorizedComponentTypes.Find(t => t.IsAssignableFrom(type)) is not null))
                    {
                        values.Add(component);
                        labels.Add(componentName + " (" + assetName + ")");
                    }
                }
            }
        }

        public class PoseDropdownUpdater : AbstractDropDownUpdaterStrategy
        {
            public override void Register()
            {
                SketchAPI.OnResourceAdded += NotifyChoicesChanged;
                SketchAPI.OnResourceDeleted += NotifyChoicesChanged;
            }

            public override void Unregister()
            {
                SketchAPI.OnResourceAdded -= NotifyChoicesChanged;
                SketchAPI.OnResourceDeleted -= NotifyChoicesChanged;
            }

            private void NotifyChoicesChanged(ResourceInformation info) => NotifyChoicesChanged();

            public override void UpdateChoices(List<object> values, List<string> labels)
            {
                labels.Add("---");
                values.Add(null);

                List<PoseAnimation> poses = new(IntraversePoseRegister.Instance.PoseAnimationByAssetName.Values);

                foreach (PoseAnimation pose in poses.OrderBy(p => p.Name))
                {
                    values.Add(pose);
                    labels.Add(pose.Name);
                }
            }
        }

        #endregion
    }
}
#endif