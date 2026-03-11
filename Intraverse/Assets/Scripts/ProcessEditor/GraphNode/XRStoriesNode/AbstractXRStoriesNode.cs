using dtm.graph;
using dtm.process.localization;
using System.Linq;
using UnityEngine;

namespace dtm.process.nodes
{
    /// <summary>
    /// Base class for a node used in <see cref="DigitalTwinMaker.ProjectType.XRStories"/> project.
    /// </summary>
    public abstract class AbstractXRStoriesNode : AbstractProcessNode
    {
        #region Fields

        /// <summary>
        /// Title of the node.
        /// </summary>
        protected LocalizedString title;

        #endregion

        #region Methods

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="position"></param>
        /// <param name="sendNodeCreatedEvent"></param>
        protected AbstractXRStoriesNode(GraphModel graph, Vector2 position, bool sendNodeCreatedEvent) : base(graph, position, sendNodeCreatedEvent)
        {
            string type = GetType().ToString().Split('.').Last();

            title = new LocalizedString(type + "_" + Id + "_title");
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="graph"></param>
        /// <param name="information"></param>
        protected AbstractXRStoriesNode(GraphModel graph, AbstractGraphNodeInformation information) : base(graph, information)
        {
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        protected override void SetNodeInformation(AbstractGraphNodeInformation information, bool isForUI)
        {
            base.SetNodeInformation(information, isForUI);

            if (information is XRStoriesNodeInformation xRStoriesNodeInformation)
            {
                xRStoriesNodeInformation.titleId = title?.Id ?? -1;

                if (isForUI)
                    xRStoriesNodeInformation.currentTitleValue = title?.GetValue(LocalizedStringManager.GetCurrentLanguage());
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="information"></param>
        public override void SetParametersFromInformation(AbstractGraphNodeInformation information)
        {
            if (information is XRStoriesNodeInformation xRStoriesNodeInformation)
            {
                if (xRStoriesNodeInformation.titleId != -1)
                {
                    title = LocalizedStringManager.GetLocalizedString(xRStoriesNodeInformation.titleId);
                    Debug.Assert(title != null);
                }
                else
                {
                    string type = GetType().ToString().Split('.').Last();
                    title = new LocalizedString(type + "_" + Id + "_title");
                }
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="message"></param>
        public override void ReceiveMessage(ProcessNodeMessage message)
        {
            switch (message)
            {
                case SetXRStoriesNodeTitleMessage setTitleMessage:
                    this.title.SetValue(LocalizedStringManager.GetCurrentLanguage(), setTitleMessage.title);
                    PlayAPI.onProcessNodeModified?.Invoke(graph.Id, GetInformationForUI() as ProcessNodeInformation);
                    break;
                default:
                    break;
            }
        }

        protected override void Clear()
        {
            title?.Clear();
        }

        #endregion
    }

    #region Messages

    public class XRStoriesNodeInformation : ProcessNodeInformation
    {
        public string currentTitleValue;

        public int titleId = -1;
    }

    public class SetXRStoriesNodeTitleMessage : ProcessNodeMessage
    {
        public string title = string.Empty;
    }

    #endregion
}
