using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Request/Send Upload Request")]
    public class UploadRequestNode : AbstractUMI3DNodeController
    {
        GraphAnchor usersAnchor, urlAnchor, extensionsAnchor, allowAnchor, headerKeys, headerContents;
        GraphAnchor trigger, completed, failed, uploading, user, status, fileSize, fileName, progress;

        UploadFileToServerRequest tp;

        public UploadRequestNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.interactionColor;
            this.Node.Tooltip = $"{Tooltip()}\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected string Tooltip() => "Send a request to a user to upload a file to the given url";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersAnchor),
                CreateValueInAnchor("Url", typeof(string))
                    .Tooltip("url to upload the file to")
                    .Build(out this.urlAnchor),
                CreateValueInAnchor("extension", typeof(IEnumerable<string>))
                    .Tooltip("list of accepted extensions")
                    .Build(out this.extensionsAnchor),
                CreateValueInAnchor("Allow multiple files", typeof(bool))
                    .Tooltip("Is multiple files selection allowed")
                    .Build(out this.allowAnchor),
                 CreateValueInAnchor("Headers Keys", typeof(IEnumerable<string>))
                    .Tooltip("Is multiple files selection allowed")
                    .Build(out this.headerKeys),
                 CreateValueInAnchor("Headers Contents", typeof(IEnumerable<string>))
                    .Tooltip("Is multiple files selection allowed")
                    .Build(out this.headerContents)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(out this.trigger),
                CreateTriggerOutAnchor("Completed").Build(out this.completed),
                CreateTriggerOutAnchor("Failed").Build(out this.failed),
                CreateTriggerOutAnchor("Uploading").Build(out this.uploading),
                CreateValueOutAnchor("User", typeof(UMI3DUser)).Build(out this.user),
                CreateValueOutAnchor("File Name", typeof(string)).Build(out this.fileName),
                CreateValueOutAnchor("File Size", typeof(int)).Build(out this.fileSize),
                CreateValueOutAnchor("Status", typeof(string)).Build(out this.status),
                CreateValueOutAnchor("Progress", typeof(float)).Build(out this.progress)
            };
        }

        protected IEnumerable<UMI3DUser> GetUsers()
            => this.usersAnchor.TryConvertValue<IEnumerable<UMI3DUser>>()
            ?? UMI3DServer.Instance.UserSetWhenHasJoined();

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context == null)
                return;

            try
            {
                if (this.tp != null)
                {
                    this.tp.OnStatusUpdate -= Tp_OnStatusUpdate;
                }

                string url = this.urlAnchor.TryConvertValue<string>();
                IEnumerable<string> extensions = this.extensionsAnchor.TryConvertValue<IEnumerable<string>>();
                bool allow = this.allowAnchor.TryConvertValue<bool>();
                IEnumerable<UMI3DUser> users = GetUsers();

                IEnumerable<string> keys = this.headerKeys.TryConvertValue<IEnumerable<string>>();
                IEnumerable<string> contents = this.headerContents.TryConvertValue<IEnumerable<string>>();

                if (users is not null)
                {
                    this.tp = new(url, extensions, allow)
                    {
                        users = new HashSet<UMI3DUser>(users)
                    };

                    if (
                        keys != null
                        && contents != null
                        && keys.Count() == contents.Count()
                        && !string.IsNullOrEmpty(keys.FirstOrDefault())
                    )
                        foreach ((string, string) k in keys.Zip(contents, (a, b) => (a, b)))
                            this.tp.headers.TryAdd(k.Item1, k.Item2);

                    this.tp.OnStatusUpdate += this.Tp_OnStatusUpdate;

                    this.TransactionDispatcher.AddIfNotNull(this.tp, true);
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(MicrophoneStateRequest) + "Exception");
                UnityEngine.Debug.LogException(ex);
            }

            this.trigger.TriggerObservers();
        }

        private void Tp_OnStatusUpdate(UMI3DUser user, umi3d.common.FileUploadProgressStatusRequestDto dto)
        {
            this.user.Value = user;
            this.progress.Value = dto.progress;
            this.status.Value = dto.status;
            this.fileName.Value = dto.fileName;
            this.fileSize.Value = dto.fileSize;

            if (!dto.completed)
                this.uploading.TriggerObservers();
            else if (dto.succeeded)
                this.completed.TriggerObservers();
            else
                this.failed.TriggerObservers();

        }
    }
}