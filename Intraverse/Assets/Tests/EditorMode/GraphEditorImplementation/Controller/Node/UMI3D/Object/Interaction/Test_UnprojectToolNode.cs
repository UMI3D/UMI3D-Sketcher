using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(UnprojectToolNode))]
    public class Test_UnprojectToolNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private GameObject go;

        private AbstractTool tool;

        public override void SetUp()
        {
            base.SetUp();

            this.go = new();
            this.tool = this.go.AddComponent<UMI3DInteractable>();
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
            UnprojectToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.tool);
            node.Inputs[2].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            AbstractTool tool = node.Outputs[1].Value as AbstractTool;
            Assert.AreEqual(this.tool, tool);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<ReleaseTool>(op =>
                op.tool == this.tool), true), Times.Once);
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            UnprojectToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.tool);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[2].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            AbstractTool tool = node.Outputs[1].Value as AbstractTool;
            Assert.AreEqual(this.tool, tool);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<ReleaseTool>(op =>
                op.tool == this.tool
                && op.users.Count == users.Count
                ), true), Times.Once);
        }

        [Test]
        public void Trigger_NullTool()
        {
            // GIVEN
            UnprojectToolNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsNull(node.Outputs[1].Value);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<ReleaseTool>(), true), Times.Never);
        }
    }
}
