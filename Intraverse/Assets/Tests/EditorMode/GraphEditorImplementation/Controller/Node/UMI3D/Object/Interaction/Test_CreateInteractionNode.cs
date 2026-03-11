using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(CreateInteractionNode))]
    public class Test_CreateInteractionNode : AbstractUMI3DBusinessNodeTest
    {
        private CreateInteractionNode node;

        private GameObject scene;

        private bool delete = false;

        public override void SetUp()
        {
            base.SetUp();

            this.scene = new GameObject();
            this.scene.AddComponent<UMI3DScene>();
            this.delete = false;
        }

        public override void TearDown()
        {
            base.TearDown();

            if (this.node.Outputs[1].Value != null && !this.delete)
            {
                GameObject.DestroyImmediate((this.node.Outputs[1].Value as UMI3DEvent).gameObject);
            }

            GameObject.DestroyImmediate(this.scene);
        }

        [Test]
        public void SetInteractionMode_Trigger()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.TRIGGER);

            // THEN
            Assert.AreEqual(7, this.node.Outputs.Count);
        }

        [Test]
        public void SetInteractionMode_Hold()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.HOLD);

            // THEN
            Assert.AreEqual(8, this.node.Outputs.Count);
        }

        [Test]
        public void SetInteractionMode_Hold_To_Trigger()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.HOLD);
            this.node.Outputs[3].Links.Add(new GraphLink());

            // WHEN
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.TRIGGER);

            // THEN
            Assert.AreEqual(7, this.node.Outputs.Count);
            this.controllerMock.Verify(c => c.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Once);
        }

        [Test]
        public void Trigger_TriggerMode()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.TRIGGER);
            string interactionName = "Interaction";
            this.node.Inputs[1].Trigger(interactionName);
            bool trigger = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            UMI3DEvent interaction = this.node.Outputs[1].Value as UMI3DEvent;
            Assert.IsNotNull(interaction);
            Assert.AreEqual(interactionName, interaction.Display.name);
            Assert.IsFalse(interaction.Hold);
        }

        [Test]
        public void Trigger_HoldMode()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.Inputs[2].Trigger(CreateInteractionNode.InteractionType.HOLD);
            string interactionName = "Interaction";
            this.node.Inputs[1].Trigger(interactionName);
            bool trigger = false;
            this.node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            this.node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            UMI3DEvent interaction = this.node.Outputs[1].Value as UMI3DEvent;
            Assert.IsNotNull(interaction);
            Assert.AreEqual(interactionName, interaction.Display.name);
            Assert.IsTrue(interaction.Hold);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            this.node = new CreateInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.Inputs[0].Trigger(null);

            // WHEN
            this.node.OnDelete();
            this.delete = true;

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<DeleteEntity>(), true), Times.Once);
        }
    }
}