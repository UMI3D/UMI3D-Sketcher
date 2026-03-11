using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.SubGraphNode
{
    [NodeLabel("Graph")]
    [NodeDocumentation("Input variables of the selected template are displayed as node inputs.\nOutput variables of the selected template are displayed as node outputs.")]
    public class SubGraphNode : AbstractNodeController
    {
        public Dictionary<ulong, ulong> MapsVariableInputId { get; private set; } = new();
        public Dictionary<ulong, ulong> MapsVariableOutputId { get; private set; } = new();

        Dictionary<ulong, GraphAnchor> variableAnchor;
        ulong templateGraphId;
        GraphController instanceGraphController;

        string defaultName;

        public SubGraphNode(IGraphController controller) : base(controller)
        {
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.objectColor;
            this.Node.Tooltip = "Create an instance of a graph template.";
            this.defaultName = "Graph";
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
                .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor("", typeof(Graph))
                .Build()
            };

            if (Common.GraphEditor.controller is GraphEditorController graphEditorController)
            {
                graphEditorController.OnGraphCreated += this.SubGraphNode_OnGraphCreated;
                graphEditorController.OnGraphDeleted += this.SubGraphNode_OnGraphDeleted;
                graphEditorController.OnGraphModified += this.SubGraphNode_OnGraphModified;
                graphEditorController.OnGraphVariableModified += this.SubGraphNode_OnGraphVariableModified;
                graphEditorController.OnVariableTypeChanged += this.SubGraphNode_OnVariableTypeChanged;
            }

            this.variableAnchor = new();
        }

        /// <inheritdoc/>
        public override void OnDelete()
        {
            base.OnDelete();
            (Common.GraphEditor.controller as GraphEditorController).OnGraphCreated -= this.SubGraphNode_OnGraphCreated;
            (Common.GraphEditor.controller as GraphEditorController).OnGraphDeleted -= this.SubGraphNode_OnGraphDeleted;
            (Common.GraphEditor.controller as GraphEditorController).OnGraphModified -= this.SubGraphNode_OnGraphModified;
            (Common.GraphEditor.controller as GraphEditorController).OnGraphVariableModified -= this.SubGraphNode_OnGraphVariableModified;
            (Common.GraphEditor.controller as GraphEditorController).OnVariableTypeChanged -= this.SubGraphNode_OnVariableTypeChanged;
            this.variableAnchor.Clear();

            DeleteInstance();
        }

        private void SubGraphNode_OnGraphVariableModified(Graph obj)
        {
            UpdateTemplateIfNeeded(obj.Id);
        }

        private void SubGraphNode_OnGraphModified(Graph obj)
        {
            UpdateTemplateIfNeeded(obj.Id);
        }

        private void SubGraphNode_OnGraphDeleted(Graph obj)
        {
            UpdateTemplateIfNeeded(obj.Id);
        }

        private void SubGraphNode_OnGraphCreated(Graph obj)
        {
            UpdateTemplateIfNeeded(obj.Id);
        }

        private void SubGraphNode_OnVariableTypeChanged(ulong arg1, ulong arg2, string arg3)
        {
            UpdateTemplateIfNeeded(arg1);
        }

        /// <summary>
        /// Call when graph input is set
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="arg2"></param>
        private void SetGraph(GraphAnchor anchor, object arg2)
        {
            ulong id = GraphObjectConverter.TryConvert<ulong>(arg2);
            if (ContainThis(id))
            {
                this.Node.Color = GraphEditorColor.errorColor;

                this.Outputs[0].Value = anchor.Value = 0;
            }
            else
            {
                this.Node.Color = GraphEditorColor.objectColor;
                this.Outputs[0].Value = anchor.Value = arg2;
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

            GraphController g = (Common.GraphEditor.controller as GraphEditorController)?.GetGraphController(id);
            if (g == null)
                return false;

            foreach (Interface.INodeController Inode in g.NodeControllers.GetEntities())
                if (Inode is SubGraphNode sub)
                {
                    ulong subid = GraphObjectConverter.TryConvert<ulong>(sub.Inputs[0].Value);
                    if (ContainThis(subid))
                        return true;
                }

            return false;
        }

        /// <summary>
        /// Delete old sub graph instance
        /// Create new sub graph instance
        /// Update input and output
        /// </summary>
        public void UpdateTemplate()
        {
            ulong newGraphId = GraphObjectConverter.TryConvert<ulong>(this.Inputs[0].Value);

            if (this.templateGraphId != newGraphId)
            {
                DeleteInstance();
                this.templateGraphId = newGraphId;
                CreateInstance();
            }

            ForceUpdateTemplate();
        }

        public void UpdateTemplateIfNeeded(ulong graphUpdatedId)
        {
            if (this.templateGraphId == graphUpdatedId)
            {
                DeleteInstance();
                CreateInstance();
                ForceUpdateTemplate();
            }
            else if (this.instanceGraphController?.Graph.Id == graphUpdatedId)
                ForceUpdateTemplate();

        }

        public void ForceUpdateTemplate()
        {
            Graph CurrentGraph = this.instanceGraphController?.Graph;
            List<(Type, string Name, ulong varId, bool? input)> variables = (CurrentGraph?.Variables ?? new()).Select(variable => (Type.GetType(variable.Type), variable.Name, variable.Id, IsInOutPut(variable))).ToList();

            UpdateInputs(variables.Where(c => c.input.HasValue && c.input.Value).ToList());
            UpdateOutputs(variables.Where(c => c.input.HasValue && !c.input.Value).ToList());

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        bool? IsInOutPut(GraphVariable variable) =>
            variable.GraphVariableType == Common.Interface.GraphVariableType.Input ? true :
            variable.GraphVariableType == Common.Interface.GraphVariableType.Output ? false :
            null;

        public void UpdateInputs(List<(Type, string Name, ulong varId, bool? Input)> inputs)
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
                (Type type, string name, ulong varId, bool? input) = inputs[i];

                if (!input.HasValue || !input.Value)
                    continue;

                if (this.Inputs.Count > i + delta)
                {
                    newInputs.Add(this.Inputs[i + delta]);

                    this.Inputs[i + delta].AnchorType = type == typeof(TriggerType) ? AnchorType.TriggerOut : AnchorType.ValueOut;
                    this.Inputs[i + delta].Type = type.AssemblyQualifiedName;
                    this.Inputs[i + delta].OnTrigger = InputTrigger(varId);
                    this.Inputs[i + delta].Name = name;

                    this.MapsVariableInputId[varId] = this.Inputs[i + delta].Id;
                }
                else
                {
                    GraphAnchor newAnchor = type == typeof(TriggerType) ? CreateTriggerInAnchor(name).OnTrigger(InputTrigger(varId)).Build() :
                        CreateValueInAnchor(name, type)
                        .ValueInteractable()
                        .OnTrigger(InputTrigger(varId))
                        .Build();
                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newInputs.Add(newAnchor);

                    this.MapsVariableInputId[varId] = newAnchor.Id;
                }
            }

            for (int i = count + 2; i < this.Inputs.Count; i++)
            {
                foreach (GraphLink link in this.Inputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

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
                if (this.instanceGraphController?.Graph?.Id is not null)
                    this.GraphController.OtherGraphVariableChanged(this.instanceGraphController.Graph.Id, varId, anchor.AnchorType == AnchorType.TriggerIn ? null : arg2);
            };

            return trig;

        }

        public void UpdateOutputs(List<(Type, string Name, ulong varId, bool? Input)> outputs)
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
                (Type type, string name, ulong varId, bool? input) = outputs[i];

                if (!input.HasValue || input.Value)
                    continue;

                GraphAnchor anchor;

                if (this.Outputs.Count > i + delta)
                {
                    newOutputs.Add(this.Outputs[i + delta]);

                    this.Outputs[i + delta].AnchorType = type == typeof(TriggerType) ? AnchorType.TriggerOut : AnchorType.ValueOut;
                    this.Outputs[i + delta].Type = type.AssemblyQualifiedName;
                    this.Outputs[i + delta].Name = name;
                    anchor = this.Outputs[i + delta];

                    this.MapsVariableOutputId[varId] = this.Outputs[i + delta].Id;
                }
                else
                {
                    anchor = type == typeof(TriggerType) ? CreateTriggerOutAnchor(name).Build() : CreateValueOutAnchor(name, type).DefaultValue(type.IsValueType ? Activator.CreateInstance(type) : null).Build();
                    anchor.Id = this.GraphController.RegisterEntity(anchor);
                    newOutputs.Add(anchor);

                    this.MapsVariableOutputId[varId] = anchor.Id;
                }

                this.variableAnchor.Add(varId, anchor);
            }

            for (int i = count + 1; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;
        }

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

        /// <summary>
        /// Instanciate a graph template and change the node name.
        /// </summary>
        private void CreateInstance()
        {
            if (this.templateGraphId == 0)
                return;

            var editor = Intraverse.GraphEditor.Common.GraphEditor.controller as GraphEditorController;

            Graph copy = editor.CreateFromTemplate(this.templateGraphId);
            copy.GraphParentId = this.GraphController.Graph.Id;

            this.Node.Name = copy.Name;

            this.instanceGraphController = new GraphController(copy) { Context = this.GraphController.Context };
            this.instanceGraphController.Graph.IsInstance = true;
            editor.CreateGraphInstance(this.instanceGraphController);
            this.instanceGraphController.Load();

            this.instanceGraphController = (Common.GraphEditor.controller as GraphEditorController)?.GetGraphController(copy.Id);

            this.instanceGraphController.OnLocalVariableChanged += OnVariableChanged;
        }

        /// <summary>
        /// Delete a graph template instance
        /// </summary>
        private void DeleteInstance()
        {
            this.Node.Name = this.defaultName;

            var editor = Intraverse.GraphEditor.Common.GraphEditor.controller as GraphEditorController;

            if (this.instanceGraphController is not null)
            {
                editor.DeleteGraphInstance(this.instanceGraphController);
                this.instanceGraphController.OnLocalVariableChanged -= OnVariableChanged;
                this.instanceGraphController.Delete();
                this.instanceGraphController = null;
            }
        }
    }
}