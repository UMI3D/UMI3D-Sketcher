using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(TeleportUserNode))]
    public class Test_TeleportUserNode : AbstractUMI3DBusinessNodeTest
    {
        /// <summary>
        /// GIVEN :
        ///     Several users are connected to the server
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Position : valid
        ///         - Rotation : valid
        ///         - Users : null
        ///         - Teleport viewpoint : true
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A ViewpointTeleportRequest request is sent to all connected users
        /// </summary>
        [Test]
        public void Trigger_NullUsers_TpViewpoint()
            => Trigger_NullUsers(true, typeof(ViewpointTeleportRequest));

        /// <summary>
        /// GIVEN :
        ///     Several users are connected to the server
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Position : valid
        ///         - Rotation : valid
        ///         - Users : null
        ///         - Teleport viewpoint : false
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A TeleportRequest request is sent to all connected users
        /// </summary>
        [Test]
        public void Trigger_NullUsers_DontTpViewpoint()
             => Trigger_NullUsers(false, typeof(TeleportRequest));

        private void Trigger_NullUsers(bool teleportViewpoint, Type expectedType)
        {
            // GIVEN
            TeleportUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            Vector3 position = Vector3.one;
            node.Inputs[1].Trigger(position);
            Vector3 rotation = new(0, 90, 0);
            node.Inputs[2].Trigger(rotation);
            node.Inputs[3].Trigger(null);
            node.Inputs[4].Trigger(teleportViewpoint);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<TeleportRequest>(tp =>
                tp.users.Count == defaultUsers.Count
                && tp.position.Struct() == position
                && tp.rotation.Quaternion() == Quaternion.Euler(rotation)
                && tp.GetType() == expectedType
            ), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Position : valid
        ///         - Rotation : valid
        ///         - Users : a list of users
        ///         - Teleport viewpoint : true
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A ViewpointTeleportRequest request is sent to all given users
        /// </summary>
        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            TeleportUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            Vector3 position = Vector3.one;
            node.Inputs[1].Trigger(position);
            Vector3 rotation = new(0, 90, 0);
            node.Inputs[2].Trigger(rotation);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[3].Trigger(users);
            node.Inputs[4].Trigger(true);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<ViewpointTeleportRequest>(tp =>
                tp.users.Count == users.Count
                && tp.position.Struct() == position
                && tp.rotation.Quaternion() == Quaternion.Euler(rotation)
            ), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is null     
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is not triggered
        /// </summary>
        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            TeleportUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<TeleportRequest>(), It.IsAny<bool>()), Times.Never);
        }
    }
}