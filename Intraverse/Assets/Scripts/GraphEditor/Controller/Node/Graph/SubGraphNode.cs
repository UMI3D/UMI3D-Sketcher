using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.SubGraphNode
{
    [NodeLabel("Graph/Graph")]
    [NodeFilters(NodeFilters.CORE)]
    [NodeDocumentation("Input variables of the selected template are displayed as node inputs.\nOutput variables of the selected template are displayed as node outputs.")]
    public class SubGraphNode : AbstractNodeController
    {
        private const string DEFAULT_GRAPH_NAME = "Graph";

        private const string INSTANCE_SUFFIX = " (Instance)";

        #region Fields

        public Dictionary<ulong, ulong> MapsVariableInputId { get; private set; } = new();

        public Dictionary<ulong, ulong> MapsVariableOutputId { get; private set; } = new();

        private Dictionary<ulong, GraphAnchor> variableAnchor;

        private DateTime lastTimeTemplateModified, lastTimeInstanceModified;

        private ulong? templateGraphId;

        public ulong TemplateGraphId { get => this.templateGraphId ?? 0; }

        private IGraphController instanceGraphController = null;

        internal IGraphController InstanceGraphController
        {
            get => this.instanceGraphController;
            set
            {
                this.Outputs[0].Value = this.instanceGraphController = value;
            }
        }

        #endregion

        #region Methods

        public SubGraphNode(IGraphController controller) : base(controller)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.graphColor;
            this.Node.Tooltip = "Create an instance of a graph template.";
        }

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Graph", typeof(Graph))
                    .Tooltip("Template to use. This template or templates containing a graph node set to this template are not displayed")
                    .ValueInteractable()
                    .ValueDisplayed()
                    .OnTrigger(SetGraph)
#if UNITY_REFERENCES
                    .Filter(Intraverse.Common.GenericUIElement.InputFieldFactory.ONLY_ALLOWED_SUBGRAPHS)
#endif
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("Instance", typeof(IGraphController))
                .Build()
            };

            this.variableAnchor = new();
        }

        /// <inheritdoc/>
        public override void OnDelete()
        {
            base.OnDelete();

            this.variableAnchor.Clear();

            DeleteInstance();
        }

        /// <summary>
        /// Call when graph input is set
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="arg2"></param>
        private void SetGraph(GraphAnchor anchor, object arg2)
        {
            ulong? id = GraphObjectConverter.TryConvert<ulong?>(arg2);
            if (id.HasValue && ContainThis(id.Value))
            {
                this.Node.Color = GraphEditorColor.errorColor;

                anchor.Value = null;
            }
            else
            {
                this.Node.Color = GraphEditorColor.graphColor;
                anchor.Value = arg2;
            }

            UpdateTemplate();
        }

        /// <summary>
        /// check for circular reference
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool ContainThis(ulong id)
        {
            if (this.GraphController.Graph.Id == id)
                return true;

            IGraphController g = this.GraphController.Controller.GetGraphController(id);
            if (g == null)
                return false;

            foreach (Interface.INodeController node in g.NodeControllers.GetEntities())
            {
                if (node is SubGraphNode sub)
                {
                    ulong subId = GraphObjectConverter.TryConvert<ulong>(sub.Inputs[0].Value);
                    if (ContainThis(subId))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Delete old sub graph instance
        /// Create new sub graph instance
        /// Update input and output
        /// </summary>
        private void UpdateTemplate()
        {
            ulong newGraphId = GraphObjectConverter.TryConvert<ulong>(this.Inputs[0].Value);

            if (this.TemplateGraphId != newGraphId)
            {
                DeleteInstance();
                this.templateGraphId = newGraphId == 0 ? null : newGraphId;
                CreateInstance();
            }

            ForceUpdateTemplate(this.InstanceGraphController?.Graph);
        }

        struct VariableDescription
        {
            public ulong id;

            public Type type;

            public string name;

            public string data;

            public GraphVariableType variableType;
        }

        private void ForceUpdateTemplate(Graph graph)
        {
            List<VariableDescription> inputs = (graph?.Variables ?? new())
                .Where(variable => variable.GraphVariableType == GraphVariableType.Input)
                .Select(variable => new VariableDescription()
                {
                    id = variable.Id,
                    type = Type.GetType(variable.Type),
                    name = variable.Name,
                    variableType = variable.GraphVariableType,
                    data = variable.Data
                }).ToList();

            List<VariableDescription> outputs = (graph?.Variables ?? new())
                .Where(variable => variable.GraphVariableType == GraphVariableType.Output)
                .Select(variable => new VariableDescription()
                {
                    id = variable.Id,
                    type = Type.GetType(variable.Type),
                    name = variable.Name,
                    variableType = variable.GraphVariableType,
                    data = variable.Data
                }).ToList();

            UpdateInputs(inputs);
            UpdateOutputs(outputs);

            this.GraphController.Controller.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        private void UpdateInputs(List<VariableDescription> inputs)
        {
            this.MapsVariableInputId.Clear();
            var newInputs = new List<GraphAnchor>()
            {
                this.Inputs[0]
            };
            int delta = newInputs.Count;
            int count = inputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                VariableDescription variable = inputs[i];

                if (variable.variableType != GraphVariableType.Input)
                    continue;

                if (this.Inputs.Count > i + delta)
                {
                    newInputs.Add(this.Inputs[i + delta]);

                    this.Inputs[i + delta].AnchorType = variable.type == typeof(TriggerType) ? AnchorType.TriggerIn : AnchorType.ValueIn;
                    this.Inputs[i + delta].Type = variable.type.AssemblyQualifiedName;
                    this.Inputs[i + delta].OnTrigger = InputTrigger(variable.id);
                    this.Inputs[i + delta].Name = variable.name;

                    this.MapsVariableInputId[variable.id] = this.Inputs[i + delta].Id;
                }
                else
                {
                    GraphAnchor newAnchor = variable.type == typeof(TriggerType)
                        ? CreateTriggerInAnchor(variable.name)
                            .OnTrigger(InputTrigger(variable.id))
                            .Build()
                        : CreateValueInAnchor(variable.name, variable.type)
                            .ValueInteractable()
                            .OnTrigger(InputTrigger(variable.id))
                            .Build();

                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newInputs.Add(newAnchor);

                    this.MapsVariableInputId[variable.id] = newAnchor.Id;
                }
            }

            for (int i = count + 2; i < this.Inputs.Count; i++)
            {
                foreach (GraphLink link in this.Inputs[i].Links.ToList())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Inputs[i].Id != 0)
                    this.GraphController.Unregister(this.Inputs[i].Id);
            }

            this.InternalInputs = newInputs;
        }

        /// <summary>
        /// Call when an input value is set.
        /// Notify sub graph that an input variable is set.
        /// </summary>
        /// <param name="varId"></param>
        /// <returns></returns>
        private Action<GraphAnchor, object> InputTrigger(ulong varId)
        {
            void trig(GraphAnchor anchor, object arg2)
            {
                anchor.Value = arg2;
                if (this.InstanceGraphController?.Graph?.Id is not null)
                    this.GraphController.OtherGraphVariableChanged(this.InstanceGraphController.Graph.Id, varId, anchor.AnchorType == AnchorType.TriggerIn ? null : arg2);
            }

            return trig;
        }

        private void UpdateOutputs(List<VariableDescription> outputs)
        {
            this.MapsVariableOutputId.Clear();
            var newOutputs = new List<GraphAnchor>()
            {
                this.Outputs[0]
            };
            int delta = newOutputs.Count;
            int count = outputs?.Count ?? 0;
            this.variableAnchor.Clear();
            for (int i = 0; i < count; i++)
            {
                VariableDescription variable = outputs[i];

                if (variable.variableType != GraphVariableType.Output)
                    continue;

                GraphAnchor anchor;

                if (this.Outputs.Count > i + delta)
                {
                    newOutputs.Add(this.Outputs[i + delta]);

                    this.Outputs[i + delta].AnchorType = variable.type == typeof(TriggerType) ? AnchorType.TriggerOut : AnchorType.ValueOut;
                    this.Outputs[i + delta].Type = variable.type.AssemblyQualifiedName;
                    this.Outputs[i + delta].Name = variable.name;
                    anchor = this.Outputs[i + delta];

                    this.MapsVariableOutputId[variable.id] = this.Outputs[i + delta].Id;
                }
                else
                {
                    anchor = variable.type == typeof(TriggerType)
                        ? CreateTriggerOutAnchor(variable.name)
                            .Build()
                        : CreateValueOutAnchor(variable.name, variable.type)
                            .DefaultValue(variable.type.IsValueType ? Activator.CreateInstance(variable.type) : null)
                            .Build();

                    anchor.Id = this.GraphController.RegisterEntity(anchor);
                    newOutputs.Add(anchor);

                    this.MapsVariableOutputId[variable.id] = anchor.Id;
                }

                if (!string.IsNullOrEmpty(variable.data))
                {
                    anchor.Value = ObjectSerializer.Deserialize(variable.type, variable.data);
                }

                this.variableAnchor.Add(variable.id, anchor);
            }

            for (int i = count + 1; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;
        }

        /// <summary>
        /// Instantiates a graph template and change the node name.
        /// </summary>
        private void CreateInstance()
        {
            if (this.TemplateGraphId == 0 || this.GraphController?.Graph?.Id == null)
                return;

            IInternalGraphEditorController editor = this.GraphController.Controller
                ?? throw new Exception($"{nameof(SubGraphNode)}.{nameof(CreateInstance)} : GraphEditorController null");
            Graph copy = editor.CreateFromTemplate(this.TemplateGraphId);

            if (copy == null)
                return;

            copy.GraphParentId = this.GraphController.Graph.Id;

            this.Node.Name = copy.Name;
            copy.Name += INSTANCE_SUFFIX;
            this.InstanceGraphController = new GraphController(copy, this.GraphController.Controller, this.GraphController.NodeBuilder, this.GraphController.Logger)
            {
                Context = this.GraphController.Context
            };
            this.InstanceGraphController.Graph.IsInstance = true;
            editor.CreateGraphInstance(this.InstanceGraphController);
            this.InstanceGraphController.Load();

            this.InstanceGraphController = editor.GetGraphController(copy.Id);
            this.InstanceGraphController.OnLocalVariableChanged += OnVariableChanged;
            this.InstanceGraphController.OnNodeCreated += (_) => InstanceModified();
            this.InstanceGraphController.OnNodeDeleted += (_) => InstanceModified();
            this.InstanceGraphController.OnLinkCreated += (_) => InstanceModified();
            this.InstanceGraphController.OnLinkDeleted += (_) => InstanceModified();
            this.InstanceGraphController.OnNodeInputSet += (_, _) => InstanceModified();

            IGraphController templateController = editor.GetGraphController(this.TemplateGraphId);
            // We don't listen to node moved as closing/opening the instance graph tab redraw everything.
            templateController.OnDelete += () => OnNodeDeleted();
            templateController.OnNodeCreated += OnNodeCreated;
            templateController.OnNodeDeleted += OnNodeDeleted;
            templateController.OnLinkCreated += OnLinkCreated;
            templateController.OnLinkDeleted += OnLinkDeleted;
            templateController.OnNodeInputSet += OnNodeInputSet;
            templateController.OnVariableCreated += OnVariableCreated;
            templateController.OnVariableDeleted += OnVariableDeleted;
            templateController.OnVariableModified += OnVariableModified;
            templateController.OnFunctionCreated += OnGraphFunctionCreated;
            templateController.OnFunctionDeleted += OnGraphFunctionDeleted;
            templateController.OnFunctionModified += OnGraphFunctionModified;
        }

        /// <summary>
        /// Delete a graph template instance
        /// </summary>
        private void DeleteInstance()
        {
            this.Node.Name = DEFAULT_GRAPH_NAME;

            IInternalGraphEditorController editor = this.GraphController.Controller;

            if (this.InstanceGraphController is not null)
            {
                editor.DeleteGraphInstance(this.InstanceGraphController);
                this.InstanceGraphController.OnLocalVariableChanged -= OnVariableChanged;
                this.InstanceGraphController.Delete();
                this.InstanceGraphController = null;
            }

            IGraphController templateController = editor.GetGraphController(this.TemplateGraphId);

            if (templateController is not null)
            {
                templateController.OnDelete -= OnNodeDeleted;
                templateController.OnNodeCreated -= OnNodeCreated;
                templateController.OnNodeDeleted -= OnNodeDeleted;
                templateController.OnLinkCreated -= OnLinkCreated;
                templateController.OnLinkDeleted -= OnLinkDeleted;
                templateController.OnNodeInputSet -= OnNodeInputSet;
                templateController.OnVariableCreated -= OnVariableCreated;
                templateController.OnVariableDeleted -= OnVariableDeleted;
                templateController.OnVariableModified -= OnVariableModified;
                templateController.OnFunctionCreated -= OnGraphFunctionCreated;
                templateController.OnFunctionDeleted -= OnGraphFunctionDeleted;
                templateController.OnFunctionModified -= OnGraphFunctionModified;
            }
        }

        private void InstanceModified() => this.lastTimeInstanceModified = DateTime.Now;

        #region Template events

        /// <summary>
        /// Called when an output variable is set.
        /// Set matching output value.
        /// </summary>
        /// <param name="variableId"></param>
        /// <param name="value"></param>
        private void OnVariableChanged(ulong variableId, object value)
        {
            if (this.variableAnchor.ContainsKey(variableId))
            {
                GraphAnchor anchor = this.variableAnchor[variableId];
                if (anchor.AnchorType == AnchorType.TriggerOut)
                    anchor.TriggerObservers();
                else
                    anchor.Value = value;
            }
        }

        private void OnNodeDeleted()
        {
            DeleteInstance();
            this.Outputs[0].Value = this.templateGraphId = null;
            this.Node.Color = GraphEditorColor.errorColor;
            ForceUpdateTemplate(null);
        }

        private void OnNodeCreated(GraphNode node)
        {
            if (this.GraphController.Controller.IsLoading)
                return;

            TransmitModificationOrRecreateInstance(() => this.InstanceGraphController.CreateNode(node.Type, node.Position, node));
        }

        private void OnNodeDeleted(GraphNode node)
        {
            if (this.GraphController.Controller.IsLoading || this.GraphController.Context != null)
                return;

            TransmitModificationOrRecreateInstance(() => this.InstanceGraphController.DeleteNode(node.Id));
        }

        private void OnLinkCreated(GraphLink link)
        {
            if (this.GraphController.Controller.IsLoading || this.GraphController.Context != null)
                return;

            TransmitModificationOrRecreateInstance(() => this.InstanceGraphController.CreateLink(link.From, link.To, link));
        }

        private void OnLinkDeleted(GraphLink link)
        {
            if (this.GraphController.Controller.IsLoading || this.GraphController.Context != null)
                return;

            TransmitModificationOrRecreateInstance(() => this.InstanceGraphController.DeleteLink(link.Id));
        }

        private void OnNodeInputSet(GraphNode node, GraphAnchor anchor)
        {
            if (this.GraphController.Controller.IsLoading || this.GraphController.Context != null)
                return;

            TransmitModificationOrRecreateInstance(() => this.InstanceGraphController.SetNodeInputValue(node.Id, anchor.Id, anchor.Data));
        }

        private void TransmitModificationOrRecreateInstance(Action action)
        {
            TimeSpan span = this.lastTimeInstanceModified - this.lastTimeTemplateModified;

            if (span.Ticks > 0)
            {
                this.templateGraphId = null;
                UpdateTemplate();
            }
            else
            {
                action?.Invoke();
            }

            this.lastTimeTemplateModified = DateTime.Now;
        }

        /// <summary>
        /// When a variable is created in the template, creates one for the local instance.
        /// </summary>
        /// <param name="variable"></param>
        private void OnVariableCreated(GraphVariable variable)
        {
            if (this.GraphController.Context is not null)
                return;

            try
            {
                GraphVariable newVariable = new(variable);
                newVariable.Id = variable.Id;
                this.InstanceGraphController.Entities.Register(newVariable.Id, newVariable);
                this.InstanceGraphController.Graph.Variables.Add(newVariable);
                NotifyViewSetEntity(variable);

                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template creates a variable but impossible to handle it");
            }
        }

        /// <summary>
        /// When a variable is deleted from the template, deletes its local version from the local instance.
        /// </summary>
        /// <param name="variable"></param>
        private void OnVariableDeleted(GraphVariable variable)
        {
            if (this.GraphController.Context != null)
                return;

            try
            {
                GraphVariable localVariable = this.InstanceGraphController.Entities.GetEntity<GraphVariable>(variable.Id);
                this.InstanceGraphController.Entities.Unregister(variable.Id);
                this.InstanceGraphController.Graph.Variables.Remove(localVariable);
                NotifyViewSetEntity(variable);
                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template deletes a variable but impossible to handle it");
            }
        }

        /// <summary>
        /// When a variable is modified in the template, modifies its local version in the local instance.
        /// </summary>
        /// <param name="variable"></param>
        private void OnVariableModified(GraphVariable variable)
        {
            if (this.GraphController.Context != null)
                return;

            try
            {
                GraphVariable localVariable = this.InstanceGraphController.Entities.GetEntity<GraphVariable>(variable.Id);
                localVariable.SetFrom(variable);

                this.InstanceGraphController.VariableChanged(false, variable.Id, ObjectSerializer.Deserialize(localVariable.Type, localVariable.Data));
                NotifyViewSetEntity(variable);
                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template modifies a variable but impossible to handle it");
            }
        }

        private void OnGraphFunctionCreated(GraphFunction function)
        {
            if (this.GraphController.Context is not null)
                return;

            try
            {
                GraphFunction newFunction = new(function);
                newFunction.Id = function.Id;
                this.InstanceGraphController.Entities.Register(newFunction.Id, newFunction);
                this.InstanceGraphController.Graph.Functions.Add(newFunction);
                NotifyViewSetEntity(function);

                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template creates a function but impossible to handle it");
            }
        }

        private void OnGraphFunctionDeleted(GraphFunction function)
        {
            if (this.GraphController.Context != null)
                return;

            try
            {
                GraphFunction localFunction = this.InstanceGraphController.Entities.GetEntity<GraphFunction>(function.Id);
                this.InstanceGraphController.Entities.Unregister(function.Id);
                this.InstanceGraphController.Graph.Functions.Remove(localFunction);
                NotifyViewSetEntity(function);
                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template deletes a function but impossible to handle it");
            }
        }

        private void OnGraphFunctionModified(GraphFunction function)
        {
            if (this.GraphController.Context != null)
                return;

            try
            {
                GraphFunction localFunction = this.InstanceGraphController.Entities.GetEntity<GraphFunction>(function.Id);
                localFunction.SetFrom(function);

                NotifyViewSetEntity(function);
                ForceUpdateTemplate(this.InstanceGraphController.Graph);
            }
            catch
            {
                this.GraphController.Logger.LogError("Sub Graph node : template modifies a function but impossible to handle it");
            }
        }

        #endregion

        #endregion
    }
}