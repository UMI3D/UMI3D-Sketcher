using DigitalTwinMaker.Connector;
using dtm.graph;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process.nodes
{
    /// <summary>
    /// Node which stores a 360 video.
    /// </summary>
    [NodeLabel("Video node")]
    public class VideoNode : AbstractXRStoriesNode
    {
        #region Fields

        /// <summary>
        /// Reference to the video resoure if set.
        /// </summary>
        private ResourceInformation video;

        /// <summary>
        /// Rotation offset of <see cref="video"/> in viewer.
        /// </summary>
        private float videoOffset = 0;

        /// <summary>
        /// Format of <see cref="video"/>.
        /// </summary>
        private VideoLayoutType videoLayout = VideoLayoutType.TopDown;

        /// <summary>
        /// Wait for video ending before displayed next quizz or menu ?
        /// </summary>
        private bool waitForVideoEnding = true;

        #endregion

        #region Methods


        /// <summary>
        /// Create a new VideoNode.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        public VideoNode(GraphModel graph, Vector2 position, bool sendNodeCreatedEvent) : base(graph, position, sendNodeCreatedEvent)
        {
            PlayAPI.onResourceDeleted.AddListener(OnResourceDeleted);
        }

        /// <summary>
        /// Create a new VideoNode from a save.
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        public VideoNode(GraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
            PlayAPI.onResourceDeleted.AddListener(OnResourceDeleted);
        }

        private void OnResourceDeleted(ResourceInformation info)
        {
            if (video == info)
            {
                video = null;
                PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNode Clone()
        {
            var clone = new VideoNode(this.graph as GoalGraphModel, this.position, false);

            clone.title.Clear();
            clone.SetParametersFromInformation(GetInformation());
            clone.title = this.title.Clone("VideoNode_" + clone.Id + "_title");

            return clone;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformation()
        {
            var information = new VideoNodeInformation
            {
                videoResourceId = video != null ? video.id : string.Empty,
                videoUrl = video != null ? video.filePath : string.Empty,
                videoOffset = videoOffset,
                videoLayout = videoLayout,
                waitForVideoEnding = waitForVideoEnding
            };

            SetNodeInformation(information, false);

            return information;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <returns></returns>
        public override AbstractGraphNodeInformation GetInformationForUI()
        {
            AbstractGraphNodeInformation info = GetInformation();
            SetNodeInformation(info, true);

            return info;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void InitPorts(AbstractGraphNodeInformation information)
        {
            inputPorts = new List<NodePort> { new NodePort(this, NodePortType.Input, true) };

            outputPorts = new List<NodePort> { new NodePort(this, NodePortType.Output, false) };
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            base.ReceiveMessage(message);

            switch (message)
            {
                case SetVideoNodeVideoMessage setVideoMessage:
                    SetVideoResource(setVideoMessage.videoId);
                    break;
                case SetVideoNodeOffsetMessage setOffsetMessage:
                    this.videoOffset = setOffsetMessage.videoOffset;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetVideoNodeLayoutMessage setLayoutMessage:
                    videoLayout = setLayoutMessage.videoLayout;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                case SetVideoNodeWaitForEndingMessage setWaitForEndingMessage:
                    this.waitForVideoEnding = setWaitForEndingMessage.waitForVideoEnding;
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            base.SetParametersFromInformation(information);

            if (information is VideoNodeInformation videoNodeInformation)
            {
                this.videoOffset = videoNodeInformation.videoOffset;
                this.videoLayout = videoNodeInformation.videoLayout;
                this.waitForVideoEnding = videoNodeInformation.waitForVideoEnding;
                SetVideoResource(videoNodeInformation.videoResourceId);
            }
            else
            {
                throw new WrongInformationReceivedToCreateNodeException(typeof(VideoNodeInformation), information.GetType());
            }
        }

        /// <summary>
        /// Setter for <see cref="video"/>.
        /// </summary>
        /// <param name="videoId"></param>
        public void SetVideoResource(string videoId)
        {
            if (string.IsNullOrEmpty(videoId))
            {
                video = null;
            }
            else
            {
                DigitalTwinMaker.TwinPlayer.StartCoroutine(SetVideoResourceCoroutine(videoId));
            }
        }

        /// <summary>
        /// Coroutine for <see cref="SetVideoResource(string)"/>.
        /// </summary>
        /// <param name="videoId"></param>
        /// <returns></returns>
        private IEnumerator SetVideoResourceCoroutine(string videoId)
        {
            bool hadToWait = false;

            while (DigitalTwinMaker.TwinPlayer.Instance.IsSceneLoading() || DigitalTwinMaker.TwinPlayer.Instance.IsSceneDiffLoading())
            {
                hadToWait = true;
                yield return null;
            }


            if (LocalLibrary.Instance.resources.TryGetValue(videoId, out ResourceInformation info))
            {
                video = info;
                title.Name = "Title-" + video.name;

                if (hadToWait)
                    PlayAPI.onProcessNodeModified.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
            }
            else
            {
                DigitalTwinMaker.Console.LogError("Impossible to set video for video node : no video found with id " + videoId, DigitalTwinMaker.LOG_SEVERITY.High);
                video = null;
                title.Name = "Title-video";
            }
        }

        protected override void Clear()
        {
            base.Clear();

            PlayAPI.onResourceDeleted.RemoveListener(OnResourceDeleted);
        }

        #endregion
    }

    #region Messages

    /// <summary>
    /// Class to save <see cref="VideoNode"/> data.
    /// </summary>
    public class VideoNodeInformation : XRStoriesNodeInformation
    {
        public string videoResourceId = string.Empty;

        public string videoUrl = string.Empty;

        public float videoOffset = 0;

        public VideoLayoutType videoLayout = VideoLayoutType.TopDown;

        public bool waitForVideoEnding = true;
    }

    public class SetVideoNodeVideoMessage : ProcessNodeMessage
    {
        public string videoId = string.Empty;
    }

    public class SetVideoNodeOffsetMessage : ProcessNodeMessage
    {
        public float videoOffset = 0;
    }

    public class SetVideoNodeLayoutMessage : ProcessNodeMessage
    {
        public VideoLayoutType videoLayout = VideoLayoutType.TopDown;
    }

    public class SetVideoNodeWaitForEndingMessage : ProcessNodeMessage
    {
        public bool waitForVideoEnding = true;
    }

    #endregion

    public enum VideoLayoutType { Mono, TopDown, LeftRight }
}
