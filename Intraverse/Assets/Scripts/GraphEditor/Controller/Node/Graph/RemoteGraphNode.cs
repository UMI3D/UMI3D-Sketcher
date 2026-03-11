using Intraverse.Common.Serialization;
using Intraverse.Common.Services;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeLabel("Graph/Remote"), NodeFilters(NodeFilters.CORE)]
    [DebugNode]
    [NodeDocumentation("Input variables of the selected template are displayed as node inputs.\nOutput variables of the selected template are displayed as node outputs.")]
    public class RemoteGraphNode : AbstractNodeController
    {
        public const string DEFAULT_GRAPH_NAME = "Remote Graph";

        public const string TRIGGER_IMPUT_ANCHOR_LABEL = "Trigger";
        public const string GRAPH_DESCRIPTION_IMPUT_ANCHOR_LABEL = "Graph Description";
        public const string COMPLETED_OUTPUT_ANCHOR_LABEL = "Completed";
        public const string ERROR_OUTPUT_ANCHOR_LABEL = "Error";
        public const string ERROR_MESSAGE_OUTPUT_ANCHOR_LABEL = "Error Message";

        private const int DEFAULT_NB_INPUTS = 2;

        #region Fields

        private ProceduralAnchorGenerator<ulong> inputGenerator;
        private ProceduralAnchorGenerator<ulong> outputGenerator;

        public Dictionary<ulong, GraphAnchor> MapsVariableOutputId => this.outputGenerator.MapsVariableId;
        public Dictionary<ulong, GraphAnchor> MapsVariableInputId => this.inputGenerator.MapsVariableId;

        private GraphAnchor descriptionInput, send, completed, error, errorMessage;

        private RemoteGraphDescription description;

        private readonly IRemoteGraphRunner remoteGraphRunner;

        #endregion

        #region Methods

        public RemoteGraphNode(IGraphController controller) : base(controller)
        {
            this.remoteGraphRunner = this.ServiceProvider.GetService(typeof(IRemoteGraphRunner)) as IRemoteGraphRunner;
        }

        /// <inheritdoc/>
        protected override void DefineNode()
        {
            this.Node.Name = DEFAULT_GRAPH_NAME;
            this.Node.Color = GraphEditorColor.graphColor;
            this.Node.Tooltip = "Create an instance of a graph template.";
        }

        /// <inheritdoc/>
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor(TRIGGER_IMPUT_ANCHOR_LABEL)
                    .OnTrigger(Send)
                    .Build(out this.send),
                CreateValueInAnchor(GRAPH_DESCRIPTION_IMPUT_ANCHOR_LABEL,typeof(RemoteGraphDescription))
                    .OnTrigger(SetGraphDescription)
                    .Separator()
                    .Hidden()
                    .Build(out this.descriptionInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor(COMPLETED_OUTPUT_ANCHOR_LABEL)
                    .Build(out this.completed),
                CreateTriggerOutAnchor(ERROR_OUTPUT_ANCHOR_LABEL)
                    .Separator()
                    .Build(out this.error),
                CreateValueOutAnchor(ERROR_MESSAGE_OUTPUT_ANCHOR_LABEL,typeof(string))
                    .DefaultValue("")
                    .Build(out this.errorMessage),
            };

            this.inputGenerator = CreateInputGenerator<ulong>();
            this.outputGenerator = CreateOutputGenerator<ulong>();
        }

        /// <summary>
        /// Sends the specified <see cref="GraphAnchor"/> and associated data to the remote graph runner service for execution.
        /// </summary>
        /// <remarks>This method asynchronously executes a remote graph using the provided anchor and
        /// collects any file inputs required for execution. If the remote execution fails, an error message is set and
        /// error observers are triggered. This method is intended for internal use and should not be called directly
        /// from user code.</remarks>
        /// <param name="anchor">The <see cref="GraphAnchor"/> representing the entry point or context for the graph execution. Cannot be
        /// <c>null</c>.</param>
        /// <param name="arg2">An additional argument for the operation. The expected type and usage depend on the implementation context.</param>
        private async void Send(GraphAnchor anchor, object arg2)
        {

            List<(string, IFile)> files = new();

            RemoteGraphData data = new()
            {
                Id = this.description.id,
                Inputs = this.MapsVariableInputId
                    .Select(Map)
                    .ToList()
            };

            try
            {
                OnResponse(await this.remoteGraphRunner.ExecuteGraph(data, files));
            }
            catch (Exception ex)
            {
                this.errorMessage.Value = "Impossible to execute remote graph";
                this.GraphController.Logger.LogError("Impossible to execute remote graph.");
                this.GraphController.Logger.LogException(ex);
                this.error.TriggerObservers();
            }

            /// Convert input key pair to RemoteVariableData, and collect files.
            /// When the value is a file, generate a file key and add the file to the files list.
            RemoteVariableData Map(KeyValuePair<ulong, GraphAnchor> kp)
            {
                string value;
                if (kp.Value.Value is IFile file)
                {
                    value = GenerateFileKey(kp.Key);
                    files.Add((value, file));
                }
                else
                {
                    value = kp.Value.SerializedValue;
                }

                return new RemoteVariableData()
                {
                    id = kp.Key.ToString(),
                    value = value
                };

                static string GenerateFileKey(ulong id) => $"file_{id}";
            }
        }

        private void OnResponse(RemoteGraphAnswer answer)
        {
            if (answer is null)
            {
                this.errorMessage.Value = "Content is null";
                this.error.TriggerObservers();
                return;
            }

            int skip = 3; // ignore default output;
            if (answer.Output.Count != this.Outputs.Count - skip)
            {
                this.errorMessage.Value = "answer pattern do not match";
                this.error.TriggerObservers();
                return;
            }

            foreach (RemoteVariableData output in answer.Output)
            {
                if (!ulong.TryParse(output.id, out ulong id))
                {
                    this.GraphController.Logger.LogError($"[{nameof(RemoteGraphNode)}] Error while getting remote data, impossible to convert {output.id} to an ulong id.");
                    continue;
                }

                if (this.MapsVariableOutputId.TryGetValue(id, out GraphAnchor anchor))
                {
                    anchor.Value = ObjectSerializer.Deserialize(anchor.Type, output.value);
                }
                else
                {
                    // The trigger output from the remote graph hasn't a corresponding output anchor
                }
            }

            this.completed.TriggerObservers();
        }

        /// <inheritdoc/>
        public override void OnDelete()
        {
            base.OnDelete();

            this.MapsVariableOutputId.Clear();

            DeleteInstance();
        }

        /// <summary>
        /// Call when graph input is set
        /// </summary>
        /// <param name="anchor"></param>
        /// <param name="arg2"></param>
        private void SetGraphDescription(GraphAnchor anchor, object arg2)
        {
            RemoteGraphDescription newDescription = GraphObjectConverter.TryConvert<RemoteGraphDescription>(arg2);
            anchor.Value = newDescription;

            if (newDescription == null)
                this.Node.Color = GraphEditorColor.errorColor;
            else
                this.Node.Color = GraphEditorColor.graphColor;

            UpdateTemplate();
        }

        /// <summary>
        /// Delete old sub graph instance
        /// Create new sub graph instance
        /// Update input and output
        /// </summary>
        private void UpdateTemplate()
        {
            RemoteGraphDescription newDescription = this.descriptionInput.TryConvertValue<RemoteGraphDescription>();

            if (this.description != newDescription)
            {
                DeleteInstance();
                this.description = newDescription;
                CreateInstance();
            }

            ForceUpdateTemplate(this.description);
        }

        private void ForceUpdateTemplate(RemoteGraphDescription graph)
        {
            List<AnchorDescription<ulong>> inputs = (graph?.inputs ?? new())
                .Select(variable => new AnchorDescription<ulong>()
                {
                    id = variable.id,
                    type = Type.GetType(variable.type),
                    name = variable.name,
                }).ToList();

            List<AnchorDescription<ulong>> outputs = (graph?.outputs ?? new())
                .Select(variable => new AnchorDescription<ulong>()
                {
                    id = variable.id,
                    type = Type.GetType(variable.type),
                    name = variable.name,
                }).ToList();

            this.inputGenerator.Update(inputs);
            this.outputGenerator.Update(outputs);

            for (int i = DEFAULT_NB_INPUTS; i < this.InternalInputs.Count; i++)
            {
                this.InternalInputs[i].ValueInteractable = true;
            }

            NotifyViewSetEntity(this.Node);
        }

        /// <summary>
        /// Instantiate a graph template and change the node name.
        /// </summary>
        private void CreateInstance()
        {
            if (this.description == null
                || this.description.name == null
                || this.description.inputs == null
                || this.description.outputs == null
                || this.GraphController?.Graph?.Id == null)
                return;

            this.Node.Name = this.description.name;
        }

        /// <summary>
        /// Delete a graph template instance
        /// </summary>
        private void DeleteInstance()
        {
            this.Node.Name = DEFAULT_GRAPH_NAME;
            this.description = null;
        }

        public override void SetData(string data) => base.SetData(data);

        #endregion
    }
}