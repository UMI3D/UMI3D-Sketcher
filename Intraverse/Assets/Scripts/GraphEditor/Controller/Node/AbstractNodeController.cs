using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node
{
    public abstract class AbstractNodeController : INodeController
    {
        #region Fields

        /// <inheritdoc/>
        public IReadOnlyList<GraphAnchor> Inputs => this.InternalInputs;

        private List<GraphAnchor> internalInputs = new();

        /// <summary>
        /// List of all inputs, when set, they're are automatically set to <see cref="Node.Inputs"/>.
        /// </summary>
        protected List<GraphAnchor> InternalInputs
        {
            get => this.internalInputs;
            set
            {
                this.internalInputs = value;

                if (this.Node is not null)
                    this.Node.Inputs = value;
            }
        }

        public IReadOnlyList<GraphAnchor> Outputs => this.InternalOutputs;

        private List<GraphAnchor> internalOutputs = new();

        /// <summary>
        /// List of all outputs, when set, they're are automatically set to <see cref="Node.Outputs"/>.
        /// </summary>
        protected List<GraphAnchor> InternalOutputs
        {
            get => this.internalOutputs;
            set
            {
                this.internalOutputs = value;

                if (this.Node is not null)
                    this.Node.Outputs = value;
            }
        }

        /// <inheritdoc/>
        public GraphNode Node { get; private set; }

        /// <inheritdoc/>
        public IGraphController GraphController { get; } = null;

        #endregion

        #region Methods

        public AbstractNodeController(IGraphController controller)
        {
            this.GraphController = controller;

            this.Node = new GraphNode(GetType())
            {
                GraphId = controller.Graph.Id
            };

            DefineNode();

            DefineInputsAndOutputs();
        }

        /// <summary>
        /// Call this method to set a specific color, data, type for <see cref="Node"/>.
        /// </summary>
        /// <returns></returns>
        protected virtual void DefineNode()
        {

        }

        /// <summary>
        /// Defines <see cref="InternalInputs"/> and <see cref="InternalOutputs"/>.
        /// </summary>
        protected abstract void DefineInputsAndOutputs();

        /// <inheritdoc/>
        public virtual void OnDelete()
        {
        }

        /// <inheritdoc/>
        public virtual void SetData(string data)
        {
        }

        #region Load

        /// <inheritdoc/>
        public void RegisterAchors(GraphController graphController)
        {
            foreach (GraphAnchor input in this.Inputs)
            {
                input.Id = graphController.RegisterEntity(input);
                input.NodeId = this.Node.Id;
            }

            foreach (GraphAnchor output in this.Outputs)
            {
                output.Id = graphController.RegisterEntity(output);
                output.NodeId = this.Node.Id;
            }
        }

        /// <inheritdoc/>
        public void SetAnchorFromSave(GraphController controller, GraphNode node)
        {
            int nbOfOriginalInputs = this.Inputs.Count;

            // 1. Set available input ids.
            for (int i = 0; i < node.Inputs.Count; i++)
            {
                if (i < this.Inputs.Count)
                {
                    this.Inputs[i].Id = node.Inputs[i].Id;
                    this.Inputs[i].NodeId = node.Id;

                    controller.RegisterEntity(this.Inputs[i].Id, this.Inputs[i]);
                }
            }

            // 2. Set inputs data
            for (int i = 0; i < node.Inputs.Count; i++)
            {
                if (i > nbOfOriginalInputs - 1)
                {
                    if (this.Inputs[i].Id != 0)
                        controller.Unregister(this.Inputs[i].Id);

                    this.Inputs[i].Id = node.Inputs[i].Id;
                    controller.RegisterEntity(this.Inputs[i].Id, this.Inputs[i]);
                }

                if (i < this.Inputs.Count && !string.IsNullOrEmpty(node.Inputs[i].Data))
                {
                    this.Inputs[i].Data = string.Empty;
                    controller.SetNodeInputValue(node.Id, this.Inputs[i].Id, node.Inputs[i].Data);
                }
            }

            // 3. Set outputs ids their ids.
            for (int i = 0; i < node.Outputs.Count; i++)
            {
                if (i < this.Outputs.Count)
                {
                    if (this.Outputs[i].Id != 0)
                        controller.Unregister(this.Outputs[i].Id);

                    this.Outputs[i].Id = node.Outputs[i].Id;
                    this.Outputs[i].NodeId = node.Id;
                    controller.RegisterEntity(this.Outputs[i].Id, this.Outputs[i]);

                    if (!string.IsNullOrEmpty(node.Outputs[i].Data))
                    {
                        this.Outputs[i].Data = string.Empty;
                        //controller.SetNodeInputValue(node.Id, this.Outputs[i].Id, node.Outputs[i].Data);
                    }
                }
                else
                {
                    break;
                }
            }
        }

        #endregion

        #region Helper

        protected GraphAnchorBuilder CreateValueInAnchor(string name, Type type) => new(name, type, this.Node, AnchorType.ValueIn);

        protected GraphAnchorBuilder CreateValueOutAnchor(string name, Type type) => new(name, type, this.Node, AnchorType.ValueOut);

        protected GraphAnchorBuilder CreateTriggerInAnchor(string name) => new(name, typeof(TriggerType), this.Node, AnchorType.TriggerIn);

        protected GraphAnchorBuilder CreateTriggerOutAnchor(string name) => new(name, typeof(TriggerType), this.Node, AnchorType.TriggerOut);

        #endregion

        #region Utils
        protected string GetOtherType(GraphAnchor anchor, object value)
        {
            bool isInput = anchor.AnchorType is AnchorType.ValueIn or AnchorType.TriggerIn;

            if (value is not null)
                return value.GetType().AssemblyQualifiedName;

            foreach (GraphLink link in anchor.Links)
            {
                GraphAnchor from = this.GraphController.Entities.GetEntity<GraphAnchor>(isInput ? link.From : link.To);
                if (from != null)
                    return from.Type;
            }

            return typeof(object).AssemblyQualifiedName;
        }
        #endregion

        #endregion
    }
}

