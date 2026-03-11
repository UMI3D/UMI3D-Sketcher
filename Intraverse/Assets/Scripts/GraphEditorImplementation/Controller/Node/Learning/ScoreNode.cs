using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Learning
{
    [NodeLabel("Learning/Score")]
    public class ScoreNode : AbstractNodeController
    {
        public ScoreNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Add a score for users.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\nOnly works when deployed on portal.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Score)
                    .Build(),
                CreateValueInAnchor("Score", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        private void Score(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            int score = this.Inputs[1].TryConvertValue<int>();
            IEnumerable<UMI3DUser> users = this.Inputs[2].TryConvertValue<IEnumerable<UMI3DUser>>() ?? UMI3DServer.Instance.UserSetWhenHasJoined();

            foreach (UMI3DUser user in users)
            {
                if (user is UMI3DCollaborationAbstractContentUser u)
                    DTMWorldController.ScoreUser(u, score);
            }
        }
    }
}

