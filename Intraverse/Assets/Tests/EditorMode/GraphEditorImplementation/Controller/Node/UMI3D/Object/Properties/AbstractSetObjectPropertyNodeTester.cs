using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    public abstract class AbstractSetObjectPropertyNodeTester<T> : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private GameObject go;

        protected UMI3DModel model;

        public override void SetUp()
        {
            base.SetUp();

            this.go = new();
            this.model = this.go.AddComponent<UMI3DModel>();
        }

        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.go);
        }

        #endregion

        protected abstract AbstractNodeController CreateNode();

        protected abstract T GetValueToSet();

        protected abstract UMI3DAsyncProperty<T> GetProperty(UMI3DModel node);

        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.model);
            T newValue = GetValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newValue, GetProperty(this.model).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && (ops.ElementAt(0) as SetEntityProperty).property == GetProperty(this.model).propertyId
                && (ops.ElementAt(0) as SetEntityProperty).value.Equals(newValue)
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.model);
            T newValue = GetValueToSet();
            node.Inputs[2].Trigger(newValue);
            List<UMI3DUser> users = new() { new(), new() };
            node.Inputs[3].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            foreach (UMI3DUser user in users)
            {
                Assert.AreEqual(newValue, GetProperty(this.model).GetValue(user));
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == users.Count
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, GetProperty(this.model).propertyId, newValue, this.model)
                && CheckProperty(ops.ElementAt(1) as SetEntityProperty, GetProperty(this.model).propertyId, newValue, this.model)
            ), true), Times.Once);
        }

        private bool CheckProperty(SetEntityProperty property, uint id, T expectedValue, UMI3DNode node)
        {
            return property.property == id
                && property.value.Equals(expectedValue)
                && property.entityId == node.Id();
        }

        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.model);
            T newValue = GetValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.AreNotEqual(newValue, GetProperty(this.model).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void Trigger_NullNode()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(null);
            T newValue = GetValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreNotEqual(newValue, GetProperty(this.model).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }
    }
}
