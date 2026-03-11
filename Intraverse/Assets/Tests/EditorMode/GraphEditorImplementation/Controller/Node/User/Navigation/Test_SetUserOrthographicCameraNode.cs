using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Navigation
{
    public class Test_SetUserOrthographicCameraNode : AbastractIntraverseNavigationNodeTester
    {
        [Test]
        public void Trigger_ValidInputs()
        {
            // GIVEN
            SetUserOrthographicCameraNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            UMI3DUser user = new();
            node.Inputs[1].Trigger(user);
            float size = SetUserOrthographicCameraNode.DEFAULT_SIZE;
            node.Inputs[2].Trigger(size);
            float nearPlane = SetUserOrthographicCameraNode.DEFAULT_NEARPLANE;
            node.Inputs[3].Trigger(nearPlane);
            float farPlane = SetUserOrthographicCameraNode.DEFAULT_FARPLANE;
            node.Inputs[4].Trigger(farPlane);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(user, node.Inputs[1].Value);
            Assert.AreEqual(SetUserOrthographicCameraNode.DEFAULT_SIZE, node.Inputs[2].Value);
            Assert.AreEqual(SetUserOrthographicCameraNode.DEFAULT_NEARPLANE, node.Inputs[3].Value);
            Assert.AreEqual(SetUserOrthographicCameraNode.DEFAULT_FARPLANE, node.Inputs[4].Value);
        }

        [Test]
        public void Trigger_NullInputs()
        {
            // GIVEN
            SetUserOrthographicCameraNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(null, node.Inputs[1].Value);
            Assert.AreEqual(null, node.Inputs[2].Value);
            Assert.AreEqual(null, node.Inputs[3].Value);
            Assert.AreEqual(null, node.Inputs[4].Value);
        }
    }
}
