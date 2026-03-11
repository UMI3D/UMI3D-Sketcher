using DigitalTwinMaker.Connector;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using umi3d.common.collaboration.dto.signaling;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action
{
    [NodeLabel("User/Action/Create User Action")]
    public class CreateUserAction : AbstractNodeController
    {
        GraphAnchor isPrimaryInput, nameInput, descriptionInput, icon2DInput, icon3DInput;
        GraphAnchor flowOutput, actionOutput, actionTriggeredOutput, userOutput;

        static ulong idCount = 1;
        readonly ulong actionId;

        bool actionUpdated = true;
        UserActionDto userActionDto;

        public CreateUserAction(IGraphController controller) : base(controller)
        {
            this.actionId = idCount++;

            if (UMI3DCollaborationServer.Exists && UMI3DCollaborationServer.Instance != null)
                UMI3DCollaborationServer.Collaboration.OnActionClicked += Collaboration_OnActionClicked;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.userColor;
            this.Node.Tooltip = $"Create a contextual user action\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Build(),
                CreateValueInAnchor("Is Primary", typeof(bool))
                    .Tooltip("Should the Action be highlighted")
                    .ValueInteractable()
                    .OnTrigger(OnValueChange)
                    .Build(out this.isPrimaryInput),
                CreateValueInAnchor("Name", typeof(string))
                    .Tooltip("Name of the Action")
                    .ValueInteractable()
                    .OnTrigger(OnValueChange)
                    .Build(out this.nameInput),
                CreateValueInAnchor("Description", typeof(string))
                    .Tooltip("Description of the Action")
                    .ValueInteractable()
                    .OnTrigger(OnValueChange)
                    .Build(out this.descriptionInput),
                CreateValueInAnchor("Icon 2D", typeof(ResourceInformation))
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .Tooltip("2D icon to display")
                    .ValueInteractable()
                    .OnTrigger(OnValueChange)
                    .Build(out this.icon2DInput),
                CreateValueInAnchor("Icon 3D", typeof(ResourceInformation))
                    .Filter(GraphEditorFilter.objectResourceFilter)
                    .Tooltip("3D icon to display")
                    .ValueInteractable()
                    .OnTrigger(OnValueChange)
                    .Build(out this.icon3DInput),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(out this.flowOutput),
                CreateValueOutAnchor("Action", typeof(UserActionDto)).Build(out this.actionOutput),
                CreateTriggerOutAnchor("Action triggered").Separator().Build(out this.actionTriggeredOutput),
                CreateValueOutAnchor("User", typeof(IEnumerable<UMI3DUser>)).Build(out this.userOutput)
            };
        }

        private void OnValueChange(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            this.actionUpdated = true;
        }

        private async void OnTrigger(GraphAnchor anchor, object value)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            if (this.GraphController.Context == null)
                return;

            try
            {
                if (this.actionUpdated)
                {
                    this.userActionDto = await CreateAction();
                    this.actionOutput.Value = this.userActionDto;
                }

                this.actionUpdated = false;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.flowOutput.TriggerObservers();
        }

        async Task<UserActionDto> CreateAction()
        {
            UnityEngine.Debug.Log(this.actionId);

            ResourceInformation icon2D = GraphObjectConverter.TryConvert<ResourceInformation>(this.icon2DInput.Value);
            ResourceInformation icon3D = GraphObjectConverter.TryConvert<ResourceInformation>(this.icon3DInput.Value);

            umi3d.common.ResourceDto icon2DDto = null;
            if (icon2D != null)
                icon2DDto = (await icon2D.ToResourceAsync()).ToDto();

            umi3d.common.ResourceDto icon3DDto = null;
            if (icon3D != null)
                icon3DDto = (await icon3D.ToResourceAsync()).ToDto();

            return new()
            {
                id = this.actionId,
                isPrimary = GraphObjectConverter.TryConvert<bool>(this.isPrimaryInput.Value),
                name = GraphObjectConverter.TryConvert<string>(this.nameInput.Value),
                description = GraphObjectConverter.TryConvert<string>(this.descriptionInput.Value),
                icon2D = icon2DDto,
                icon3D = icon3DDto,
            };
        }

        private void Collaboration_OnActionClicked(UMI3DCollaborationUser user, ulong actionId)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning)
                return;

            if (this.GraphController.Context == null)
                return;

            if (this.actionId == actionId)
            {
                this.userOutput.Value = user;
                this.actionTriggeredOutput.TriggerObservers();
            }
        }

        public override void OnDelete()
        {
            base.OnDelete();
            UMI3DCollaborationServer.Collaboration.OnActionClicked -= Collaboration_OnActionClicked;
        }
    }
}
