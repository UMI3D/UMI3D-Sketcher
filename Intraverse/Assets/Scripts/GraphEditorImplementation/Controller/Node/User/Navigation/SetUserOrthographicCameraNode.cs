using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.core;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation
{
    [NodeLabel("User/Navigation/Set User Orthographic Camera")]
    public class SetUserOrthographicCameraNode : AbstractNodeController
    {
        private ITransactionDispatcher transactionDispatcher;
        private IUMI3DServer iUMI3DServer;

        public const float DEFAULT_NEARPLANE = 0.3f;
        public const float DEFAULT_FARPLANE = 10000;
        public const float DEFAULT_SIZE = 10;

        public SetUserOrthographicCameraNode(GraphController controller) : base(controller) { }

        public SetUserOrthographicCameraNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server) : base(controller)
        {
            this.transactionDispatcher = dispatcher;
            this.iUMI3DServer = server;
        }

        public override void OnDelete()
        {
            base.OnDelete();
        }
        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.objectColor;
            this.Node.Tooltip = "";
        }
        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(ChangePerspective)
                    .Build(),
                CreateValueInAnchor("User", typeof(UMI3DUser))
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Orthographic Camera Size", typeof(float))
                    .DefaultValue(DEFAULT_SIZE)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Camera Near Planes", typeof(float))
                    .DefaultValue(DEFAULT_NEARPLANE)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Camera Far Planes", typeof(float))
                    .DefaultValue(DEFAULT_FARPLANE)
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        public void ChangePerspective(GraphAnchor anchor, object value)
        {
            UMI3DUser user = this.Inputs[1].TryConvertValue<UMI3DUser>();
            if (user == null)
            {
                this.Outputs[0].TriggerObservers();
                return;
            }

            float Size = this.Inputs[2].TryConvertValue<float>();
            float nearPlanes = this.Inputs[3].TryConvertValue<float>();
            float farPlanes = this.Inputs[4].TryConvertValue<float>();
            Transaction trans = new() { reliable = true };
            OrthographicCameraProperties Orthographic = new(Size, nearPlanes, farPlanes, new Vector3(0, 0, -50));
            Orthographic.users = new HashSet<UMI3DUser> { user };
            trans.AddIfNotNull(Orthographic);
            if (trans.Count() != 0) { trans.Dispatch(); }

            ;
            this.Outputs[0].TriggerObservers();
        }
    }
}