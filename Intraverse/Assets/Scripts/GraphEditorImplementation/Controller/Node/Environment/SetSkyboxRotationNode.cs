using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Environment
{
    [NodeLabel("Environment/Set Skybox Rotation")]
    public class SetSkyboxRotationNode : AbstractNodeController
    {
        AbstractComponentMessage defaultSettings;

        public SetSkyboxRotationNode(GraphController controller) : base(controller)
        {
            this.defaultSettings = ComponentSkyboxSettings.Instance?.GetInformation();
        }

        protected override void DefineNode() => this.Node.Tooltip = "Set skybox rotation.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger).Build(),
                CreateValueInAnchor("Rotation", typeof(int))
                    .Tooltip("Rotation angle in degrees")
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            try
            {
                int rotation = GraphObjectConverter.TryConvert<int>(this.Inputs[1].Value);
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);

                Transaction transaction = TransactionHelper.Create(true);

                if (users is null)
                {
                    transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectSkyboxRotation.SetValue(rotation));
                    transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectSkyboxRotation.Sync());
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        transaction.AddIfNotNull(UMI3DEnvironment.Instance.objectSkyboxRotation.SetValue(user, rotation));
                }

                TransactionHelper.Dispatch(transaction);
            } catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.GraphController.Context is not null)
                ComponentSkyboxSettings.Instance.ReceiveMessage(this.defaultSettings);
        }
    }
}