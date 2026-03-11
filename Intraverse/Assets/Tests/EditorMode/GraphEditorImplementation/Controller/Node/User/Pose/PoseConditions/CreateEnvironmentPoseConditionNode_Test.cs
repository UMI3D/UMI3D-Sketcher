using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using NUnit.Framework;
using System.Linq;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose.Conditions
{
    [TestFixture, TestOf(typeof(CreateEnvironmentPoseConditionNode))]
    public class CreateEnvironmentPoseConditionNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private CreateEnvironmentPoseConditionNode createEnvironmentPoseConditionNode;

        private GraphAnchor triggerInput;

        private GraphAnchor isValidatedInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        private GraphAnchor poseConditionOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            createEnvironmentPoseConditionNode = new(graphControllerMock.Object);

            triggerInput = createEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            isValidatedInput = createEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateEnvironmentPoseConditionNode.IS_VALIDATED_ANCHOR_LABEL);

            triggerOutput = createEnvironmentPoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });

            poseConditionOutput = createEnvironmentPoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == CreateEnvironmentPoseConditionNode.POSE_CONDITION_OUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given that the condition is set as validated,
        /// when the node is trigged,
        /// then an <see cref="UMI3DEnvironmentPoseCondition"/> is created, put as an output and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_IsValidated()
        {
            // GIVEN
            bool isValidated = true;
            isValidatedInput.Value = isValidated;

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(poseConditionOutput.Value);

            UMI3DEnvironmentPoseCondition environmentPoseCondition = (UMI3DEnvironmentPoseCondition)poseConditionOutput.Value;
            Assert.IsNotNull(environmentPoseCondition);
        }

        /// <summary>
        /// Given that the condition is set as is not validated,
        /// when the node is trigged,
        /// then an <see cref="UMI3DEnvironmentPoseCondition"/> is created, put as an output and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_IsNotValidated()
        {
            // GIVEN
            bool isValidated = false;
            isValidatedInput.Value = isValidated;

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(poseConditionOutput.Value);

            UMI3DEnvironmentPoseCondition environmentPoseCondition = (UMI3DEnvironmentPoseCondition)poseConditionOutput.Value;
            Assert.IsNotNull(environmentPoseCondition);
        }

        #endregion OnTrigger
    }
}