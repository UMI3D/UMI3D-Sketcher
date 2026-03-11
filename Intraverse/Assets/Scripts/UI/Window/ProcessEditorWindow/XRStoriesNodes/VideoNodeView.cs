using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using dtm.graph;
using dtm.graphview;
using dtm.process.nodes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static dtm.graph.AbstractGraphNode;

namespace dtm.process.view.nodes
{
    public class VideoNodeView : AbstractXRStoriesNodeView
    {
        #region Fields

        public override string selectionClassName { get; } = "node-selected-purple";

        private CustomAssetInput videoResourceInput;
        private float videoOffset;
        private VideoLayoutType videoLayout;
        private bool waitForEndOfVideo;

        #endregion

        #region Methods

        public VideoNodeView(GraphView graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            SetParametersFromInformation(information);
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is VideoNodeInformation nodeInformation)
            {
                var resourceVideo = AssetsPanel.Instance.FindAssetLibraryItem((asset) =>
                {
                    if (asset is ResourceItem item)
                        if (item.Id == nodeInformation.videoResourceId)
                            return true;
                        else
                            return false;
                    else
                        return false;
                }) as ResourceItem;

                videoResourceInput.SetValueWithoutNotify(resourceVideo);
                videoOffset = nodeInformation.videoOffset;
                videoLayout = nodeInformation.videoLayout;
                waitForEndOfVideo = nodeInformation.waitForVideoEnding;
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(VideoNodeView), information.GetType());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void InitViewAndParameters(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-input"), NodePortType.Input) };

            outputPorts = new List<NodePortView> { new NodePortView(0, this, element.Q<VisualElement>("port-output"), NodePortType.Output) };

            videoResourceInput = element.Q<VisualElement>("video-resource-input").Q<CustomAssetInput>();
            videoResourceInput.SetUp("Resource", CheckIResourceAllowed, "Resource");
            videoResourceInput.OnValueChanged += (resource) =>
            {
                SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetVideoNodeVideoMessage { videoId = (resource as ResourceItem)?.Id ?? "" });
            };
        }


        private bool CheckIResourceAllowed(IDragForAssetInput item)
        {
            var resource = item as ResourceItem;
            if (resource == null)
                return false;

            string fileExtension = resource.GetPath().Split('.').Last();

            if (fileExtension.Last() == '/') fileExtension = fileExtension.Substring(0, fileExtension.Length - 1);
            string[] allowedExtensions = new string[] { "mov", "mp4" };

            if (string.IsNullOrEmpty(fileExtension))
                return false;

            return allowedExtensions.Contains(fileExtension.ToLower());
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="inspectorElement"></param>
        public override void BindInspectorElementToData(VisualElement inspectorElement)
        {
            base.BindInspectorElementToData(inspectorElement);

            var videoOffsetInput = new CustomFloatField(inspectorElement.Q<TextField>("video-offset-input"));
            videoOffsetInput.SetValue(videoOffset);
            videoOffsetInput.OnFocusOut += () => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetVideoNodeOffsetMessage { videoOffset = videoOffsetInput.GetValue() });

            var videoLayoutDropdown = new CustomDropdownMenu<VideoLayoutType>(string.Empty, inspectorElement.Q<VisualElement>("video-layout-dropdown"));
            videoLayoutDropdown.SetValue(videoLayout, false);
            videoLayoutDropdown.OnValueChanged += (layout) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetVideoNodeLayoutMessage { videoLayout = layout });

            var waitForEndOfVideoToggle = new CustomToggleField(inspectorElement.Q<Toggle>("wait-for-end-of-video-toggle"));
            waitForEndOfVideoToggle.SetValue(waitForEndOfVideo);
            waitForEndOfVideoToggle.OnValueChanged += (wait) => SketchAPI.SendMessageToProcessNode(graph.Id, this.Id, new SetVideoNodeWaitForEndingMessage { waitForVideoEnding = wait });
        }

        #endregion
    }
}
