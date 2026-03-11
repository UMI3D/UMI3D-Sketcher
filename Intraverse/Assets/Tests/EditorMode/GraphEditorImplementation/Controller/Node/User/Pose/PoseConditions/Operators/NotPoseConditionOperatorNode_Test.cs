using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose.Conditions
{
    [TestFixture, TestOf(typeof(NotPoseConditionOperatorNode))]
    public class NotPoseConditionOperatorNode_Test : AbstractIntraverseNodeTester
    {
        private NotPoseConditionOperatorNode andPoseConditionOperatorNode;

        private GraphAnchor poseConditionInput;

        private GraphAnchor poseConditionCombinationOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.andPoseConditionOperatorNode = new(this.graphControllerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.poseConditionInput = this.andPoseConditionOperatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == NotPoseConditionOperatorNode.POSE_CONDITION_A_ANCHOR_LABEL);

            this.poseConditionCombinationOutput = this.andPoseConditionOperatorNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == NotPoseConditionOperatorNode.POSE_CONDITION_NOT_A_OUTPUT_ANCHOR_LABEL);
            this.wasTriggerOutputCalled = false;
            this.poseConditionCombinationOutput.AddValueOutputListener((value) => { this.wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnValueChanged

        /// <summary>
        /// Given a null pose condition A as input,
        /// when the value is detected,
        /// then the output is a not pose condition with a null inside. (always false)
        /// </summary>
        [Test]
        public void OnValueChanged_NullPoseConditionA()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = null;
            this.poseConditionInput.Value = poseConditionA;

            // WHEN
            TestDelegate action = () => this.poseConditionInput.OnTrigger?.Invoke(this.poseConditionInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            NotPoseCondition poseConditionCombined = (NotPoseCondition)this.poseConditionCombinationOutput.Value;

            Assert.AreEqual(poseConditionA, poseConditionCombined.conditionToNegate);
            Assert.IsNull(poseConditionCombined.conditionToNegate);
        }

        /// <summary>
        /// Given a valid pose condition A  as input,
        /// when the value is detected,
        /// then the output is an NotPoseCondition with A inside.
        /// </summary>
        [Test]
        public void OnValueChanged()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = new Mock<IPoseAnimatorActivationCondition>().Object;
            this.poseConditionInput.Value = poseConditionA;

            // WHEN
            TestDelegate action = () => this.poseConditionInput.OnTrigger?.Invoke(this.poseConditionInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            NotPoseCondition poseConditionCombined = (NotPoseCondition)this.poseConditionCombinationOutput.Value;

            Assert.AreEqual(poseConditionA, poseConditionCombined.conditionToNegate);
        }

        #endregion OnValueChanged
    }
}