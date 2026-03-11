using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Navigation
{
    public class Test_SetUserPerspectiveCameraNode : AbastractIntraverseNavigationNodeTester
    {
        [Test]
        public void Trigger_ValidInputs()
        {
            // GIVEN
            SetUserPerspectiveCameraNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            UMI3DUser user = new();
            node.Inputs[1].Trigger(user);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(user, node.Inputs[1].Value);
        }

        [Test]
        public void Trigger_NullInputs()
        {
            // GIVEN
            SetUserPerspectiveCameraNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(null, node.Inputs[1].Value);
        }
    }
}
