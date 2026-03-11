using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Navigation;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Numerics;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Navigation
{
    public class Test_SetUserNavigationOmniscientNode : AbastractIntraverseNavigationNodeTester
    {
        [Test]
        public void Trigger_ValidInputs()
        {
            // GIVEN
            SetUserNavigationOmniscientNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            UMI3DUser user = new();
            user.navigationMode = umi3d.common.NavigationMode.Default;
            node.Inputs[1].Trigger(user);
            float nearPlane = SetUserNavigationOmniscientNode.DEFAULT_NEARPLANE;
            node.Inputs[2].Trigger(nearPlane);
            float farPlane = SetUserNavigationOmniscientNode.DEFAULT_FARPLANE;
            node.Inputs[3].Trigger(farPlane);
            float fov = SetUserNavigationOmniscientNode.DEFAULT_FOV;
            node.Inputs[4].Trigger(fov);
            Vector2 CameraAngle = new(SetUserNavigationOmniscientNode.DEFAULT_CAMERAANGLEX, SetUserNavigationOmniscientNode.DEFAULT_CAMERAANGLEY);
            node.Inputs[5].Trigger(CameraAngle);
            float distance = SetUserNavigationOmniscientNode.DEFAULT_DISTANCE;
            node.Inputs[6].Trigger(distance);
            float flyingSpeed = SetUserNavigationOmniscientNode.DEFAULT_FLYINGSPEED;
            node.Inputs[7].Trigger(flyingSpeed);
            Vector2 zoomLimit = new(SetUserNavigationOmniscientNode.DEFAULT_ZOOMLIMITX, SetUserNavigationOmniscientNode.DEFAULT_ZOOMLIMITY);
            node.Inputs[8].Trigger(zoomLimit);
            float zoomSpeed = SetUserNavigationOmniscientNode.DEFAULT_ZOOMSPEED;
            node.Inputs[9].Trigger(zoomSpeed);
            AbstractAsset asset = null;
            node.Inputs[10].Trigger(asset);
            Vector3 position = new(0, 0, 0);
            node.Inputs[11].Trigger(position);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(user, node.Inputs[1].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_NEARPLANE, node.Inputs[2].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_FARPLANE, node.Inputs[3].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_FOV, node.Inputs[4].Value);
            Assert.AreEqual(new Vector2(SetUserNavigationOmniscientNode.DEFAULT_CAMERAANGLEX, SetUserNavigationOmniscientNode.DEFAULT_CAMERAANGLEY), node.Inputs[5].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_DISTANCE, node.Inputs[6].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_FLYINGSPEED, node.Inputs[7].Value);
            Assert.AreEqual(new Vector2(SetUserNavigationOmniscientNode.DEFAULT_ZOOMLIMITX, SetUserNavigationOmniscientNode.DEFAULT_ZOOMLIMITY), node.Inputs[8].Value);
            Assert.AreEqual(SetUserNavigationOmniscientNode.DEFAULT_ZOOMSPEED, node.Inputs[9].Value);
            Assert.AreEqual(asset, node.Inputs[10].Value);
            Assert.AreEqual(new Vector3(0, 0, 0), node.Inputs[11].Value);
        }

        [Test]
        public void Trigger_NullInputs()
        {
            // GIVEN
            SetUserNavigationOmniscientNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(null);
            node.Inputs[5].Trigger(null);
            node.Inputs[6].Trigger(null);
            node.Inputs[7].Trigger(null);
            node.Inputs[8].Trigger(null);
            node.Inputs[9].Trigger(null);
            node.Inputs[10].Trigger(null);
            node.Inputs[11].Trigger(null);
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
            Assert.AreEqual(null, node.Inputs[7].Value);
            Assert.AreEqual(null, node.Inputs[8].Value);
            Assert.AreEqual(null, node.Inputs[9].Value);
            Assert.AreEqual(null, node.Inputs[10].Value);
            Assert.AreEqual(null, node.Inputs[11].Value);
        }
    }
}
