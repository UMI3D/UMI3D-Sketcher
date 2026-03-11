using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Navigation
{
    public class Test_GetUserNavigationModeNode : AbastractIntraverseNavigationNodeTester
    {
        private void Trigger_ValidUser(umi3d.common.NavigationMode nav, string exepected)
        {
            // GIVEN
            GetUserNavigationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            UMI3DUser user = new();
            user.navigationMode = nav;
            node.Inputs[1].Trigger(user);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(exepected, node.Outputs[1].Value);
        }

        [Test]
        public void Trigger_ValidUser_Default()
        {
            Trigger_ValidUser(umi3d.common.NavigationMode.Default, GetUserNavigationNode.IMMERSIVE);
        }

        [Test]
        public void Trigger_ValidUser_Omniscient()
        {
            Trigger_ValidUser(umi3d.common.NavigationMode.Omniscient, GetUserNavigationNode.OMNISCIENT);
        }

        [Test]
        public void Trigger_NullUser()
        {
            // GIVEN
            GetUserNavigationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(GetUserNavigationNode.NULL_MODE, node.Outputs[1].Value);
        }
    }
}