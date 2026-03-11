using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(CreateStringInteractionNode))]

    public class Test_CreateStringInteractionNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private CreateStringInteractionNode node;

        private GameObject scene;

        public override void SetUp()
        {
            base.SetUp();

            this.scene = new();
            this.scene.AddComponent<UMI3DScene>();
        }

        public override void TearDown()
        {
            base.TearDown();
            this.node?.OnDelete();
            GameObject.DestroyImmediate(this.scene);
        }

        #endregion

        [Test]
        public void Create_NotPrivate_NotMultiLine()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            string interaction = "Interaction";
            this.node.Inputs[1].Trigger(interaction);
            this.node.Inputs[2].Trigger(false); // private
            this.node.Inputs[3].Trigger(false); // multiline
            this.node.Inputs[4].Trigger(0); // nb lines
            bool trigger = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            StringParameter parameter = this.node.Outputs[1].Value as StringParameter;
            Assert.IsNotNull(parameter);
            Assert.AreEqual(interaction, parameter.Display.name);
            Assert.IsFalse(parameter.isPrivate);
            Assert.IsFalse(parameter.isMultiline);
            Assert.AreEqual(0, parameter.nbLine);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<LoadEntity>(), true), Times.Once);
        }

        [Test]
        public void Create_Private_MultiLine()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            string interaction = "Interaction";
            this.node.Inputs[1].Trigger(interaction);
            this.node.Inputs[2].Trigger(true); // private
            this.node.Inputs[3].Trigger(true); // multiline
            this.node.Inputs[4].Trigger(10); // nb lines
            bool trigger = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            StringParameter parameter = this.node.Outputs[1].Value as StringParameter;
            Assert.IsNotNull(parameter);
            Assert.AreEqual(interaction, parameter.Display.name);
            Assert.IsTrue(parameter.isPrivate);
            Assert.IsTrue(parameter.isMultiline);
            Assert.AreEqual(10, parameter.nbLine);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<LoadEntity>(), true), Times.Once);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.Inputs[0].Trigger(null);

            // WHEN
            this.node.OnDelete();

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<DeleteEntity>(), true), Times.Once);
        }
    }
}
