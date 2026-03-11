using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(SendNotificationNode))]
    public class Test_SendNotificationNode : AbstractUMI3DBusinessNodeTest
    {
        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Several users are connected to the server
        ///     
        ///     Inputs :
        ///         - Title : valid
        ///         - Message : valid
        ///         - Duration : valid
        ///         - Users : null
        ///         - Priority : valid
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A transaction is sent to all connected users
        /// </summary>
        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            SendNotificationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            string title = "Title";
            node.Inputs[1].Trigger(title);
            string message = "Message";
            node.Inputs[2].Trigger(message);
            float duration = 2f;
            node.Inputs[3].Trigger(duration);
            node.Inputs[4].Trigger(null);
            NotificationPriority priority = NotificationPriority.Medium;
            node.Inputs[5].Trigger(priority);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<LoadEntity>(loadEntity =>
                loadEntity.users.Count == defaultUsers.Count
                && loadEntity.entities.Count == 1
                && (loadEntity.entities[0] as UMI3DNotification).titleProperty.GetValue() == title
                && (loadEntity.entities[0] as UMI3DNotification).contentProperty.GetValue() == message
                && (loadEntity.entities[0] as UMI3DNotification).durationProperty.GetValue() == duration
                && (loadEntity.entities[0] as UMI3DNotification).priorityProperty.GetValue() == priority
            ), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     
        ///     Inputs :
        ///         - Title : valid
        ///         - Message : valid
        ///         - Duration : valid
        ///         - Users : a list of users
        ///         - Priority : valid
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A transaction is sent to all given users
        /// </summary>
        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            SendNotificationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            string title = "Title";
            node.Inputs[1].Trigger(title);
            string message = "Message";
            node.Inputs[2].Trigger(message);
            float duration = 2f;
            node.Inputs[3].Trigger(duration);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[4].Trigger(users);
            NotificationPriority priority = NotificationPriority.Medium;
            node.Inputs[5].Trigger(priority);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<LoadEntity>(loadEntity =>
                loadEntity.users.Count == users.Count
                && loadEntity.entities.Count == 1
                && (loadEntity.entities[0] as UMI3DNotification).titleProperty.GetValue() == title
                && (loadEntity.entities[0] as UMI3DNotification).contentProperty.GetValue() == message
                && (loadEntity.entities[0] as UMI3DNotification).durationProperty.GetValue() == duration
                && (loadEntity.entities[0] as UMI3DNotification).priorityProperty.GetValue() == priority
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
            SendNotificationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<LoadEntity>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void SetDuration_Valid()
        {
            // GIVEN
            SendNotificationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);

            // WHEN
            node.Inputs[3].Trigger(3f);

            // THEN
            Assert.AreEqual(3f, node.Inputs[3].Value);
        }

        [Test]
        public void SetDuration_Negative()
        {
            // GIVEN
            SendNotificationNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);

            // WHEN
            node.Inputs[3].Trigger(-1f);

            // THEN
            Assert.AreEqual(0f, node.Inputs[3].Value);
        }
    }
}
