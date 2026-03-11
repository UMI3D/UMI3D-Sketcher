using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Navigation
{
    public class Test_SetUserNavigationImmersiveNode : AbastractIntraverseNavigationNodeTester
    {
        [Test]
        public void Trigger_ValidInputs()
        {
            // GIVEN
            SetUserNavigationImmersiveNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            UMI3DUser user = new();
            user.navigationMode = umi3d.common.NavigationMode.Default;
            node.Inputs[1].Trigger(user);
            float nearPlane = SetUserNavigationImmersiveNode.DEFAULT_NEARPLANE;
            node.Inputs[2].Trigger(nearPlane);
            float farPlane = SetUserNavigationImmersiveNode.DEFAULT_FARPLANE;
            node.Inputs[3].Trigger(farPlane);
            float fov = SetUserNavigationImmersiveNode.DEFAULT_FOV;
            node.Inputs[4].Trigger(fov);
            Vector2 CameraAngle = new(SetUserNavigationImmersiveNode.DEFAULT_CAMERAANGLEX, SetUserNavigationImmersiveNode.DEFAULT_CAMERAANGLEY);
            node.Inputs[5].Trigger(CameraAngle);
            AbstractAsset asset = null;
            node.Inputs[6].Trigger(asset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(user, node.Inputs[1].Value);
            Assert.AreEqual(SetUserNavigationImmersiveNode.DEFAULT_NEARPLANE, node.Inputs[2].Value);
            Assert.AreEqual(SetUserNavigationImmersiveNode.DEFAULT_FARPLANE, node.Inputs[3].Value);
            Assert.AreEqual(SetUserNavigationImmersiveNode.DEFAULT_FOV, node.Inputs[4].Value);
            Assert.AreEqual(new Vector2(SetUserNavigationImmersiveNode.DEFAULT_CAMERAANGLEX, SetUserNavigationImmersiveNode.DEFAULT_CAMERAANGLEY), node.Inputs[5].Value);
            Assert.AreEqual(asset, node.Inputs[6].Value);
        }

        [Test]
        public void Trigger_NullInputs()
        {
            // GIVEN
            SetUserNavigationImmersiveNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(null);
            node.Inputs[5].Trigger(null);
            node.Inputs[6].Trigger(null);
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
            Assert.AreEqual(null, node.Inputs[5].Value);
            Assert.AreEqual(null, node.Inputs[6].Value);
        }
    }
}
