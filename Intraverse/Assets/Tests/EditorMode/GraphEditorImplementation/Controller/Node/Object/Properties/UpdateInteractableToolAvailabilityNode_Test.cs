using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    [TestFixture, TestOf(typeof(UpdateInteractableToolAvailabilityNode))]
    public class UpdateInteractableToolAvailabilityNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private UpdateInteractableToolAvailabilityNode updateInteractableToolAvailabilityNode;

        private GraphAnchor triggerInput;
        private GraphAnchor interactableInput;
        private GraphAnchor shouldBeAvailableInput;
        private GraphAnchor usersInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            this.updateInteractableToolAvailabilityNode = new(this.graphControllerMock.Object, this.loggerMock.Object, this.umi3dServerMock.Object);

            this.triggerInput = this.updateInteractableToolAvailabilityNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            this.interactableInput = this.updateInteractableToolAvailabilityNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Interactable tool");
            this.shouldBeAvailableInput = this.updateInteractableToolAvailabilityNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Should be available");
            this.usersInput = this.updateInteractableToolAvailabilityNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == "Users");

            this.triggerOutput = this.updateInteractableToolAvailabilityNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            this.wasTriggerOutputCalled = false;
            this.triggerOutput.AddTriggerOutputListener(() => { this.wasTriggerOutputCalled = true; });
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null tool as input,
        /// when the node is trigged,
        /// then node is skipped, a message is logged and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullInteractableTool()
        {
            // GIVEN
            AbstractTool tool = null;
            this.interactableInput.Value = tool;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(this.wasTriggerOutputCalled);
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given valid inputs and users null,
        /// when the node is trigged,
        /// then node is skipped, the active property of the tool is set as desired and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullUsers([Values(false, true)] bool shouldBeAvailableParameter)
        {
            // GIVEN
            UMI3DEnvironment environmentNodeMock = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // cannot inject mock and init method is not public
            AbstractTool tool = new GameObject("node mock").AddComponent<UMI3DInteractable>();
            tool.Register();
            tool.objectActive.SetValue(!shouldBeAvailableParameter);
            this.interactableInput.Value = tool;

            bool shouldBeAvailable = shouldBeAvailableParameter;
            this.shouldBeAvailableInput.Value = shouldBeAvailable;

            IEnumerable<UMI3DUser> users = null;
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            Transaction createdTransaction = null;
            this.umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { createdTransaction = t; });

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(shouldBeAvailableParameter, tool.objectActive.GetValue());
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.IsNotNull(createdTransaction);
            Assert.IsTrue(createdTransaction.reliable);
            Assert.IsTrue(createdTransaction.ContainsOperation<SetEntityProperty>((o) =>
            {
                return o.entityId == tool.Id();
            }));
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

            // teardown
            UnityEngine.Object.DestroyImmediate(tool);
            UnityEngine.Object.DestroyImmediate(environmentNodeMock);
        }

        /// <summary>
        /// Given valid inputs,
        /// when the node is trigged,
        /// then node is skipped, the active property of the tool is set as desired for those users and output listeners are called.
        /// </summary>
        [Test]
        public void OnTrigger([Values(false, true)] bool shouldBeAvailableParameter)
        {
            // GIVEN
            UMI3DEnvironment environmentNodeMock = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // cannot inject mock and init method is not public
            AbstractTool tool = new GameObject("node mock").AddComponent<UMI3DInteractable>();
            tool.Register();
            tool.objectActive.SetValue(!shouldBeAvailableParameter);
            this.interactableInput.Value = tool;

            bool shouldBeAvailable = shouldBeAvailableParameter;
            this.shouldBeAvailableInput.Value = shouldBeAvailable;

            IEnumerable<UMI3DUser> users = new HashSet<UMI3DUser>() { new(), new() };
            this.usersInput.Value = users;

            this.loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            Transaction createdTransaction = null;
            this.umi3dServerMock.Setup(x => x.DispatchTransaction(It.IsAny<Transaction>())).Callback((Transaction t) => { createdTransaction = t; });

            // WHEN
            TestDelegate action = () => this.triggerInput.OnTrigger?.Invoke(this.triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.AreEqual(shouldBeAvailableParameter, tool.objectActive.GetValue(users.First()));
            Assert.IsTrue(this.wasTriggerOutputCalled);
            Assert.IsNotNull(createdTransaction);
            Assert.IsTrue(createdTransaction.reliable);
            Assert.IsTrue(createdTransaction.ContainsOperation<SetEntityProperty>((o) =>
            {
                return o.entityId == tool.Id();
            }));
            this.loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

            // teardown
            UnityEngine.Object.DestroyImmediate(tool);
            UnityEngine.Object.DestroyImmediate(environmentNodeMock);
        }

        #endregion OnTrigger
    }
}