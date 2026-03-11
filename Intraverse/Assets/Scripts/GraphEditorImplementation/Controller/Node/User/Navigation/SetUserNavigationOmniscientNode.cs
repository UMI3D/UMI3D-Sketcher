using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.core;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation
{
    [NodeLabel("User/Navigation/Set User Navigation Omniscient")]
    public class SetUserNavigationOmniscientNode : AbstractNodeController
    {
        private ITransactionDispatcher transactionDispatcher;
        private IUMI3DServer iUMI3DServer;

        public const float DEFAULT_NEARPLANE = 3;
        public const float DEFAULT_FARPLANE = 10000;
        public const float DEFAULT_FOV = 50;
        public const float DEFAULT_CAMERAANGLEX = 0;
        public const float DEFAULT_CAMERAANGLEY = 90;
        public const float DEFAULT_DISTANCE = 10;
        public const float DEFAULT_FLYINGSPEED = 25;
        public const float DEFAULT_ZOOMLIMITX = 15;
        public const float DEFAULT_ZOOMLIMITY = 110;
        public const float DEFAULT_ZOOMSPEED = 25;

        public const float DISTANCE_GROUND = 2.5f;

        public const string YOUAREHERE_TOOLTIP = "This 3D Object will be place at the player position before switching to Omniscient navigation, " +
                    "to indicate where the player was and where he will be teleport after switching back to Immersive Navigation. " +
                    "You must pin the same Object as the node 'Set User Navigation Immersive'";

        public SetUserNavigationOmniscientNode(GraphController controller) : base(controller) { }

        public SetUserNavigationOmniscientNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server) : base(controller)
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
                    .OnTrigger(SetOmniscientView)
                    .Build(),
                CreateValueInAnchor("User", typeof(UMI3DUser)) //1
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Near Plane", typeof(float)) //2
                    .DefaultValue(DEFAULT_NEARPLANE)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Far Plane", typeof(float)) //3
                    .DefaultValue(DEFAULT_FARPLANE)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Field of View", typeof(float)) //4
                    .DefaultValue(DEFAULT_FOV)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Camera Angle", typeof(Vector2)) //5
                    .DefaultValue(new Vector2(DEFAULT_CAMERAANGLEX,DEFAULT_CAMERAANGLEY))
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Distance", typeof(float)) //6
                    .DefaultValue(DEFAULT_DISTANCE)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Flying Speed", typeof(float)) //7
                    .DefaultValue(DEFAULT_FLYINGSPEED)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Zoom Limit", typeof(Vector2)) //8
                    .DefaultValue(new Vector2(DEFAULT_ZOOMLIMITX,DEFAULT_ZOOMLIMITY))
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Zoom Speed", typeof(float)) //9
                    .DefaultValue(DEFAULT_ZOOMSPEED)
                    .ValueInteractable()
                    .Build(),
               CreateValueInAnchor("Pin YouAreHere", typeof(AbstractAsset)) //10
                    .Tooltip(YOUAREHERE_TOOLTIP)
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("User Position", typeof(Vector3)) //11
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build()
            };
        }

        public void SetOmniscientView(GraphAnchor anchor, object value)
        {
            UMI3DUser user = this.Inputs[1].TryConvertValue<UMI3DUser>();
            if (user == null || user.navigationMode == umi3d.common.NavigationMode.Omniscient)
            {
                this.Outputs[0].TriggerObservers();
                return;
            }

            //DTO
            OmniscientViewPropertiesDto dto = new(
                new Vector3(0, 0, 0), //position
                this.Inputs[2].TryConvertValue<float>(),   //nearPlane
                this.Inputs[3].TryConvertValue<float>(),   //farPlane
                this.Inputs[4].TryConvertValue<float>(),   //FOV
                this.Inputs[5].TryConvertValue<Vector2>(), //CameraAngle
                this.Inputs[6].TryConvertValue<float>(),   //Distance
                this.Inputs[7].TryConvertValue<float>(),   //FlyingSpeed
                this.Inputs[8].TryConvertValue<Vector2>(), //ZoomLimit
                this.Inputs[9].TryConvertValue<float>()   //ZoomSpeed
                );

            //Navigation
            user.navigationMode = umi3d.common.NavigationMode.Omniscient;

            //transaction
            Transaction trans = new() { reliable = true };
            dto.users = new HashSet<UMI3DUser> { user };
            trans.AddIfNotNull(dto);

            //YouAreHere
            AbstractAsset _youAreHere = this.Inputs[10].TryConvertValue<AbstractAsset>();
            if (_youAreHere != null)
            {
                Vector3 playerPos = this.Inputs[11].TryConvertValue<Vector3>();
                playerPos.y = playerPos.y + DISTANCE_GROUND;
                trans.AddIfNotNull(_youAreHere.object3D.objectActive.SetValue(user, true));
                trans.AddIfNotNull(_youAreHere.object3D.objectPosition.SetValue(user, playerPos));
            }

            if (trans.Count() != 0) { trans.Dispatch(); }

            this.Outputs[0].TriggerObservers();
        }
    }
}