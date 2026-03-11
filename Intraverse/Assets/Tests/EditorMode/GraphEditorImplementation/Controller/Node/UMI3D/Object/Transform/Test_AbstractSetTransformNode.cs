using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Transform
{
    [TestOf(typeof(AbstractSetTransformNode<object, object>))]
    public abstract class Test_AbstractSetTransformNode<T, G> : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private uint propertyKey;

        protected UMI3DNode objectNode;

        protected UMI3DNode childNode;

        private Mock<IUMI3DServer> server;

        public Test_AbstractSetTransformNode(uint property)
        {
            this.propertyKey = property;
        }

        public override void SetUp()
        {
            base.SetUp();

            this.server = new Mock<IUMI3DServer>();
            this.server.Setup(s => s.UserSet()).Returns(new HashSet<UMI3DUser>());

            GameObject go = new(nameof(Test_SetPositionNode));
            this.objectNode = go.AddComponent<UMI3DNode>();
            this.objectNode.Register();

            GameObject child = new(nameof(Test_SetPositionNode) + "_child");
            this.childNode = child.AddComponent<UMI3DNode>();
            this.childNode.transform.SetParent(go.transform);
            this.childNode.Register();
        }

        public override void TearDown()
        {
            base.TearDown();
            GameObject.DestroyImmediate(this.objectNode.gameObject);
            GameObject.DestroyImmediate(UMI3DServer.Instance.gameObject);
        }

        protected Vector3 GetRandomNonZeroVector3()
            => new(Random.Range(1f, 10f),
                Random.Range(-10f, 10f),
                Random.Range(-10f, 10f));

        protected abstract AbstractNodeController CreateNode();

        protected abstract bool CompareSetEntityValue(Vector3 expected, object value);

        protected abstract bool ValueEquals(T a, T b);

        #endregion Setup

        #region Trigger

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid value different from start value
        ///     - Space : valid space
        ///     - Users : null
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to modify the object is send, the object property is set and the default output is triggered immediately.
        /// </summary>
        protected void Trigger_Valid_NullUsers_NoAnimation_Template(Space space, UMI3DNode objectNode,
            Vector3 target, UMI3DAsyncProperty<T> propertyModified, T expectedPropertyValue)
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(objectNode);
            node.Inputs[2].Trigger(target);
            node.Inputs[3].Trigger(space);
            node.Inputs[4].Trigger(null);
            node.Inputs[5].Trigger(false);

            bool outputTriggered = false;
            node.Outputs[0].AddValueOutputListener<object>((_) => outputTriggered = true);

            //WHEN
            node.Inputs[0].Trigger(null);

            //THEN
            Assert.IsTrue(outputTriggered);
            Assert.IsTrue(ValueEquals(expectedPropertyValue, propertyModified.GetValue()));
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops.Count() == 1
                && ops.First() is SetEntityProperty
                && ((SetEntityProperty)ops.First()).property == this.propertyKey
                && CompareSetEntityValue(target, ((SetEntityProperty)ops.First()).value)),
                true), Times.Once); // An operation to set the value
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Once); // An operation to resync everyone
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid value different from start value
        ///     - Space : WorldSpace
        ///     - Users : list of users
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to modify the object is send with an operation for each user,
        /// the object property is set and the default output is triggered immediately.
        /// </summary>
        public void Trigger_Valid_WorldSpace_Users_NoAnimation_Template(Vector3 target,
            UMI3DAsyncProperty<T> propertyModified,
            T expectedPropertyValue)
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.objectNode);
            node.Inputs[2].Trigger(target);
            node.Inputs[3].Trigger(Space.World);
            List<UMI3DUser> users = new() { new UMI3DUser(), new UMI3DUser() };
            node.Inputs[4].Trigger(users);
            node.Inputs[5].Trigger(false);

            bool outputTriggered = false;
            node.Outputs[0].AddValueOutputListener<object>((_) => outputTriggered = true);

            //WHEN
            node.Inputs[0].Trigger(null);

            //THEN
            Assert.IsTrue(outputTriggered);
            foreach (UMI3DUser user in users)
                Assert.IsTrue(ValueEquals(expectedPropertyValue, propertyModified.GetValue(user)));

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops.Count() == users.Count
                && ops.First() is SetEntityProperty // We only check the first entity ...
                && ((SetEntityProperty)ops.First()).property == this.propertyKey
                && CompareSetEntityValue(target, (G)((SetEntityProperty)ops.First()).value)),
                true), Times.Once);
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid value different from start value
        ///     - Space : WorldSpace
        ///     - Users : null
        ///     - Animation : true
        ///     - Animation time : 0.2s
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : several transactions to modify the object are send,
        /// the object property is set and the default output is triggered immediately
        /// and then the end animation output.
        /// </summary>
        public async Task Trigger_Valid_WorldSpace_NullUsers_Animation_Template(Vector3 target,
            UMI3DAsyncProperty<T> propertyModified,
            T expectedPropertyValue)
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.objectNode);
            Vector3 startPosition = this.objectNode.transform.localPosition;
            node.Inputs[2].Trigger(target);
            node.Inputs[3].Trigger(Space.World);
            node.Inputs[4].Trigger(null);
            node.Inputs[5].Trigger(true);
            float animationTime = 2f / AbstractSetTransformNode<object, object>.ANIMATION_FRAMERATE;
            node.Inputs[6].Trigger(animationTime);

            bool output1Triggered = false, output2Triggered = false;
            node.Outputs[0].AddValueOutputListener<object>((_) => output1Triggered = true);
            node.Outputs[1].AddValueOutputListener<object>((_) => output2Triggered = true);

            //WHEN
            node.Inputs[0].Trigger(null);

            //THEN
            Assert.IsTrue(output1Triggered);
            Assert.IsFalse(output2Triggered);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<StartInterpolationProperty>(), true), Times.Once);

            await Task.Delay(TimeSpan.FromSeconds(animationTime * 2f));

            Assert.IsTrue(output2Triggered);
            Assert.IsTrue(ValueEquals(expectedPropertyValue, propertyModified.GetValue()));
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops.Count() == 1
                && ops.First() is SetEntityProperty
                && ((SetEntityProperty)ops.First()).property == this.propertyKey),
                false), Times.Once); // animation
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops.Count() == 1
                && ops.First() is SetEntityProperty
                && ((SetEntityProperty)ops.First()).property == this.propertyKey
                && CompareSetEntityValue(target, (G)((SetEntityProperty)ops.First()).value)),
                true), Times.Once); // final state
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Once); // resync everyone
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<StopInterpolationProperty>(op =>
                op != null
                && CompareSetEntityValue(target, op.stopValue)
            ), true), Times.Once); // stop interpolation
        }

        #endregion
    }
}