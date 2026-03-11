using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Constraints;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Constraints
{
    [TestFixture, TestOf(typeof(ConstrainBoneNode))]
    public class ConstrainBoneNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private ConstrainBoneNode constrainBoneNode;

        private GraphAnchor triggerApplyInput;
        private GraphAnchor triggerRemoveInput;
        private GraphAnchor constraintInput;
        private GraphAnchor usersInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            constrainBoneNode = new(graphControllerMock.Object, loggerMock.Object, umi3dServerMock.Object);

            triggerApplyInput = constrainBoneNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ConstrainBoneNode.APPLY_CONSTRAINT_ANCHOR_LABEL);
            triggerRemoveInput = constrainBoneNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == ConstrainBoneNode.REMOVE_CONSTRAINT_ANCHOR_LABEL);

            constraintInput = constrainBoneNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ConstrainBoneNode.CONSTRAINT_ANCHOR_LABEL);
            usersInput = constrainBoneNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == ConstrainBoneNode.USERS_ANCHOR_LABEL);

            triggerOutput = constrainBoneNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null constraint,
        /// When any trigger is triggered,
        /// Then no node logic should be executed, a log should be displayed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_NullConstraint([Values(true, false)] bool shouldApply)
        {
            // GIVEN
            UMI3DNodeBoneConstraint constraint = null;
            constraintInput.Value = constraint;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                GraphAnchor trigger = shouldApply ? triggerApplyInput : triggerRemoveInput;
                trigger.OnTrigger?.Invoke(trigger, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.IsAny<Transaction>()), Times.Never);
        }

        /// <summary>
        /// Given null users,
        /// When a trigger apply is triggered,
        /// Then the change of application should be performed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_Apply_NullUsers()
        {
            // setup
            UMI3DEnvironment environmentNodeMock = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // need an environment to exist to have a transaction for all users

            // GIVEN
            UMI3DNodeBoneConstraint constraint = new GameObject("Node mock").AddComponent<UMI3DNodeBoneConstraint>();
            constraintInput.Value = constraint;
            constraint.Init();
            constraint.ShouldBeApplied.SetValue(false);

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();
            Transaction dispatchedTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { dispatchedTransaction = t; }).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerApplyInput.OnTrigger?.Invoke(triggerApplyInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(dispatchedTransaction);
            Assert.IsTrue(dispatchedTransaction.ContainsOperation<SetEntityProperty>(op => op.property == UMI3DPropertyKeys.TrackingConstraintIsApplied
                                                                                                                    && (bool)op.value == true));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.IsAny<Transaction>()), Times.Once);

            // teardown
            UnityEngine.Object.DestroyImmediate(environmentNodeMock);
            UnityEngine.Object.DestroyImmediate(constraint);
        }

        /// <summary>
        /// Given null users,
        /// When a trigger remove is triggered,
        /// Then the change of application should be performed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_Remove_NullUsers()
        {
            // setup
            UMI3DEnvironment environmentNodeMock = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // need an environment to exist to have a transaction for all users

            // GIVEN
            UMI3DNodeBoneConstraint constraint = new GameObject("Node mock").AddComponent<UMI3DNodeBoneConstraint>();
            constraintInput.Value = constraint;
            constraint.Init();
            constraint.ShouldBeApplied.SetValue(true);

            IEnumerable<UMI3DUser> users = null;
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();
            Transaction dispatchedTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { dispatchedTransaction = t; }).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerRemoveInput.OnTrigger?.Invoke(triggerRemoveInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(dispatchedTransaction);
            Assert.IsTrue(dispatchedTransaction.ContainsOperation<SetEntityProperty>(op => op.property == UMI3DPropertyKeys.TrackingConstraintIsApplied
                                                                                                        && (bool)op.value == false));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.IsAny<Transaction>()), Times.Once);

            // teardown
            UnityEngine.Object.DestroyImmediate(environmentNodeMock);
            UnityEngine.Object.DestroyImmediate(constraint);
        }

        /// <summary>
        /// Given valid inputs,
        /// When a trigger remove is triggered,
        /// Then the change of application should be performed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_Remove()
        {
            // GIVEN
            UMI3DNodeBoneConstraint constraint = new GameObject("Node mock").AddComponent<UMI3DNodeBoneConstraint>();
            constraintInput.Value = constraint;
            constraint.Init();
            constraint.ShouldBeApplied.SetValue(true);

            IEnumerable<UMI3DUser> users = new HashSet<UMI3DUser>() { new(), new() };
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();
            Transaction dispatchedTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { dispatchedTransaction = t; }).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerRemoveInput.OnTrigger?.Invoke(triggerRemoveInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(dispatchedTransaction);
            Assert.IsTrue(dispatchedTransaction.ContainsOperation<SetEntityProperty>(op => op.property == UMI3DPropertyKeys.TrackingConstraintIsApplied
                                                                                                        && (bool)op.value == false));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.IsAny<Transaction>()), Times.Once);
        }

        /// <summary>
        /// Given valid inputs,
        /// When a trigger apply is triggered,
        /// Then the change of application should be performed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_Apply()
        {
            // GIVEN
            UMI3DNodeBoneConstraint constraint = new GameObject("Node mock").AddComponent<UMI3DNodeBoneConstraint>();
            constraintInput.Value = constraint;
            constraint.Init();
            constraint.ShouldBeApplied.SetValue(false);

            IEnumerable<UMI3DUser> users = new HashSet<UMI3DUser>() { new(), new() };
            usersInput.Value = users;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();
            Transaction dispatchedTransaction = null;
            umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { dispatchedTransaction = t; }).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerApplyInput.OnTrigger?.Invoke(triggerApplyInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(dispatchedTransaction);
            Assert.IsTrue(dispatchedTransaction.ContainsOperation<SetEntityProperty>(op => op.property == UMI3DPropertyKeys.TrackingConstraintIsApplied
                                                                                                                    && (bool)op.value == true));
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
            umi3dServerMock.Verify(x => x.DispatchTransaction(It.IsAny<Transaction>()), Times.Once);
        }

        #endregion OnTrigger
    }
}