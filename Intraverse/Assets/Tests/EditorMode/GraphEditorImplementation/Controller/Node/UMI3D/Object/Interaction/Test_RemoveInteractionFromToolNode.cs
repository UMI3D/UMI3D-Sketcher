using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(RemoveInteractionFromToolNode))]
    public class Test_RemoveInteractionFromToolNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private GameObject go;

        private UMI3DEvent interaction;

        private UMI3DInteractable tool;

        public override void SetUp()
        {
            base.SetUp();

            this.go = new GameObject();
            this.tool = this.go.AddComponent<UMI3DInteractable>();
            this.interaction = this.go.AddComponent<UMI3DEvent>();
            this.tool.objectInteractions.Add(this.interaction);
        }

        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.go);
        }

        #endregion

        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            RemoveInteractionFromToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interaction);
            node.Inputs[2].Trigger(this.tool);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.interaction, node.Outputs[1].Value);
            Assert.AreEqual(this.tool, node.Outputs[2].Value);
            Assert.IsFalse(this.tool.objectInteractions.GetValue().Contains(this.interaction));

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityListRemoveProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.AbstractToolInteractions
                && op.entityId == this.tool.Id()
                && op.index == 0
                && (ulong)op.value == this.interaction.Id()
            ), true), Times.Once);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Once);
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            RemoveInteractionFromToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interaction);
            node.Inputs[2].Trigger(this.tool);
            List<UMI3DUser> users = new() { new UMI3DUser(), new UMI3DUser(), new UMI3DUser() };
            node.Inputs[3].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(this.interaction, node.Outputs[1].Value);
            Assert.AreEqual(this.tool, node.Outputs[2].Value);
            foreach (UMI3DUser user in users)
            {
                Assert.IsFalse(this.tool.objectInteractions.GetValue(user).Contains(this.interaction));
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityListRemoveProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.AbstractToolInteractions
                && op.entityId == this.tool.Id()
                && op.index == 0
                && op.users.Count == 1
                && (ulong)op.value == this.interaction.Id()
            ), true), Times.Exactly(users.Count));
        }

        [Test]
        public void Trigger_NullInteraction()
        {
            // GIVEN
            RemoveInteractionFromToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(this.tool);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsNull(node.Outputs[1].Value);
            Assert.IsNull(node.Outputs[2].Value);
            Assert.IsTrue(this.tool.objectInteractions.GetValue().Contains(this.interaction));

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<Operation>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void Trigger_NullTool()
        {
            // GIVEN
            RemoveInteractionFromToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interaction);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsNull(node.Outputs[1].Value);
            Assert.IsNull(node.Outputs[2].Value);
            Assert.IsTrue(this.tool.objectInteractions.GetValue().Contains(this.interaction));

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<Operation>(), It.IsAny<bool>()), Times.Never);
        }
    }
}