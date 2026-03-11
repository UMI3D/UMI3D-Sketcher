using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Intraverse.GraphEditor.TestUtils;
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

            this.createEnvironmentPoseConditionNode = new(this.graphControllerMock.Object);

            this.triggerInput = this.createEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            this.isValidatedInput = this.createEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateEnvironmentPoseConditionNode.IS_VALIDATED_ANCHOR_LABEL);

            this.triggerOutput = this.createEnvironmentPoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            this.wasTriggerOutputCalled = false;
            this.triggerOutput.AddTriggerOutputListener(() => { this.wasTriggerOutputCalled = true; });

            this.poseConditionOutput = this.createEnvironmentPoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == CreateEnvironmentPoseConditionNode.POSE_CONDITION_OUT_ANCHOR_LABEL);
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
            this.isValidatedInput.Value = isValidated;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.IsNotNull(this.poseConditionOutput.Value);

            UMI3DEnvironmentPoseCondition environmentPoseCondition = (UMI3DEnvironmentPoseCondition)this.poseConditionOutput.Value;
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
            this.isValidatedInput.Value = isValidated;

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.IsNotNull(this.poseConditionOutput.Value);

            UMI3DEnvironmentPoseCondition environmentPoseCondition = (UMI3DEnvironmentPoseCondition)this.poseConditionOutput.Value;
            Assert.IsNotNull(environmentPoseCondition);
        }

        #endregion OnTrigger
    }
}