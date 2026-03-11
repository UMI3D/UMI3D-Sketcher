using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(MuteAllUserNode))]
    public class Test_MuteAllUserNode : AbstractUMI3DBusinessNodeTest
    {
        /// <summary>
        /// GIVEN :
        ///     The server has several connected users
        ///     The node context is not null     
        ///         
        /// WHEN : the node is triggered
        ///     
        /// THEN :
        ///     The output is triggered
        ///     A request is sent to set each connect user status
        /// 
        /// </summary>

        [Test]
        public void Trigger()
        {
            // GIVEN
            MuteAllUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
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
            && req.microphoneState == false), true), Times.Once);
        }

        /// <summary>
        /// GIVEN : the node context is null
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
            MuteAllUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);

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
