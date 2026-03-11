using Intraverse.GraphEditor.Implementation.Controller.Node.Umi3d.Interaction;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(SetInteractionDistanceNode))]
    public class Test_SetInteractionDistanceNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private UMI3DInteractable interactable;

        public override void SetUp()
        {
            base.SetUp();

            GameObject go = new();
            this.interactable = go.AddComponent<UMI3DInteractable>();
            _ = this.interactable.Id();
        }

        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.interactable.gameObject);
        }

        #endregion

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Inputs :
        ///         - Interactable : valid
        ///         - Distance : valid
        ///         - Users : null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A transaction is sent
        /// </summary>
        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            SetInteractionDistanceNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interactable);
            float distance = 67;
            node.Inputs[2].Trigger(distance);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(distance, this.interactable.interactionDistance.GetValue());
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Once); // Sync
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                 op != null
                 && op.users.Count == 0
                 && op.property == UMI3DPropertyKeys.InteractableInteractionDistance
                 && (float)op.value == distance
                 && op.entityId == this.interactable.Id()
             ), true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Inputs :
        ///         - Interactable : valid
        ///         - Distance : valid
        ///         - Users : a list of users
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        ///     A transaction is sent for each given user
        /// </summary>
        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            SetInteractionDistanceNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interactable);
            float distance = 67;
            node.Inputs[2].Trigger(distance);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[3].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            foreach (UMI3DUser user in users)
            {
                Assert.AreEqual(distance, this.interactable.interactionDistance.GetValue(user));
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                 op != null
                 && op.users.Count == 1
                 && op.property == UMI3DPropertyKeys.InteractableInteractionDistance
                 && (float)op.value == distance
                 && op.entityId == this.interactable.Id()
             ), true), Times.Exactly(users.Count));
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
            SetInteractionDistanceNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interactable);
            float distance = 67;
            node.Inputs[2].Trigger(distance);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.AreNotEqual(distance, this.interactable.interactionDistance.GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<SetEntityProperty>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// GIVEN :
        ///     The node context is not null
        ///     Inputs :
        ///         - Interactable : null
        ///         - Distance : valid
        ///         - Users : null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     The output is triggered
        /// </summary>
        [Test]
        public void Trigger_NullInteractable()
        {
            // GIVEN
            SetInteractionDistanceNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            float distance = 67;
            node.Inputs[2].Trigger(distance);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<SetEntityProperty>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// GIVEN : an interactable which has been modified by the node
        ///         
        /// WHEN : the node is deleted
        /// 
        /// THEN : the interactable is reset
        /// </summary>
        [Test]
        public void OnDelete()
        {
            // GIVEN
            SetInteractionDistanceNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(this.interactable);
            float distance = 67;
            node.Inputs[2].Trigger(distance);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            node.Inputs[0].Trigger(null);

            // WHEN
            node.OnDelete();

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(-1f, this.interactable.interactionDistance.GetValue());
        }
    }
}
