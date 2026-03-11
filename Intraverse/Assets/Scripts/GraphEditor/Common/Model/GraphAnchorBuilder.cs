using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Builder to create <see cref="GraphAnchor"/>.
    /// </summary>
    public class GraphAnchorBuilder
    {
        private string name = string.Empty;

        private Type type;

        private GraphNode node;

        private AnchorType anchorType;

        private bool valueDisplayed = false;

        private bool valueInteractable = false;

        private object value = null;

        private string tooltip = string.Empty;

        private string filter = string.Empty;

        private Action<GraphAnchor, object> callback = null;

        private Func<GraphAnchor, GraphAnchor, bool?> canLink = null;

        private Action<GraphAnchor, GraphLink> onLinkCreated;
        private Action<GraphAnchor> onLinkDeleted;

        private HashSet<string> tags = new();
        private static void DefaultTrigger(GraphAnchor anchor, object value) => anchor.Value = value;

        private IGraphEditorController editorController;

        public GraphAnchorBuilder(string name, Type type, GraphNode node, AnchorType anchorType, IGraphEditorController editorController)
        {
            if (anchorType is AnchorType.TriggerIn or AnchorType.TriggerOut)
                type = typeof(TriggerType);

            if (type is null)
            {
#if UNITY_REFERENCES
                Debug.LogError($"Error while creating anchor {name} for node {node.Name}, type is null. Switch to object type.");
#endif
                type = typeof(object);
            }

            this.name = name;
            this.type = type;
            this.node = node;
            this.anchorType = anchorType;
            this.editorController = editorController;
        }

        /// <summary>
        /// Creates an anchor based on build settings.
        /// </summary>
        /// <returns></returns>
        public GraphAnchor Build()
        {
            if (this.type.IsEnum && this.value is null)
            {
                Array values = Enum.GetValues(this.type);

                if (values.Length > 0)
                    this.value = values.GetValue(0);
            }

            var anchor = new GraphAnchor
            {
                Name = this.name,
                Position = Vector2.zero,
                NodeId = this.node.Id,
                GraphId = this.node.GraphId,
                Type = this.type?.AssemblyQualifiedName ?? string.Empty,
                ValueDisplayed = this.valueDisplayed,
                ValueInteractable = this.valueInteractable,
                Data = ObjectSerializer.Serialize(this.value),
                Value = this.value,
                AnchorType = this.anchorType,
                Tooltip = this.tooltip,
                Filter = this.filter,
                OnTrigger = this.callback ?? DefaultTrigger,
                CanLink = this.canLink,
                Tags = this.tags.ToList(),
            };

            anchor.SetEditorController(this.editorController);

            if (this.onLinkCreated is not null)
                anchor.OnLinkCreated += this.onLinkCreated;

            if (this.onLinkDeleted is not null)
                anchor.OnLinkDeleted += this.onLinkDeleted;

            switch (this.anchorType)
            {
                case AnchorType.ValueIn:
                    anchor.MultipleLink = false;
                    break;
                case AnchorType.ValueOut:
                    anchor.MultipleLink = true;
                    break;
                case AnchorType.TriggerIn:
                    anchor.MultipleLink = true;
                    break;
                case AnchorType.TriggerOut:
                    anchor.MultipleLink = false;
                    break;
            }

            return anchor;
        }

        /// <summary>
        /// Creates an anchor based on build settings.
        /// </summary>
        /// <param name="builtAnchor">Built anchor</param>
        /// <returns></returns>
        public GraphAnchor Build(out GraphAnchor builtAnchor)
        {
            builtAnchor = Build();
            return builtAnchor;
        }

        /// <summary>
        /// Anchor value will be displayed.
        /// </summary>
        /// <returns></returns>
        public GraphAnchorBuilder ValueDisplayed()
        {
            this.valueDisplayed = true;

            return this;
        }

        /// <summary>
        /// Anchor value will be interactable (only for anchor of type <see cref="AnchorType.ValueIn"/>.
        /// </summary>
        /// <returns></returns>
        public GraphAnchorBuilder ValueInteractable()
        {
            this.valueInteractable = true;

            return this;
        }

        /// <summary>
        /// Sets anchor default value.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public GraphAnchorBuilder DefaultValue(object value)
        {
            this.value = value;

            return this;
        }

        /// <summary>
        /// Sets anchor tooltip.
        /// </summary>
        /// <param name="tooltip"></param>
        /// <returns></returns>
        public GraphAnchorBuilder Tooltip(string tooltip)
        {
            this.tooltip = tooltip;

            return this;
        }

        /// <summary>
        /// Sets a filter to indicate view value choices should restricted.
        /// </summary>
        /// <param name="tooltip"></param>
        /// <returns></returns>
        public GraphAnchorBuilder Filter(string filter)
        {
            this.filter = filter;

            return this;
        }

        /// <summary>
        /// <para>The given <paramref name="callback"/> action will be called when the value of this anchor is updated.</para>
        /// <para>If this method is not called or the given <paramref name="callback"/> is null, the default behaviour is set to <code>anchor.Value = value;</code> which stores the value in the anchor.</para>
        /// <para>You might want to reimplement this behaviour.</para>
        /// </summary>
        /// <param name="callback">The callback method to be called when the value of this <see cref="GraphAnchor"/> is updated.</param>
        /// <returns></returns>
        public GraphAnchorBuilder OnTrigger(Action<GraphAnchor, object> callback)
        {
            this.callback = callback;

            return this;
        }

        /// <summary>
        /// <para>The given <paramref name="canLink"/> method will be called to state if a link can be created between this anchor and an other.</para>
        /// <para>The link will be created according to both anchor <paramref name="canLink"/> result and the default behaviour.</para>
        /// <para>The behavior of the check can be summarized as follows:</para>
        /// <para>- When any or both result is False, the result is False.</para>
        /// <para>- When any result is True, the result is True.</para>
        /// <para>- When both results are Null or neither called this method, the result is the Default case.</para>
        /// </summary>
        /// <param name="canLink">the given <see cref="GraphAnchor"/> parameters are ( fromAnchor, toAnchor )</param>
        /// <returns></returns>
        public GraphAnchorBuilder CanLink(Func<GraphAnchor, GraphAnchor, bool?> canLink)
        {
            this.canLink = canLink;

            return this;
        }

        /// <summary>
        /// The given <paramref name="onLinkCreated"/> action will be called when a link is added to this anchor 
        /// </summary>
        /// <param name="onLinkCreated">The <see cref="GraphAnchor"/> given is this anchor.</param>
        /// <returns></returns>
        public GraphAnchorBuilder OnLinkCreate(Action<GraphAnchor, GraphLink> onLinkCreated)
        {
            this.onLinkCreated = onLinkCreated;

            return this;
        }

        /// <summary>
        /// The given <paramref name="onLinkDeleted"/> action will be called when a link is removed from this anchor.
        /// </summary>
        /// <param name="onLinkDeleted">The <see cref="GraphAnchor"/> given is this anchor</param>
        /// <returns></returns>
        public GraphAnchorBuilder OnLinkDeleted(Action<GraphAnchor> onLinkDeleted)
        {
            this.onLinkDeleted = onLinkDeleted;

            return this;
        }

        /// <summary>
        /// Add visual tag to this anchor.
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        public GraphAnchorBuilder AddTag(string tag)
        {
            this.tags.Add(tag);

            return this;
        }

        /// <summary>
        /// Add visual tag Separator.
        /// </summary>
        /// <returns></returns>
        public GraphAnchorBuilder Separator()
        {
            return AddTag(Tags.SEPARATOR);
        }

        /// <summary>
        /// Add visual tag Hidden.
        /// </summary>
        /// <returns></returns>
        public GraphAnchorBuilder Hidden()
        {
            return AddTag(Tags.HIDDEN);
        }
    }
}