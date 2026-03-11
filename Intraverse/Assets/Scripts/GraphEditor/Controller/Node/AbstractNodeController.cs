using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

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

        /// <inheritdoc/>
        public IServiceProvider ServiceProvider => this.GraphController.Controller.ServiceProvider;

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

            Invariant();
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
        public void RegisterAnchors(GraphController controller)
        {
            foreach (GraphAnchor input in this.Inputs)
            {
                input.Id = controller.RegisterEntity(input);
                input.NodeId = this.Node.Id;
            }

            foreach (GraphAnchor output in this.Outputs)
            {
                output.Id = controller.RegisterEntity(output);
                output.NodeId = this.Node.Id;
            }

            Invariant();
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
                    this.Inputs[i].NodeId = node.Id;

                    if (node.Inputs[i].Id != 0)
                    {
                        this.Inputs[i].Id = node.Inputs[i].Id;
                        controller.RegisterEntity(this.Inputs[i].Id, this.Inputs[i]);
                    }
                    else
                        node.Inputs[i].Id = this.Inputs[i].Id = controller.RegisterEntity(this.Inputs[i]);
                }
            }

            // 2. Set inputs data
            for (int i = 0; i < node.Inputs.Count; i++)
            {
                if (i >= this.Inputs.Count)
                {
                    this.GraphController.Logger.LogError("NodeController: Read save error. For now, it seems to occur only when importing a graph with dependencies, though it doesn't seem to cause any issues...");
                    break;
                }

                if (i > nbOfOriginalInputs - 1)
                {
                    if (this.Inputs[i].Id != 0)
                        controller.Unregister(this.Inputs[i].Id);

                    this.Inputs[i].Id = node.Inputs[i].Id;
                    controller.RegisterEntity(this.Inputs[i].Id, this.Inputs[i]);
                }

                if (i < this.Inputs.Count && !string.IsNullOrEmpty(node.Inputs[i].Data) && node.Inputs[i].Id != 0) // last condition is only for node with new inputs loaded from subgraph 
                {
                    this.Inputs[i].Data = string.Empty;
                    controller.SetNodeInputValue(node.Id, this.Inputs[i].Id, node.Inputs[i].Data);
                }
            }

            for (int i = node.Inputs.Count; i < this.Inputs.Count; i++)
            {
                this.Inputs[i].Id = controller.RegisterEntity(this.Inputs[i]);
                this.Inputs[i].NodeId = node.Id;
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
                    }
                }
                else
                {
                    break;
                }
            }

            for (int i = node.Outputs.Count; i < this.Outputs.Count; i++)
            {
                this.Outputs[i].Id = controller.RegisterEntity(this.Outputs[i]);
                this.Outputs[i].NodeId = node.Id;
            }

            Invariant();
        }

        #endregion

        #region Helper

        protected GraphAnchorBuilder CreateValueInAnchor(string name, Type type) => new(name, type, this.Node, AnchorType.ValueIn, this.GraphController.Controller);

        protected GraphAnchorBuilder CreateValueOutAnchor(string name, Type type) => new(name, type, this.Node, AnchorType.ValueOut, this.GraphController.Controller);

        protected GraphAnchorBuilder CreateTriggerInAnchor(string name) => new(name, typeof(TriggerType), this.Node, AnchorType.TriggerIn, this.GraphController.Controller);

        protected GraphAnchorBuilder CreateTriggerOutAnchor(string name) => new(name, typeof(TriggerType), this.Node, AnchorType.TriggerOut, this.GraphController.Controller);

        public void NotifyViewSetEntity(GraphEntity entity)
        {
            this.GraphController.Controller.NotifyViewSetEntity(this.GraphController.Graph.Id, entity);
        }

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

        private void Invariant()
        {
            if (this.Inputs == null || this.InternalInputs == null || this.Node.Inputs == null)
                this.GraphController.Logger.LogError($"Node error {GetType().Name}. Id {this.Node.Id}. Inputs not defined");

            if (this.Outputs == null || this.InternalOutputs == null || this.Node.Outputs == null)
                this.GraphController.Logger.LogError($"Node error {GetType().Name}. Id {this.Node.Id}. Outputs not defined");

            foreach (GraphAnchor anchor in this.Inputs)
            {
                if (anchor.AnchorType is not (AnchorType.ValueIn or AnchorType.TriggerIn))
                    this.GraphController.Logger.LogError($"Node error {GetType().Name}. Anchor {anchor.Name} should be of type ValueIn or TriggerIn, not {anchor.AnchorType}");
            }

            foreach (GraphAnchor anchor in this.Outputs)
            {
                if (anchor.AnchorType is not (AnchorType.ValueOut or AnchorType.TriggerOut))
                    this.GraphController.Logger.LogError($"Node error {GetType().Name}. Anchor {anchor.Name} should be of type ValueOut or TriggerOut, not {anchor.AnchorType}");
            }
        }

        #endregion

        #region Anchor Procedural Generation

        protected ProceduralAnchorGenerator<K> CreateInputGenerator<K>() => new(this.internalInputs.Count, this.internalInputs, this, true, this.GraphController.Controller);
        protected ProceduralAnchorGenerator<K> CreateOutputGenerator<K>() => new(this.internalOutputs.Count, this.internalOutputs, this, false, this.GraphController.Controller);

        protected struct AnchorDescription<K>
        {
            public K id;

            public Type type;

            public string name;

            public string tooltip;

            public Action<GraphAnchor, object> onTrigger;
        }

        protected class ProceduralAnchorGenerator<K>
        {
            public int delta;
            public Dictionary<K, GraphAnchor> MapsVariableId { get; private set; } = new();
            public IReadOnlyList<GraphAnchor> Variables => this.variables.Skip(this.delta).ToList();

            List<GraphAnchor> variables;
            AbstractNodeController controller;
            bool isInput;
            IGraphEditorController editorController;

            public ProceduralAnchorGenerator(int delta, List<GraphAnchor> internalAnchor,
                AbstractNodeController controller,
                bool isInput,
                IGraphEditorController editorController)
            {
                this.delta = delta;
                this.MapsVariableId = new();
                this.variables = internalAnchor;
                this.controller = controller;
                this.isInput = isInput;
                this.editorController = editorController;
            }

            public void Update(List<AnchorDescription<K>> inputs)
            {
                this.MapsVariableId.Clear();

                var newAnchors = new List<GraphAnchor>();
                for (int i = 0; i < this.delta; i++)
                    newAnchors.Add(this.variables[i]);

                GraphAnchor newAnchor;
                int count = inputs?.Count ?? 0;
                for (int i = 0; i < count; i++)
                {
                    AnchorDescription<K> variable = inputs[i];

                    newAnchor = this.variables.Count > i + this.delta ? SetAnchor(variable, i + this.delta) : CreateAnchor(variable);

                    newAnchors.Add(newAnchor);
                    this.MapsVariableId[variable.id] = newAnchor;
                }

                for (int i = count + this.delta; i < this.variables.Count; i++)
                {
                    foreach (GraphLink link in this.variables[i].Links.ToList())
                        this.editorController.DeleteLink(this.controller.GraphController.Graph.Id, link.Id);

                    if (this.variables[i].Id != 0)
                        this.controller.GraphController.Unregister(this.variables[i].Id);
                }

                this.variables.Clear();
                this.variables.AddRange(newAnchors);
            }

            GraphAnchor SetAnchor(AnchorDescription<K> variable, int i)
            {
                GraphAnchor anchor = this.variables[i];

                anchor.AnchorType = this.isInput ? AnchorType.ValueIn : AnchorType.ValueOut;
                anchor.Type = variable.type.AssemblyQualifiedName;
                anchor.Name = variable.name;
                anchor.OnTrigger = variable.onTrigger ?? DefaultTrigger;
                anchor.Tooltip = variable.tooltip;

                return anchor;
            }

            GraphAnchor CreateAnchor(AnchorDescription<K> variable)
            {
                GraphAnchor anchor = variable.type == typeof(TriggerType)
                            ? (this.isInput ? CreateTriggerInAnchor(variable.name) : CreateTriggerOutAnchor(variable.name))
                                .Build()
                            : (this.isInput ? CreateValueInAnchor(variable.name, variable.type) : CreateValueOutAnchor(variable.name, variable.type))
                                .DefaultValue(variable.type.IsValueType ? Activator.CreateInstance(variable.type) : null)
                                .Build();
                anchor.OnTrigger = variable.onTrigger ?? DefaultTrigger;
                anchor.Tooltip = variable.tooltip;
                anchor.Id = this.controller.GraphController.RegisterEntity(anchor);
                return anchor;
            }

            private static void DefaultTrigger(GraphAnchor anchor, object value) => anchor.Value = value;

            private GraphAnchorBuilder CreateValueInAnchor(string name, Type type) => new(name, type, this.controller.Node, AnchorType.ValueIn, this.editorController);

            private GraphAnchorBuilder CreateValueOutAnchor(string name, Type type) => new(name, type, this.controller.Node, AnchorType.ValueOut, this.editorController);

            private GraphAnchorBuilder CreateTriggerInAnchor(string name) => new(name, typeof(TriggerType), this.controller.Node, AnchorType.TriggerIn, this.editorController);

            private GraphAnchorBuilder CreateTriggerOutAnchor(string name) => new(name, typeof(TriggerType), this.controller.Node, AnchorType.TriggerOut, this.editorController);
        }

        #endregion Anchor Procedural Generation
    }
}

