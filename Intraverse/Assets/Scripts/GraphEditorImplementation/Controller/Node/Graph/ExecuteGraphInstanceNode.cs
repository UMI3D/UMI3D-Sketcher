using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeLabel("Graph/Execute Graph Instance")]
    public class ExecuteGraphInstanceNode : AbstractNodeController
    {
        #region Fields

        private readonly int defaultNumberOfInputs;

        /// <summary>
        /// Id of the type of graph set.
        /// </summary>
        private ulong graphId = 0;

        private IGraphController instanceGraphController;

        /// <summary>
        /// Link this node anchor ids to their associated position in graph instance variables list.
        /// </summary>
        private Dictionary<GraphAnchor, int> anchorsToInstanceVariables = new();

        private Dictionary<ulong, GraphAnchor> instanceVariablesToAnchors = new();

        #endregion

        #region Methods

        public ExecuteGraphInstanceNode(IGraphController controller) : base(controller)
        {
            this.GraphController.Controller.OnGraphDeleted += OnGraphDeleted;
            this.GraphController.Controller.OnGraphVariableModified += OnGraphVariableModified;

            this.defaultNumberOfInputs = this.Inputs.Count;
        }

        public override void OnDelete()
        {
            base.OnDelete();
            this.GraphController.Controller.OnGraphDeleted -= OnGraphDeleted;
            this.GraphController.Controller.OnGraphVariableModified -= OnGraphVariableModified;

            if (this.instanceGraphController is not null)
                this.instanceGraphController.OnLocalVariableChanged -= OnVariableChanged;
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Trigger or set value of a graph instance";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Graph Type", typeof(Graph))
                    .OnTrigger(SetGraphType)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Instance", typeof(IGraphController))
                    .Tooltip("Graph Instance to trigger")
                    .OnTrigger(SetGraphInstance)
                    .Build()
            };

            this.InternalOutputs = new();
        }

        /// <summary>
        /// Setter for <see cref="instanceGraphController"/>.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="newValue"></param>
        private void SetGraphInstance(GraphAnchor anchor, object newValue)
        {
            if (this.instanceGraphController is not null)
                this.instanceGraphController.OnLocalVariableChanged -= OnVariableChanged;

            IGraphController controller = GraphObjectConverter.TryConvert<IGraphController>(newValue);
            anchor.Value = controller;

            if (controller is null || controller.Graph.GraphTemplateId != this.graphId)
            {
                this.instanceGraphController = null;
                return;
            }

            this.instanceGraphController = controller;
            this.instanceGraphController.OnLocalVariableChanged += OnVariableChanged;

            for (int i = this.defaultNumberOfInputs; i < this.Inputs.Count; i++)
            {
                if (this.Inputs[i].AnchorType == AnchorType.TriggerIn)
                    continue;

                ApplyInputToInstance(this.Inputs[i]);
            }
        }

        /// <summary>
        /// Setter for <see cref="graphId"/>.
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="newValue"></param>
        private void SetGraphType(GraphAnchor anchor, object newValue)
        {
            ulong graphId = GraphObjectConverter.TryConvert<ulong>(newValue);
            anchor.Value = graphId;

            if (graphId == this.graphId)
                return;

            this.graphId = graphId;

            var editor = Common.GraphEditor.controller as IntraverseGraphEditorController;
            IGraphController graphTypeController = editor.GetGraphController(this.graphId);
            GenerateStructure(graphTypeController?.Graph);
        }

        private struct NodeLinks
        {
            public Dictionary<int, List<GraphLink>> linksRemovedFromInputs;
            public Dictionary<int, List<GraphLink>> linksRemovedFromOutputs;
        }

        /// <summary>
        /// Generates all node structure (inputs and outputs)
        /// </summary>
        public void GenerateStructure(Graph graph)
        {
            // 1. Clean previous data
            this.anchorsToInstanceVariables.Clear();
            this.instanceVariablesToAnchors.Clear();

            NodeLinks linksRemoved = ClearInputsAndOutputs();

            if (graph == null)
                return;

            // 2. Generates inputs and outputs
            CreateInputsAndOutputs(graph);

            NotifyViewSetEntity(this.Node);

            // 3. Try to recreate links removed during step 1.
            TryRecreateLinks(linksRemoved);
        }

        private NodeLinks ClearInputsAndOutputs()
        {
            Dictionary<int, List<GraphLink>> linksRemovedFromInputs = new(), linksRemovedFromOutputs = new();

            // 1. Clear all inputs
            for (int i = this.defaultNumberOfInputs; i < this.Inputs.Count; i++)
            {
                linksRemovedFromInputs[i - this.defaultNumberOfInputs] = new List<GraphLink>(this.Inputs[i].Links);
                foreach (GraphLink link in this.Inputs[i].Links.ToArray())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                this.GraphController.Unregister(this.Inputs[i].Id);
            }

            int count = this.Inputs.Count;
            for (int i = this.defaultNumberOfInputs; i < count; i++)
            {
                this.InternalInputs.RemoveAt(this.defaultNumberOfInputs);
            }

            // 2. Clear all outputs
            for (int i = 0; i < this.Outputs.Count; i++)
            {
                linksRemovedFromOutputs[i] = new List<GraphLink>(this.Outputs[i].Links);
                foreach (GraphLink link in this.Outputs[i].Links.ToArray())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.Node.Outputs.Clear();
            this.InternalOutputs.Clear();

            UnityEngine.Debug.Assert(this.Node.Inputs.Count == this.defaultNumberOfInputs);
            UnityEngine.Debug.Assert(this.Inputs.Count == this.defaultNumberOfInputs);
            UnityEngine.Debug.Assert(this.Node.Outputs.Count == 0);
            UnityEngine.Debug.Assert(this.Outputs.Count == 0);

            NotifyViewSetEntity(this.Node);

            return new() { linksRemovedFromInputs = linksRemovedFromInputs, linksRemovedFromOutputs = linksRemovedFromOutputs };
        }

        private void CreateInputsAndOutputs(Graph graph)
        {
            UnityEngine.Debug.Assert(graph != null);

            Type type;
            GraphAnchor newAnchor;
            int i = 0;

            foreach (GraphVariable variable in graph.Variables)
            {
                type = Type.GetType(variable.Type);
                newAnchor = null;

                switch (variable.GraphVariableType)
                {
                    case Common.Interface.GraphVariableType.Input:

                        newAnchor = (type == typeof(TriggerType))
                            ? CreateTriggerInAnchor(variable.Name)
                                .OnTrigger(OnInputTrigger)
                                .Build()
                            : CreateValueInAnchor(variable.Name, type)
                                .ValueInteractable()
                                .OnTrigger(OnInputTrigger)
                                .Build();
                        newAnchor.Id = this.GraphController.RegisterEntity(newAnchor, true);

                        this.InternalInputs.Add(newAnchor);

                        break;
                    case Common.Interface.GraphVariableType.Output:
                        newAnchor = (type == typeof(TriggerType)) ?
                            CreateTriggerOutAnchor(variable.Name).Build()
                            : CreateValueOutAnchor(variable.Name, type)
                            .Build();
                        newAnchor.Id = this.GraphController.RegisterEntity(newAnchor, true);

                        this.InternalOutputs.Add(newAnchor);

                        break;
                }

                if (newAnchor != null)
                {
                    this.anchorsToInstanceVariables[newAnchor] = i;
                    this.instanceVariablesToAnchors[variable.Id] = newAnchor;
                }

                i++;
            }
        }

        /// <summary>
        /// Tries to recreate links that we removed when updating node anchors.
        /// </summary>
        /// <param name="linksRemovedFromInputs"></param>
        /// <param name="linksRemovedFromOutputs"></param>
        private void TryRecreateLinks(NodeLinks linksRemoved)
        {
            for (int i = this.defaultNumberOfInputs; i < this.Inputs.Count; i++)
            {
                string to = this.Inputs[i].Type;

                if (linksRemoved.linksRemovedFromInputs.TryGetValue(i - this.defaultNumberOfInputs, out List<GraphLink> links))
                {
                    foreach (GraphLink link in links)
                    {
                        GraphAnchor other = this.GraphController.Entities.GetEntity<GraphAnchor>(link.From);
                        if (other is null)
                            continue;

                        if (!GraphObjectConverter.AreTypesCompatible(other.Type, to))
                            continue;

                        this.GraphController.CreateLink(other.Id, this.Inputs[i].Id);
                    }
                }
            }

            for (int i = 0; i < this.Outputs.Count; i++)
            {
                string from = this.Outputs[i].Type;

                if (linksRemoved.linksRemovedFromOutputs.TryGetValue(i, out List<GraphLink> links))
                {
                    foreach (GraphLink link in links)
                    {
                        GraphAnchor other = this.GraphController.Entities.GetEntity<GraphAnchor>(link.To);
                        if (other is null)
                            continue;

                        if (!GraphObjectConverter.AreTypesCompatible(from, other.Type))
                            continue;

                        this.GraphController.CreateLink(this.Outputs[i].Id, other.Id);
                    }
                }
            }
        }

        #region Event handling

        private void OnGraphDeleted(Graph graph)
        {
            if (graph?.Id == this.graphId)
            {
                this.Inputs[0].OnTrigger(this.Inputs[0], null);
            }
        }

        private void OnGraphVariableModified(Graph graph)
        {
            if (graph == null)
                return;

            if (graph.Id != this.graphId)
                return;

            GenerateStructure(graph);
        }

        private void OnInputTrigger(GraphAnchor anchor, object newValue)
        {
            anchor.Value = newValue;

            ApplyInputToInstance(anchor);
        }

        private void ApplyInputToInstance(GraphAnchor anchor)
        {
            if (this.instanceGraphController is null)
            {
                return;
            }

            if (this.anchorsToInstanceVariables.TryGetValue(anchor, out int varPosition))
            {
                if (this.instanceGraphController.Graph.Variables.Count <= varPosition)
                {
                    UnityEngine.Debug.LogError($"{nameof(ExecuteGraphInstanceNode)}.{nameof(OnInputTrigger)} : error no graph variable found at {varPosition}");
                    return;
                }

                GraphVariable variable = this.instanceGraphController.Graph.Variables[varPosition];
                this.GraphController.OtherGraphVariableChanged(this.instanceGraphController.Graph.Id, variable?.Id ?? 0, anchor.Value);
            }
            else
            {
                UnityEngine.Debug.LogError($"{nameof(ExecuteGraphInstanceNode)}.{nameof(OnInputTrigger)} : error no entry found for anchor {anchor.Id}");
            }
        }

        private void OnVariableChanged(ulong variableId, object newValue)
        {
            UnityEngine.Debug.Assert(this.instanceGraphController != null);
            if (this.instanceGraphController is null)
                return;

            GraphVariable variable = this.instanceGraphController.Graph.Variables.Find(v => v.Id == variableId);
            UnityEngine.Debug.Assert(variable != null);

            if (variable is null)
                return;

            if (variable.GraphVariableType != Common.Interface.GraphVariableType.Output)
                return;

            if (this.instanceVariablesToAnchors.TryGetValue(variableId, out GraphAnchor anchor))
            {
                if (anchor.AnchorType is AnchorType.TriggerOut)
                    anchor.TriggerObservers();
                else
                    anchor.Value = newValue;
            }
            else
            {
                UnityEngine.Debug.LogError($"{nameof(ExecuteGraphInstanceNode)}.{nameof(OnVariableChanged)} : no anchors found for variable {variableId}");
            }
        }

        #endregion

        #endregion
    }
}