using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(CreateDrawingInteractionNode))]
    public class Test_CreateDrawingInteractionNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private CreateDrawingInteractionNode node;

        private UMI3DLineRenderer lineRenderer;

        private UMI3DNode model;

        private GameObject scene, line, mesh;

        public override void SetUp()
        {
            base.SetUp();

            this.scene = new GameObject();
            this.line = new GameObject();
            this.mesh = new GameObject();

            this.scene.AddComponent<UMI3DScene>();
            this.lineRenderer = this.line.AddComponent<UMI3DLineRenderer>();
            _ = this.lineRenderer.Id();
            this.model = this.mesh.AddComponent<UMI3DModel>();
            _ = this.model.Id();

        }

        public override void TearDown()
        {
            base.TearDown();

            this.node?.OnDelete();

            GameObject.DestroyImmediate(this.scene);
            GameObject.DestroyImmediate(this.line);
            GameObject.DestroyImmediate(this.mesh);
        }

        #endregion

        [Test]
        public void Create()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<LoadEntity>(op =>
                op != null
                && op.entities.Count == 1
                && (object)op.entities[0] == interaction),
            true), Times.Once);
        }

        [Test]
        public void SetInteractionName()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            string interactionName = "Interaction";
            this.node.Inputs[0].Trigger(interactionName);

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            Assert.AreEqual(interactionName, interaction.Display.name);
        }

        [Test]
        public void SetLine()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            this.node.Inputs[1].Trigger(this.lineRenderer);

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            Assert.AreEqual(this.lineRenderer, interaction.Line.GetValue());
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.DrawingLine
                && (ulong)op.value == this.lineRenderer.Id()),
            true), Times.Once);
        }

        [Test]
        public void SetMesh()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            this.node.Inputs[2].Trigger(this.model);

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            Assert.AreEqual(1, interaction.Mesh.GetValue().Count);
            Assert.AreEqual(this.model, interaction.Mesh.GetValue()[0]);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.DrawingMesh
                && (op.value as List<object>).Count == 1
                && (ulong)(op.value as List<object>)[0] == this.model.Id()),
            true), Times.Once);
        }

        [Test]
        public void Set3DDrawing()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            this.node.Inputs[3].Trigger(false);

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            Assert.IsFalse(interaction.CanDrawInTheAir.GetValue());
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.DrawingInTheAir
                && (bool)op.value == false),
            true), Times.Once);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            this.node = new CreateDrawingInteractionNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            this.node.OnDelete();

            // THEN
            var interaction = this.node.Outputs[0].Value as UMI3DDrawingInteraction;
            Assert.IsNotNull(interaction);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<DeleteEntity>(op =>
                op != null
                && op.entityId == interaction.Id()),
            true), Times.Once);
        }
    }
}