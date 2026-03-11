using DigitalTwinMaker.Scene;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#else
using Intraverse.Common.GenericUIElement.CustomElement;
#endif
using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Implementation.Controller;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
        /// Returns the id of the graph template of this graph.
        /// </summary>
        public ulong GraphTemplateId => this.graphTemplate?.Id ?? 0;

        /// <summary>
        /// Controller used at runtime to define the asset behavior, based on <see cref="graphTemplate"/>.
        /// </summary>
        private GraphController graphController = null;

        /// <summary>
        /// Runtime graph instance controller.
        /// </summary>
        public GraphController Controller => this.graphController;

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

        private async void OnServerStart()
        {
            Intraverse.GraphEditor.Common.GraphEditor.IsLoading = true;

            try
            {
                var editor = Intraverse.GraphEditor.Common.GraphEditor.controller as GraphEditorController;

                Graph copy = editor.CreateFromTemplate(this.graphTemplate);
                copy.Name += $" ({(this.collection as AbstractAsset).Label})";
                this.graphController = new GraphController(copy, editor, editor, new ConsoleLogger())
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
                        this.graphController.VariableChanged(false, varId, ObjectSerializer.Deserialize(var.Type, varData));
                }

                this.updateCoroutine = TwinPlayer.StartCoroutine(UpdateCoroutine());
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }

            await Task.Yield();

            Intraverse.GraphEditor.Common.GraphEditor.IsLoading = false;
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
                this.graphController?.NotifyUpdateEvent();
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

        public override async void ReceiveMessage(AbstractComponentMessage message)
        {
            try
            {
                switch (message)
                {
                    case InformationComponentGraph graphInfo:

                        this.valueSetByVariable.Clear();

                        await SetGraph((ulong)graphInfo.graphId);

                        for (int i = 0; i < graphInfo.overriddenVariables.Count; i++)
                        {
                            ulong varId = (ulong)graphInfo.overriddenVariables[i];
                            this.variables[varId].Data = this.valueSetByVariable[varId] = graphInfo.overriddenValues[i];
                        }

                        PlayAPI.OnComponentModified(this);

                        break;
                    case SetVariableValueComponentGraph setVariable:

                        ulong id = setVariable.variableId;

                        string data = setVariable.data;

                        if (this.variables.ContainsKey(id) && this.variables[id].Data != data)
                        {
                            string type = this.variables[id].Type;
#if UNITY_REFERENCES
                            if (IMultiValueField.IsVectorValue(type)) // Handle multi selection
                            {
                                data = GetValueFromMultiSelection(type, id, data);
                            }
#endif
                            this.variables[id].Data = this.valueSetByVariable[id] = data;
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
            catch (Exception e)
            {
                Debug.LogError($"{nameof(ComponentGraph)}.{nameof(ReceiveMessage)} error");
                Debug.LogException(e);
            }
        }

        private string GetValueFromMultiSelection(string type, ulong id, string data)
        {
            object oldValue = ObjectSerializer.Deserialize(type, this.variables[id].Data);
            object newValue = null;

            if (type == typeof(Quaternion).AssemblyQualifiedName) // Special case for Quaternion because in multi selection a Vector3 is returned.
            {
                if (data.Count(d => d == ';') == 2)
                {
                    newValue = ObjectSerializer.Deserialize(typeof(Vector3).AssemblyQualifiedName, data);
#if UNITY_REFERENCES
                    newValue = IMultiValueField.GetVectorValue(typeof(Quaternion), newValue, oldValue);
#endif
                }
                else
                    newValue = ObjectSerializer.Deserialize(type, data);
            }
            else
            {
                newValue = ObjectSerializer.Deserialize(type, data);
#if UNITY_REFERENCES
                newValue = IMultiValueField.GetVectorValue(Type.GetType(type), newValue, oldValue);
#endif
            }

            data = ObjectSerializer.Serialize(newValue);

            return data;
        }

        private async Task SetGraph(ulong id)
        {
            while (TwinPlayer.Instance.IsSceneDiffLoading() || TwinPlayer.Instance.IsSceneLoading())
                await UMI3DAsyncManager.Yield();

            if (id != this.graphTemplate?.Id)
            {
                this.graphTemplate = id == 0 ? null : Intraverse.GraphEditor.Common.GraphEditor.controller.GetGraph(id);
            }

            if (this.graphTemplate is not null)
            {
                OnGraphVariableModified(this.graphTemplate);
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

        public List<GraphVariable> variables = new();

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