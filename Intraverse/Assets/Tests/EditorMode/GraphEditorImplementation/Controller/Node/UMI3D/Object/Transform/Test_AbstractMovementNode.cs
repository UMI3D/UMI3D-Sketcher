using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Transform
{
    public abstract class Test_AbstractMovementNode<T> : AbstractUMI3DBusinessNodeTest
    {
        #region Setup 

        protected GameObject parent, go;

        protected UMI3DNode umi3dNode;

        public override void SetUp()
        {
            base.SetUp();
            this.go = new();
            this.umi3dNode = this.go.AddComponent<UMI3DNode>();
            _ = this.umi3dNode.Id(); // just to init
            this.parent = new();
            this.go.transform.SetParent(this.parent.transform);
        }

        public override void TearDown()
        {
            base.TearDown();
            GameObject.DestroyImmediate(this.umi3dNode);
            GameObject.DestroyImmediate(this.parent);
        }

        #endregion

        protected abstract AbstractNodeController CreateNode();

        protected abstract UMI3DAsyncProperty<T> GetProperty(UMI3DNode node);

        protected abstract T ValueToSet();

        protected abstract bool CheckProperty(SetEntityProperty property, T expectedValue, UMI3DNode node);

        protected abstract T GetDefaultValue();

        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            T newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.Self);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newValue, GetProperty(this.umi3dNode).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newValue, this.umi3dNode)
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            T newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.Self);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            foreach (UMI3DUser user in users)
                Assert.AreEqual(newValue, GetProperty(this.umi3dNode).GetValue(user));

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == users.Count
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newValue, this.umi3dNode)
                && CheckProperty(ops.ElementAt(1) as SetEntityProperty, newValue, this.umi3dNode)
                && CheckProperty(ops.ElementAt(2) as SetEntityProperty, newValue, this.umi3dNode)
            ), true), Times.Once);
        }

        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            T newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.Self);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.AreNotEqual(newValue, GetProperty(this.umi3dNode).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void Trigger_NullNode()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(null);
            T newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.Self);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreNotEqual(newValue, GetProperty(this.umi3dNode).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Trigger_Twice()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            T newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.Self);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);
            GetProperty(this.umi3dNode).SetValue(GetDefaultValue());
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newValue, GetProperty(this.umi3dNode).GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newValue, this.umi3dNode)
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newValue, this.umi3dNode)
            ), false), Times.Once);
        }
    }
}