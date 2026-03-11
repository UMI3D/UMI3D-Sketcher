using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose.Conditions
{
    [TestFixture, TestOf(typeof(UpdateEnvironmentPoseConditionNode))]
    public class UpdateEnvironmentPoseConditionNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private UpdateEnvironmentPoseConditionNode updateEnvironmentPoseConditionNode;

        private GraphAnchor triggerInput;
        private GraphAnchor environmentPoseConditionInput;
        private GraphAnchor shouldBeValidatedInput;
        private GraphAnchor usersInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();
            updateEnvironmentPoseConditionNode = new(graphControllerMock.Object, loggerMock.Object, umi3dServerMock.Object);

            triggerInput = updateEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            environmentPoseConditionInput = updateEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == UpdateEnvironmentPoseConditionNode.ENVIRONMENT_POSE_CONDITION_ANCHOR_LABEL);
            shouldBeValidatedInput = updateEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == UpdateEnvironmentPoseConditionNode.SHOULD_BE_VALIDATED_ANCHOR_LABEL);
            usersInput = updateEnvironmentPoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == UpdateEnvironmentPoseConditionNode.USERS_ANCHOR_LABEL);

            triggerOutput = updateEnvironmentPoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => {  wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null environment pose condition as input,
        /// when the node is trigged,
        /// then node is skipped, a message is logged and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullEnvironmentPoseCondition()
        {
            // GIVEN
            UMI3DEnvironmentPoseCondition environmentPoseCondition = null;
            environmentPoseConditionInput.Value = environmentPoseCondition;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given a null users as input,
        /// when the node is trigged,
        /// the validation/invalidation is sent to all users and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullUsers([Values(true, false)] bool shouldBeValidatedValue)
        {
            // GIVEN
            UMI3DEnvironmentPoseCondition environmentPoseCondition = new UMI3DEnvironmentPoseCondition(!shouldBeValidatedValue);
            environmentPoseConditionInput.Value = environmentPoseCondition;

            bool shouldBeValidated = shouldBeValidatedValue;
            shouldBeValidatedInput.Value = shouldBeValidated;

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            HashSet<UMI3DUser> allUsersFromServer = new HashSet<UMI3DUser>() { new(), new() };
            umi3dServerMock.Setup(x => x.UserSetWhenHasJoined()).Returns(allUsersFromServer).Verifiable();

            Transaction createdTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { createdTransaction = t; });

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(createdTransaction);
            Assert.IsTrue(createdTransaction.reliable);
            Assert.IsTrue(createdTransaction.ContainsOperation<ValidateEnvironmentPoseCondition>((o) => { return o.shouldBeValidated == shouldBeValidated; }));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.UserSetWhenHasJoined(), Times.AtLeastOnce);
        }

        /// <summary>
        /// Given valid inputs,
        /// when the node is trigged,
        /// the validation of pose is sent to al users and output are called.
        /// </summary>
        [Test]
        public void OnTrigger([Values(true, false)] bool shouldBeValidatedValue)
        {
            // GIVEN
            UMI3DEnvironmentPoseCondition environmentPoseCondition = new UMI3DEnvironmentPoseCondition(!shouldBeValidatedValue);
            environmentPoseConditionInput.Value = environmentPoseCondition;

            bool shouldBeValidated = shouldBeValidatedValue;
            shouldBeValidatedInput.Value = shouldBeValidated;

            IEnumerable<UMI3DUser> users = new HashSet<UMI3DUser>() { new(), new() };
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            Transaction createdTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { createdTransaction = t; });

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(createdTransaction);
            Assert.IsTrue(createdTransaction.reliable);
            Assert.IsTrue(createdTransaction.ContainsOperation<ValidateEnvironmentPoseCondition>((o) =>
            {
                return o.shouldBeValidated == shouldBeValidated;
            }));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        #endregion OnTrigger
    }
}