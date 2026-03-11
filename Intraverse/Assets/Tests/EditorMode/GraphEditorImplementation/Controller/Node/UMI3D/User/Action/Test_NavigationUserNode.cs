using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(NavigationUserNode))]
    public class Test_NavigationUserNode : AbstractUMI3DBusinessNodeTest
    {
        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Several users are connected to the server
        ///     
        ///     Inputs :
        ///         - Can navigate : true
        ///         - Users : null
        /// 
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A request is sent for all connected users
        /// 
        /// </summary>
        [Test]
        public void Trigger_NullUsers_CanNavigate()
            => Trigger_NullUsers<FpsNavigationModeRequest>(true);

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Several users are connected to the server
        ///     
        ///     Inputs :
        ///         - Can navigate : false
        ///         - Users : null
        /// 
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A request is sent for all connected users
        /// 
        /// </summary>
        [Test]
        public void Trigger_NullUsers_CantNavigate()
            => Trigger_NullUsers<LockedNavigationModeRequest>(false);

        private void Trigger_NullUsers<T>(bool canNavigate) where T : Operation
        {
            // GIVEN
            NavigationUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(canNavigate);
            node.Inputs[2].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<T>(op => op.users.Count == defaultUsers.Count), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Can navigate : true
        ///         - Users : a list of users
        /// 
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A request is sent for all given users
        /// 
        [Test]
        public void Trigger_Users_CanNavigate()
        {
            // GIVEN
            NavigationUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            bool canNavigate = true;
            node.Inputs[1].Trigger(canNavigate);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[2].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<FpsNavigationModeRequest>(op => op.users.Count == users.Count), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is null
        ///     
        ///     Inputs :
        ///         - Can navigate : true
        ///         - Users : a list of users
        /// 
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is not triggered
        /// 
        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            NavigationUserNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            bool canNavigate = true;
            node.Inputs[1].Trigger(canNavigate);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[2].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<Operation>(), It.IsAny<bool>()), Times.Never);
        }
    }
}
