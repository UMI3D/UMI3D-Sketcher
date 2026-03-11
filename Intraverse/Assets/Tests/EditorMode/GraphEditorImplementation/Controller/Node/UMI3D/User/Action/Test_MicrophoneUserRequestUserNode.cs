using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(MicrophoneUserRequestUserNode))]
    public class Test_MicrophoneUserRequestUserNode : AbstractUMI3DBusinessNodeTest
    {
        /// <summary>
        /// GIVEN :
        ///     The server has several connected users
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Users : null
        ///         - Status : true
        ///         
        /// WHEN : the node is triggered
        ///     
        /// THEN :
        ///     The output is triggered
        ///     A request is sent for each connected user
        /// 
        /// </summary>
        [Test]
        public void Trigger_SetStatus_True() => Test_Trigger_NullUsers(true);

        /// <summary>
        /// GIVEN :
        ///     The server has several connected users
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Users : null
        ///         - Status : false
        ///         
        /// WHEN : the node is triggered
        ///     
        /// THEN :
        ///     The output is triggered
        ///     A request is sent to set each connected user status
        /// 
        /// </summary>
        [Test]
        public void Trigger_SetStatus_False() => Test_Trigger_NullUsers(false);

        private void Test_Trigger_NullUsers(bool status)
        {
            // GIVEN
            MicrophoneUserRequestUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            node.Inputs[2].Trigger(status);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<MicrophoneStateRequest>(req =>
            req.users.Count == defaultUsers.Count
            && req.microphoneState == status), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Users : a list of users
        ///         - Status : true
        ///         
        /// WHEN : the node is triggered
        ///     
        /// THEN :
        ///     The output is triggered
        ///     A request is sent to set each given user status
        /// 
        /// </summary>
        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            MicrophoneUserRequestUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[1].Trigger(users);
            bool status = true;
            node.Inputs[2].Trigger(status);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<MicrophoneStateRequest>(req =>
            req.users.Count == users.Count
            && req.microphoneState == status), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is null
        ///     
        ///     Inputs :
        ///         - Users : a list of users
        ///         - Status : true
        ///         
        /// WHEN : the node is triggered
        ///     
        /// THEN :
        ///     The output is not triggered
        /// 
        /// </summary>
        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            MicrophoneUserRequestUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[1].Trigger(users);
            bool status = true;
            node.Inputs[2].Trigger(status);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<MicrophoneStateRequest>(), It.IsAny<bool>()), Times.Never);
        }
    }
}
