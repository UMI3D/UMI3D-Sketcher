using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for a <see cref="GraphNode"/> anchor.
    /// </summary>
    public class GraphAnchor : GraphNamedEntity
    {
        [JsonIgnore]
        public const int MAX_ITERATION_BY_FRAME = 400;

        /// <summary>
        /// Associated <see cref="GraphNode"/>.
        /// </summary>
        public ulong NodeId { get; set; } = 0;

        /// <summary>
        /// Associated <see cref="Graph"/>.
        /// </summary>
        public ulong GraphId { get; set; } = 0;

        /// <summary>
        /// Does this anchor supports multiple <see cref="GraphLink"/> from it.
        /// </summary>
        public bool MultipleLink { get; set; }

        /// <summary>
        /// Displays the value or not for the user
        /// </summary>
        public bool ValueDisplayed { get; set; }

        /// <summary>
        /// Can user set a value not coming from a node. Only works with <see cref="AnchorType.ValueIn"/>.
        /// </summary>
        public bool ValueInteractable { get; set; }

        /// <summary>
        /// Define the anchor is an input or an output;
        /// </summary>
        public AnchorType AnchorType { get; set; }

        /// <summary>
        /// List of tag use for visual feedback.
        /// </summary>
        public List<string> Tags { get; set; }

        #region Control Data (not serialized)

        [JsonIgnore]
        /// <summary>
        /// List of all <see cref="GraphLink"/> from this anchor
        /// </summary>
        public List<GraphLink> Links { get; set; } = new();

        /// <summary>
        /// Raised when a new <see cref="GraphLink"/> is created from or to this anchor.
        /// </summary>
        public event Action<GraphAnchor, GraphLink> OnLinkCreated;

        public void NotifyLinkCreated(GraphLink link) => this.OnLinkCreated?.Invoke(this, link);

        /// <summary>
        /// Raised when a <see cref="GraphLink"/> from or to this anchor is deleted.
        /// </summary>
        public event Action<GraphAnchor> OnLinkDeleted;

        public void NotifyLinkDeleted() => this.OnLinkDeleted?.Invoke(this);

        [JsonIgnore]
        private object val = null;

        [JsonIgnore]
        public object Value
        {
            get => this.val;
            set
            {
                if (this.val is null && value is null)
                    return;

                if (!this.val?.Equals(value) ?? true)
                {
                    this.val = value;
                    TriggerObservers();

                    this.editorController?.NotifyViewSetEntity(this.GraphId, this);
                }
            }
        }

        [JsonIgnore]
        /// <summary>
        /// Serialized (if possible) version of <see cref="Value"/>.
        /// </summary>
        public string SerializedValue => ObjectSerializer.Serialize(this.Value);

        /// <summary>
        /// Notify this anchor was triggered with a new value to set.
        /// </summary>

        [JsonIgnore]
        public Action<GraphAnchor, object> OnTrigger { get; set; }

        [JsonIgnore]
        public Func<GraphAnchor, GraphAnchor, bool?> CanLink { get; set; }

        /// <summary>
        /// List of all anchors which listen to <see cref="Value"/> modification.
        /// </summary>
        [JsonIgnore]
        public HashSet<GraphAnchor> Observers { get; set; } = new();

        [JsonIgnore]
        private int iterationCount, currentFrame;

        private IGraphEditorController editorController;

        #endregion

        public GraphAnchor() : base()
        {
        }

        public void SetEditorController(IGraphEditorController controller)
        {
            this.editorController = controller;
        }

        /// <inheritdoc/>
        public override bool ContentEquals(GraphEntity other)
        {
            if (other is not GraphAnchor otherAnchor)
                return false;

            if (base.ContentEquals(other))
            {
                if (this.NodeId != otherAnchor.NodeId) return false;
                else if (this.ValueDisplayed != otherAnchor.ValueDisplayed) return false;
                else if (this.MultipleLink != otherAnchor.MultipleLink) return false;
                else if (this.ValueInteractable != otherAnchor.ValueInteractable) return false;
                else if (this.AnchorType != otherAnchor.AnchorType) return false;
                else if (!ListContentEquals(this.Links, otherAnchor.Links)) return false;

                if (this.Value == null || otherAnchor.Value == null) return true;
                bool valueEquals = this.Value?.Equals(otherAnchor.Value) ?? false;

                return valueEquals;
            }
            else
            {
                return false;
            }
        }

        /// <inheritdoc/>
        public override void SetFrom(GraphNamedEntity other)
        {
            base.SetFrom(other);

            if (other is GraphAnchor otherAnchor)
            {
                this.NodeId = otherAnchor.NodeId;
                this.MultipleLink = otherAnchor.MultipleLink;
                this.ValueDisplayed = otherAnchor.ValueDisplayed;
                this.ValueInteractable = otherAnchor.ValueInteractable;
                this.AnchorType = otherAnchor.AnchorType;
                this.Value = otherAnchor.Value;
                this.Links = new List<GraphLink>();
            }
        }

        /// <summary>
        /// Triggers all <see cref="Observers"/>.
        /// </summary>
        public void TriggerObservers()
        {
            if (this.Observers.Count == 0) return;

            try
            {
                CheckInfiniteLoop();
            }
            catch (StackOverflowException)
            {
                string message = $"Potential infinite loop detected via anchor {this.Name}.";

                if (this.editorController.GetGraph(this.GraphId) is Graph graph)
                {
                    GraphNode node = graph.Nodes.Find(n => n.Id == this.NodeId);

                    if (node is not null)
                        message = $"Potential infinite loop detected via {graph.Name}, node {node.Name}, anchor {this.Name}.";
                }

                message += $"\nAnchor triggered more than {MAX_ITERATION_BY_FRAME} times during a single frame.";

                this.editorController.NotifyError(message);
            }

            foreach (GraphAnchor anchor in this.Observers)
            {
                try
                {
                    anchor.OnTrigger?.Invoke(anchor, this.Value);
                }
                catch (Exception ex)
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogException(ex);
#endif
                }
            }

            if (this.AnchorType is AnchorType.TriggerOut or AnchorType.ValueOut)
                this.editorController.NotifyViewGraphFlow(this.GraphId, this.Id);
        }

        /// <summary>
        /// Checks infinite loop.
        /// </summary>
        private void CheckInfiniteLoop()
        {
#if UNITY_REFERENCES
            if (this.currentFrame != UnityEngine.Time.frameCount)
            {
                this.currentFrame = UnityEngine.Time.frameCount;
                this.iterationCount = 1;
            }
            else
            {
                this.iterationCount++;
            }
#else
            // tickcount is in milliseconds, so we define a window of 16ms (typical frame time for 60fps)
            const int tickWindowSize = 16;
            int positiveCurrentTickCount = Environment.TickCount & Int32.MaxValue; // tick not always positive, see https://learn.microsoft.com/fr-fr/dotnet/api/system.environment.tickcount?view=net-9.0
            float timeIncrement = positiveCurrentTickCount  - this.currentFrame;

            if (this.iterationCount == 0 && timeIncrement > tickWindowSize)
            {
                this.currentFrame = positiveCurrentTickCount; // use currentFrame to store last tickcount
                this.iterationCount = 1;
            }
            else
            {
                this.iterationCount++;
            }
#endif

            if (this.iterationCount > MAX_ITERATION_BY_FRAME)
                throw new StackOverflowException();
        }

        /// <summary>
        /// Try to convert this Value to T using <see cref="GraphObjectConverter.TryConvert">GraphObjectConverter.TryConvert</see>
        /// </summary>
        /// <seealso cref="GraphObjectConverter.TryConvert"/>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T TryConvertValue<T>()
        {
            return GraphObjectConverter.TryConvert<T>(this.Value);
        }

        /// <summary>
        /// Set a new value to the anchor, triggers <see cref="OnTrigger"/>.
        /// </summary>
        /// <param name="value"></param>
        public void Trigger(object value)
        {
            this.OnTrigger?.Invoke(this, value);
        }

        public override string ToString()
        {
            return $"[Anchor {this.Id} | Name : {this.Name}, Type : {System.Type.GetType(this.Type)?.Name}, AnchorType : {this.AnchorType}, Links : {this.Links.Count}, NodeId : {this.NodeId}, Data : {this.Data}, Value : {this.Value}]";
        }
    }

    public enum AnchorType
    {
        ValueIn, ValueOut, TriggerIn, TriggerOut
    }
}