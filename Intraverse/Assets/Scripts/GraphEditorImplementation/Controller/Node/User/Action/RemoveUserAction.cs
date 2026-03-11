using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.collaboration.dto.signaling;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Remove User Action")]
    public class RemoveUserAction : AbstractUMI3DNodeController
    {
        GraphAnchor usersInput, actionInput;
        GraphAnchor flowOutput;

        UserActionDto userActionDto;

        public RemoveUserAction(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {

        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = $"Remove a contextual user action\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInput),
                CreateValueInAnchor("Action", typeof(UserActionDto))
                    .Tooltip("Contextual User action to remove")
                    .Build(out this.actionInput)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(out this.flowOutput)
            };
        }

        private void OnTrigger(GraphAnchor anchor, object value)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            if (this.GraphController.Context == null)
                return;

            try
            {
                List<UMI3DUser> users = (GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.usersInput.Value).ToList() ?? new List<UMI3DUser>());

                this.userActionDto = GraphObjectConverter.TryConvert<UserActionDto>(this.actionInput.Value);

                foreach (UMI3DUser _user in users)
                    if (_user is UMI3DCollaborationUser user)
                    {
                        int index = user.userActions.GetValue().FindIndex(v => v.id == this.userActionDto.id);
                        UnityEngine.Debug.Log($"index {index}");
                        if (index != -1)
                            this.TransactionDispatcher.AddIfNotNull(user.userActions.RemoveAt(index), true);

                    }

                ;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.flowOutput.TriggerObservers();
        }
    }
}
