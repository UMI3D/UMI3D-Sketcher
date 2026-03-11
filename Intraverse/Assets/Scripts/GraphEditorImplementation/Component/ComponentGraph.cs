using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Component
{
    /// <summary>
    /// Component to add a <see cref="Graph"/> behavior to an <see cref="AbstractAsset"/>.
    /// </summary>
    [ComponentLabel("Component Graph")]
    public class ComponentGraph : AbstractComponent, IMultiEditable
    {
        #region Fields

        /// <summary>
        /// Graph that will be instantiated to define a behavior for <see cref="AbstractAsset"/> attached.
        /// </summary>
        private Graph graphTemplate = null;

        /// <summary>
        /// Controller used at runtime to define the asset behavior, based on <see cref="graphTemplate"/>.
        /// </summary>
        private GraphController graphController = null;

        /// <summary>
        /// Copy of <see cref="Graph"/> local variables. Values of this list will be send when server will starts to <see cref="graphController"/>
        /// </summary>
        private Dictionary<ulong, GraphVariable> variables = new();

        /// <summary>
        /// Stores all values set by user (override of default graph variable values)
        /// </summary>
        private Dictionary<ulong, string> valueSetByVariable = new();

        private Coroutine updateCoroutine;

        #endregion

        #region Methods

        public override void Setup(IComponentCollection collection)
        {
            base.Setup(collection);

            PlayAPI.onUMI3DLaunched.AddListener(OnServerStart);
            PlayAPI.onUMI3DStopped.AddListener(OnServerStop);

            (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).OnGraphDeleted += OnGraphDeleted;
            (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).OnGraphVariableModified += OnGraphVariableModified;
        }

        public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
        {
            base.OnClear(transaction, notifyPlayAPI);

            PlayAPI.onUMI3DLaunched.RemoveListener(OnServerStart);
            PlayAPI.onUMI3DStopped.RemoveListener(OnServerStop);

            (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).OnGraphDeleted -= OnGraphDeleted;
            (Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController).OnGraphVariableModified -= OnGraphVariableModified;

            OnServerStop();
        }

        private void OnGraphDeleted(Graph graph)
        {
            if (graph == this.graphTemplate)
                PlayAPI.RemoveComponent(this, this.collection as AbstractAsset); 
        }

        private void OnServerStart()
        {
            try
            {
                var editor = Intraverse.GraphEditor.Common.GraphEditor.controller as GraphEditorController;

                Intraverse.GraphEditor.Common.GraphEditor.isLoading = true;

                Graph copy = editor.CreateFromTemplate(this.graphTemplate);
                copy.Name += $" ({(this.collection as AbstractAsset).Label})";
                this.graphController = new GraphController(copy)
                {
                    Context = this.collection
                };
                editor.CreateGraphInstance(this.graphController);
                this.graphController.Load();

                GraphVariable var;
                foreach ((ulong varId, string varData) in this.valueSetByVariable)
                {
                    var = this.graphController.Entities.GetEntity<GraphVariable>(varId);

                    if (var is not null)
                        this.graphController.VariableChanged(false, varId, GraphObjectSerializer.TryDeserialize<object>(var.Type, varData));
                }

                Intraverse.GraphEditor.Common.GraphEditor.isLoading = false;

                this.updateCoroutine = TwinPlayer.StartCoroutine(UpdateCoroutine());
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        private void OnServerStop()
        {
            try
            {
                var editor = Intraverse.GraphEditor.Common.GraphEditor.controller as IntraverseGraphEditorController;

                if (this.updateCoroutine != null)
                {
                    TwinPlayer.StopCoroutine(this.updateCoroutine);
                    this.updateCoroutine = null;
                }

                if (this.graphController is not null)
                {
                    editor.DeleteGraphInstance(this.graphController);
                }

                this.graphController?.Delete();
                this.graphController = null;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        private IEnumerator UpdateCoroutine()
        {
            while (true)
            {
                this.graphController?.RaiseUpdateEvent();
                yield return null;
            }
        }

        public override AbstractComponentMessage GetInformation() => new InformationComponentGraph
        {
            graphId = this.graphTemplate is null ? 0 : (int)this.graphTemplate.Id,
            graphName = this.graphTemplate is null ? "" : this.graphTemplate.Name,
            variables = this.variables.Values.ToList(),
            overriddenVariables = this.valueSetByVariable.Keys.Select(id => (int)id).ToList(),
            overriddenValues = this.valueSetByVariable.Values.ToList(),
        };

        public override bool IsCompatibleWith(AbstractComponent otherComponent) => true;

        public override void OnValueChange()
        {
        }

        public override void ReceiveMessage(AbstractComponentMessage message)
        {
            switch (message)
            {
                case InformationComponentGraph graphInfo:
                    for (int i = 0; i < graphInfo.overriddenVariables.Count; i++)
                    {
                        this.valueSetByVariable[(ulong)graphInfo.overriddenVariables[i]] = graphInfo.overriddenValues[i];
                    }

                    SetGraph((ulong)graphInfo.graphId);
                    break;
                case SetVariableValueComponentGraph setVariable:

                    ulong id = setVariable.variableId;

                    if (this.variables.ContainsKey(id))
                    {
                        this.variables[id].Data = this.valueSetByVariable[id] = setVariable.data;
                    }

                    PlayAPI.OnComponentModified(this);

                    break;

                case RevertVariableComponentGraph revertVariable:

                    if (this.valueSetByVariable.ContainsKey(revertVariable.variableId))
                        this.valueSetByVariable.Remove(revertVariable.variableId);

                    OnGraphVariableModified(this.graphTemplate);

                    PlayAPI.OnComponentModified(this);

                    break;
            }
        }

        private async void SetGraph(ulong id)
        {
            while (TwinPlayer.Instance.IsSceneDiffLoading() || TwinPlayer.Instance.IsSceneLoading())
                await UMI3DAsyncManager.Yield();

            if (id != this.graphTemplate?.Id)
            {
                this.graphTemplate = id == 0 ? null : Intraverse.GraphEditor.Common.GraphEditor.controller.GetGraph(id);

                if (this.graphTemplate is not null)
                {
                    OnGraphVariableModified(this.graphTemplate);
                }

                PlayAPI.OnComponentModified(this);
            }

            Debug.Assert(this.graphTemplate != null, "No graph found with id " + id);
        }

        protected override AbstractComponent Clone_CreateEmptyComponent() => new ComponentGraph();

        /// <summary>
        /// Checks if variables were added, deleted or modified.
        /// </summary>
        /// <param name="graph"></param>
        private void OnGraphVariableModified(Graph graph)
        {
            if (graph is null)
                return;

            if (graph.Id != this.graphTemplate?.Id)
                return;

            foreach (GraphVariable variable in graph.Variables)
            {
                if (variable.GraphVariableType is Intraverse.GraphEditor.Common.Interface.GraphVariableType.Output)
                    continue;

                if (this.variables.ContainsKey(variable.Id))
                {
                    string oldType = this.variables[variable.Id].Type;

                    this.variables[variable.Id].SetFrom(variable);

                    if (oldType == variable.Type)
                    {
                        if (this.valueSetByVariable.ContainsKey(variable.Id))
                        {
                            this.variables[variable.Id].Data = this.valueSetByVariable[variable.Id];
                        }
                    }
                }
                else
                {
                    this.variables.Add(variable.Id, new(variable));

                    if (this.valueSetByVariable.ContainsKey(variable.Id))
                    {
                        this.variables[variable.Id].Data = this.valueSetByVariable[variable.Id];
                    }
                }
            }

            foreach (ulong variableId in this.variables.Keys.ToArray())
            {
                if (graph.Variables.Find(v => v.Id == variableId) is null)
                    this.variables.Remove(variableId);
            }
        }

        #endregion
    }

    public class InformationComponentGraph : AbstractComponentMessage
    {
        public int graphId;

        public string graphName;

        public List<GraphVariable> variables = new ();

        public List<int> overriddenVariables = new();

        public List<string> overriddenValues = new();
    }

    public class SetVariableValueComponentGraph : AbstractComponentMessage
    {
        public ulong variableId;

        public string data;
    }

    public class RevertVariableComponentGraph : AbstractComponentMessage
    {
        public ulong variableId;
    }
}