using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Controller.Node.Debug;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.Debug
{
    [TestOf(typeof(NoteNode))]
    public class Test_NoteNode : AbstractNodeTester
    {
        private Mock<IGraphEditorView> viewMock;

        [Test]
        public void SetNote()
        {
            // GIVEN
            NoteNode node = new(this.graphControllerMock.Object);

            // WHEN
            string note = "Lorem ipsum";
            Vector2 size = new(200, 600);
            Color color = Color.red;
            node.Inputs[0].Trigger(note);
            node.Inputs[1].Trigger(size);
            node.Inputs[2].Trigger(color);

            // THEN
            Assert.AreEqual(note, node.Inputs[0].Value);
            Assert.AreEqual(size, node.Inputs[1].Value);
            Assert.AreEqual(color, node.Inputs[2].Value);

            this.controllerMock.Verify(c => c.NotifyViewSetEntity(DEFAULT_GRAPH_ID, node.Node), Times.Exactly(3));
        }
    }
}
