using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose.Conditions
{
    [TestFixture, TestOf(typeof(AndPoseConditionOperatorNode))]
    public class AndPoseConditionOperatorNode_Test : AbstractIntraverseNodeTester
    {
        private AndPoseConditionOperatorNode andPoseConditionOperatorNode;

        private GraphAnchor poseConditionAInput;
        private GraphAnchor poseConditionBInput;

        private GraphAnchor poseConditionCombinationOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.andPoseConditionOperatorNode = new(this.graphControllerMock.Object);

            this.graphControllerMock.Setup(x => x.Context).Returns(true);

            this.poseConditionAInput = this.andPoseConditionOperatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == AndPoseConditionOperatorNode.POSE_CONDITION_A_ANCHOR_LABEL);
            this.poseConditionBInput = this.andPoseConditionOperatorNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == AndPoseConditionOperatorNode.POSE_CONDITION_B_ANCHOR_LABEL);

            this.poseConditionCombinationOutput = this.andPoseConditionOperatorNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == AndPoseConditionOperatorNode.POSE_CONDITION_AND_OUTPUT_ANCHOR_LABEL);
            this.wasTriggerOutputCalled = false;
            this.poseConditionCombinationOutput.AddValueOutputListener((value) => { this.wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnValueChanged

        /// <summary>
        /// Given a null pose condition A as input,
        /// when the value is detected,
        /// then the output is pose condition B.
        /// </summary>
        [Test]
        public void OnValueChanged_NullPoseConditionA()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = null;
            this.poseConditionAInput.Value = poseConditionA;

            IPoseAnimatorActivationCondition poseConditionB = new Mock<IPoseAnimatorActivationCondition>().Object;
            this.poseConditionBInput.Value = poseConditionB;

            // WHEN
            TestDelegate action = () => this.poseConditionAInput.OnTrigger?.Invoke(this.poseConditionAInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.AreEqual(poseConditionB, this.poseConditionCombinationOutput.Value);
        }

        /// <summary>
        /// Given a null pose condition B as input,
        /// when the value is detected,
        /// then the output is pose condition A.
        /// </summary>
        [Test]
        public void OnValueChanged_NullPoseConditionB()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = new Mock<IPoseAnimatorActivationCondition>().Object;
            this.poseConditionAInput.Value = poseConditionA;

            IPoseAnimatorActivationCondition poseConditionB = null;
            this.poseConditionBInput.Value = poseConditionB;

            // WHEN
            TestDelegate action = () => this.poseConditionAInput.OnTrigger?.Invoke(this.poseConditionAInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.AreEqual(poseConditionA, this.poseConditionCombinationOutput.Value);
        }

        /// <summary>
        /// Given a null pose conditions A and B as input,
        /// when the value is detected,
        /// then the output is null. (always true)
        /// </summary>
        [Test]
        public void OnValueChanged_NullPoseConditionsBoth()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = null;
            this.poseConditionAInput.Value = poseConditionA;

            IPoseAnimatorActivationCondition poseConditionB = null;
            this.poseConditionBInput.Value = poseConditionB;

            // WHEN
            TestDelegate action = () => this.poseConditionAInput.OnTrigger?.Invoke(this.poseConditionAInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.IsNull(this.poseConditionCombinationOutput.Value);
        }

        /// <summary>
        /// Given a valid pose conditions A and B as input,
        /// when the value is detected,
        /// then the output is an AndPoseCondition with A and B inside.
        /// </summary>
        [Test]
        public void OnValueChanged()
        {
            // GIVEN
            IPoseAnimatorActivationCondition poseConditionA = new Mock<IPoseAnimatorActivationCondition>().Object;
            this.poseConditionAInput.Value = poseConditionA;

            IPoseAnimatorActivationCondition poseConditionB = new Mock<IPoseAnimatorActivationCondition>().Object;
            this.poseConditionBInput.Value = poseConditionB;

            // WHEN
            TestDelegate action = () => this.poseConditionAInput.OnTrigger?.Invoke(this.poseConditionAInput, poseConditionA);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);

            AndPoseCondition poseConditionCombined = (AndPoseCondition)this.poseConditionCombinationOutput.Value;

            Assert.AreEqual(poseConditionA, poseConditionCombined.conditionA);
            Assert.AreEqual(poseConditionB, poseConditionCombined.conditionB);
        }

        #endregion OnValueChanged
    }
}