using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Dreamtime.Pose;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Implementation.Controller;
using Intraverse.GraphEditor.View.CustomElement;
using Intraverse.GraphEditor.View.CustomElement.GenericInput;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.Implementation
{
    public class IntraverseEntityInputFactory : GenericInputModuleFactory
    {
        public IntraverseEntityInputFactory()
        {
            DragAndDropRuntime.OnDragSuccessEvent += (VisualElement dropZone, object droppedObject, DragType type) =>
            {
                if (type != DragType.DragAssetInput)
                    return;

                if (dropZone is not ObjectDropdownField dropdown || droppedObject is null)
                    return;

                switch (droppedObject)
                {
                    case AssetGraphPanel panel:

                        Type t = dropdown.userData as Type;

                        if (t == typeof(AbstractAsset))
                        {
                            dropdown.SetValueFromObject(panel.GetData(), false);
                        }
                        else if (t == typeof(AbstractComponent))
                        {
                            dropdown.SetValueFromObject(panel.Components.Keys.FirstOrDefault(), false);
                        }

                        break;
                    case ResourceItem item:
                        if ((dropdown.userData as Type) != typeof(ResourceItem))
                            return;

                        dropdown.SetValueFromObject(item.GetInformation(), false);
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

        public override VisualElement GenerateInputElement(Type type, Action<object> onValueChanged, ulong graphId, string filter)
        {
            VisualElement input = null;

            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):

                    input = new ObjectDropdownField(UpdateAbstractAssetChoices,
                        new() { 
                            (callBack) => SketchAPI.OnAssetAdded += (a) => callBack(),
                            (callBack) => SketchAPI.OnAssetRemoved += (a) => callBack(),
                            (callBack) => SketchAPI.OnAssetLabelModified += (a, l) => callBack(),
                        },
                        null
                    );

                    (input as ObjectDropdownField).SetValueWithoutNotifyFromObject(null);

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e => DropDownValueChanged(e, onValueChanged));

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(AbstractAsset);

                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):

                    input = new ObjectDropdownField(UpdateResourceInformationChoices,
                        new() {
                            (callBack) => SketchAPI.OnResourceAdded += (r) => callBack(),
                            (callBack) => SketchAPI.OnResourceModified += (r) => callBack(),
                            (callBack) => SketchAPI.OnResourceDeleted += (r) => callBack(),
                        },
                        null,
                        filter
                    );

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(ResourceItem);

                    (input as ObjectDropdownField).SetValueWithoutNotifyFromObject(null);

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e => DropDownValueChanged(e, onValueChanged));

                    break;
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):

                    input = new ObjectDropdownField((values, labels, _) =>
                    {
                        labels.Add("---");
                        values.Add(null);
                        foreach (ProcessOperationEvent ev in EventModuleController.GetEventsOfType<ProcessOperationEvent>())
                        {
                            values.Add(ev);
                            labels.Add(ev.Name);
                        }
                    }, new() { c => EventModuleController.OnCollectionChanged += c },
                       new() { c => EventModuleController.OnCollectionChanged -= c });

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e =>
                    {
                        int index = (input as ObjectDropdownField).index;
                        onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((input as ObjectDropdownField).GetValue(index)));
                    });

                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):

                    input = new ObjectDropdownField(UpdateComponentInstanceChoices,
                        new() {
                            c => SketchAPI.OnAssetComponentAdded += (_, _) => c(),
                            c => SketchAPI.OnAssetComponentRemoved += (_, _) => c(),
                            c => SketchAPI.OnAssetLabelModified += (_,_) => c()},
                       new(), filter);

                    input.AddManipulator(new DropManipulator(DragType.DragAssetInput));
                    input.userData = typeof(AbstractComponent);

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e => DropDownValueChanged(e, onValueChanged));

                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):

                    input = new ObjectDropdownField((List<object> values, List<string> labels, string filter) =>
                        {
                            labels.Add("---");
                            values.Add(null);

                            List<PoseAnimation> poses = new(IntraversePoseRegister.Instance.PoseAnimationByAssetName.Values);

                            foreach (PoseAnimation pose in poses.OrderBy(p => p.Name))
                            {
                                values.Add(pose);
                                labels.Add(pose.Name);
                            }
                        },
                        new() {
                            c => SketchAPI.OnResourceAdded += (_) => c(),
                            c => SketchAPI.OnResourceDeleted += (_) => c()
                        },
                        new(), filter);

                    (input as ObjectDropdownField).RegisterValueChangedCallback(e => DropDownValueChanged(e, onValueChanged));

                    break;
                default:
                    break;
            }

            return input;
        }

        private static void DropDownValueChanged(ChangeEvent<string> e, Action<object> onValueChanged)
        {
            int index = (e.target as ObjectDropdownField).index;
            onValueChanged?.Invoke(GraphObjectSerializer.TrySerialize((e.target as ObjectDropdownField).GetValue(index)));
        }

        public override void SetValueForInputElement(Type type, VisualElement input, string serializedValue)
        {
            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<AbstractAsset>(type, serializedValue));
                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<ResourceInformation>(type, serializedValue));
                    break;
                case Type when typeof(ProcessOperationEvent).IsAssignableFrom(type):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<ProcessOperationEvent>(type, serializedValue));
                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<int>(serializedValue));
                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):
                    (input as ObjectDropdownField)?.SetValueWithoutNotifyFromObject(GraphObjectSerializer.TryDeserialize<PoseAnimation>(serializedValue));
                    break;
                default:
                    break;
            }
        }

        private static void UpdateAbstractAssetChoices(List<object> values, List<string> labels, string _)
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

        private static void UpdateResourceInformationChoices(List<object> values, List<string> labels, string filter)
        {
            values.Add(null);
            labels.Add("---");

            HashSet<string> authorizedExtensions = new();
            bool useFilter = false;

            if (!string.IsNullOrEmpty(filter))
            {
                if (filter.StartsWith(GraphEditorFilter.extensionFilter))
                {
                    useFilter = true;
                    authorizedExtensions = new(filter[GraphEditorFilter.extensionFilter.Length..].Split(";"));
                }
                else
                {
                    UnityEngine.Debug.LogWarning("Filter not supported " + filter);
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

        private static void UpdateComponentInstanceChoices(List<object> values, List<string> labels, string filter)
        {
            labels.Add("---");
            values.Add(0);

            List<Type> authorizedComponentTypes = new();
            bool useFilter = false;

            if (!string.IsNullOrEmpty(filter))
            {
                if (filter.StartsWith(GraphEditorFilter.typeFilter))
                {
                    useFilter = true;

                    foreach (string typeStr in filter[GraphEditorFilter.typeFilter.Length..].Split(";"))
                    {
                        var t = Type.GetType(typeStr);

                        if (t is not null)
                            authorizedComponentTypes.Add(t);
                    }
                }
                else
                {
                    UnityEngine.Debug.LogWarning("Filter not supported " + filter);
                }
            }

            foreach ((int componentId, string componentName, Type type, string assetName) in SketchAPI.GetComponentInstances())
            {

                if (!useFilter || (useFilter && authorizedComponentTypes.Find(t => t.IsAssignableFrom(type)) is not null))
                {
                    values.Add(componentId);
                    labels.Add(componentName + " (" + assetName + ")");
                }
            }
        }
    }
}
