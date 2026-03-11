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
    [NodeLabel("Component/Basic Interactions/Set Pivot Angle")]
    public class SetPivotAngleNode : AbstractSetBasicInteractionValueNode<float>
    {
        private CancellationTokenSource cancelToken = null;

        public SetPivotAngleNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Set a pivot component angle.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsSaved;

        protected override string GetSpeedName() => "Speed °/s";

        protected override string GetValueName() => "Angle";

        protected override string GetValueTooltip() => "Target angle in degrees";

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected async override Task PerformOperation(AbstractManipulationComponent component, float targetAngle, float speed)
        {
            if (component is not ComponentManipulationPivot pivot)
                return;

            OnDelete();

            float smoothAngle = pivot.CurrentRealAngle;
            var info = pivot.GetInformation() as InformationManipulationPivotMessage;

            UMI3DAbstractNode node = (pivot.GetCollection() as AbstractAsset).object3D;

            //Start interpolating
            Transaction transaction = TransactionHelper.Create(true);

            if (this.IsAnimated)
            {
                transaction.AddIfNotNull(new StartInterpolationProperty()
                {
                    users = UMI3DServer.Instance.UserSet(),
                    entityId = node.objectRotation.entityId,
                    property = node.objectRotation.propertyId,
                    startValue = node.objectRotation.GetValue().Dto()
                });

                TransactionHelper.Dispatch(transaction);

                this.cancelToken = new();
            }

            int delay = (int)(ANIMATION_FRAME_RATE * 1000);

            while (Mathf.Abs(pivot.CurrentRealAngle - targetAngle) > 0.2f && this.IsAnimated)
            {
                smoothAngle = Mathf.MoveTowards(smoothAngle, targetAngle, speed * ANIMATION_FRAME_RATE);
                smoothAngle = Mathf.Clamp(smoothAngle, info.angularRange.X, info.angularRange.Y);

                pivot.SetCurrentAngle(smoothAngle, false);

                try
                {
                    await Task.Delay(delay, this.cancelToken.Token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
            }

            pivot.SetCurrentAngle(targetAngle);

            //Stop interpolating

            if (this.IsAnimated)
            {
                transaction = TransactionHelper.Create(true);

                transaction.AddIfNotNull(new StopInterpolationProperty()
                {
                    users = UMI3DServer.Instance.UserSet(),
                    entityId = node.objectRotation.entityId,
                    property = node.objectRotation.propertyId,
                    stopValue = node.objectRotation.GetValue().Dto()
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

        protected override Type GetAssociateComponentType() => typeof(ComponentManipulationPivot);
    }
}

