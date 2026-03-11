using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Moq;
using NUnit.Framework;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(CreateToolNode))]

    public class Test_CreateToolNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private CreateToolNode node;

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
        public void Create()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            string name = "Interaction";
            this.node.Inputs[0].Trigger(name);

            // THEN
            AbstractTool tool = this.node.Outputs[0].Value as AbstractTool;

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<LoadEntity>(), true), Times.Exactly(2));
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            this.node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            AbstractTool tool = this.node.Outputs[0].Value as AbstractTool;

            // WHEN
            this.node.OnDelete();

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<DeleteEntity>(), true), Times.Exactly(2));
        }
    }
}
