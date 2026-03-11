using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Properties;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Properties
{
    [TestOf(typeof(GetUserTransformNode))]
    public class Test_GetUserTransformNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void Trigger()
        {
            // GIVEN
            GetUserTransformNode node = new(this.graphControllerMock.Object);
            UMI3DCollaborationUser user = new(new());
            Vector3 position = Vector3.one;
            Quaternion rotation = Quaternion.Euler(0, 90, 0);
            user.CurrentTrackingFrame = new()
            {
                position = position.Dto(),
                rotation = rotation.Dto()
            };
            node.Inputs[1].Trigger(user);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(position, node.Outputs[1].Value);
            Assert.AreEqual(rotation, node.Outputs[2].Value);
        }

        [Test]
        public void Trigger_NullUser()
        {
            // GIVEN
            GetUserTransformNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(Vector3.zero, node.Outputs[1].Value);
            Assert.AreEqual(Quaternion.identity, node.Outputs[2].Value);
        }
    }
}
