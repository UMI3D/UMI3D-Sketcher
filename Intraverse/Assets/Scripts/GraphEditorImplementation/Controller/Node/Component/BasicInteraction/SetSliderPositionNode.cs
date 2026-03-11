using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using System;
using System.Threading;
using System.Threading.Tasks;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component.BasicInteraction
{
    [NodeLabel("Component/Basic Interactions/Set Slider Position")]
    public class SetSliderPositionNode : AbstractSetBasicInteractionValueNode<float>
    {
        private CancellationTokenSource cancelToken = null;

        public SetSliderPositionNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Set a slider component position.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsSaved;

        protected override string GetSpeedName() => "Speed m/s";

        protected override string GetValueName() => "Position";

        protected override string GetValueTooltip() => "Target position";

        protected override Type GetAssociateComponentType() => typeof(ComponentManipulationSlider);

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected async override Task PerformOperation(AbstractManipulationComponent component, float targetPosition, float speed)
        {
            if (component is not ComponentManipulationSlider slider)
                return;

            OnDelete();

            float smoothPos = slider.CurrentRealPosition;
            var info = slider.GetInformation() as InformationManipulationSliderMessage;

            UMI3DAbstractNode node = (slider.GetCollection() as AbstractAsset).object3D;

            //Start interpolating
            Transaction transaction = TransactionHelper.Create(true);

            if (this.IsAnimated)
            {
                transaction.AddIfNotNull(new StartInterpolationProperty()
                {
                    users = UMI3DServer.Instance.UserSet(),
                    entityId = node.objectPosition.entityId,
                    property = node.objectPosition.propertyId,
                    startValue = node.objectPosition.GetValue().Dto()
                });

                TransactionHelper.Dispatch(transaction);

                this.cancelToken = new();
            }

            int delay = (int)(ANIMATION_FRAME_RATE * 1000);

            while (Mathf.Abs(slider.CurrentRealPosition - targetPosition) > 0.2f && this.IsAnimated)
            {
                smoothPos = Mathf.MoveTowards(smoothPos, targetPosition, speed * ANIMATION_FRAME_RATE);
                smoothPos = Mathf.Clamp(smoothPos, info.distanceRange.X, info.distanceRange.Y);

                slider.SetInitialPosition(smoothPos, false);

                try
                {
                    await Task.Delay(delay, this.cancelToken.Token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }

            slider.SetInitialPosition(targetPosition, false);

            //Stop interpolating

            if (this.IsAnimated)
            {
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(new StopInterpolationProperty()
                {
                    users = UMI3DServer.Instance.UserSet(),
                    entityId = node.objectPosition.entityId,
                    property = node.objectPosition.propertyId,
                    stopValue = node.objectPosition.GetValue().Dto()
                });

                TransactionHelper.Dispatch(transaction);
            }

            this.cancelToken = null;
        }

        public override void OnDelete()
        {
            if (this.cancelToken is not null)
            {
                this.cancelToken.Cancel();
                this.cancelToken = null;
            }
        }
    }
}

