using DigitalTwinMaker.Connector;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Environment
{
    [NodeLabel("Environment/Set Skybox")]
    public class SetSkyboxNode : AbstractNodeController
    {
        AbstractComponentMessage defaultSettings;

        public SetSkyboxNode(GraphController controller) : base(controller)
        {
            this.defaultSettings = ComponentSkyboxSettings.Instance?.GetInformation();
        }

        protected override void DefineNode() => this.Node.Tooltip = "Set environment skybox.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger).Build(),
                CreateValueInAnchor("Skybox", typeof(ResourceInformation))
                    .Filter(GraphEditorFilter.imageResourceFilter)
                    .ValueInteractable()
                    .Tooltip("Image to use, if null, will remove current skybox.\nUse equirectangular texture.")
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
                ResourceInformation resource = GraphObjectConverter.TryConvert<ResourceInformation>(this.Inputs[1].Value);
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[2].Value);

                UMI3DEnvironment.Instance.skyboxType = umi3d.common.SkyboxType.Equirectangular;
                ComponentSkyboxSettings.Instance.SetSkybox(resource, users);

            }
            catch (Exception ex)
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