using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.userCapture.binding;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(DeleteBindingNode))]
    public class Test_DeleteBindingNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private UMI3DNode umi3dNode;

        public override void SetUp()
        {
            base.SetUp();

            GameObject go = new();
            this.umi3dNode = go.AddComponent<UMI3DNode>();

            this.umi3dServerMock.Setup(s => s.OnUserActive).Returns(new UMI3DUserEvent());
            this.umi3dServerMock.Setup(s => s.OnUserRefreshed).Returns(new UMI3DUserEvent());
            this.umi3dServerMock.Setup(s => s.OnUserMissing).Returns(new UMI3DUserEvent());
            this.umi3dServerMock.Setup(s => s.OnUserLeave).Returns(new UMI3DUserEvent());
            BindingManager bindingManager = new(this.umi3dServerMock.Object);
        }

        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.umi3dNode.gameObject);
            BindingManager.Destroy();
        }

        #endregion

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Bindings : a list of one binding
        ///         
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered 
        /// 
        /// THEN :
        ///     The output is triggered
        ///     The binding is removed
        /// </summary>
        [Test]
        public void Trigger_RemoveOneBinding()
        {
            // GIVEN
            DeleteBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<BoneBinding> bindings = new() { new BoneBinding(1, 2, BoneType.Viewpoint) };
            node.Inputs[1].Trigger(bindings);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), true), Times.Once);
            // To complex to check operations...
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Bindings : a list of several bindings
        ///         
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered 
        /// 
        /// THEN :
        ///     The output is triggered
        ///     The bindings are removed
        /// </summary>
        [Test]
        public void Trigger_RemoveSeveralBindings()
        {
            // Impossible to test for now as UserManager does not implement any interface we can mock

            //// GIVEN
            //DeleteBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            //List<BoneBinding> bindings = new() { new BoneBinding(1, 2, BoneType.Viewpoint), new BoneBinding(1, 2, BoneType.Viewpoint), new BoneBinding(1, 2, BoneType.Viewpoint) };
            //node.Inputs[1].Trigger(bindings);
            //bool trigger = false;
            //node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            //// WHEN
            //node.Inputs[0].Trigger(null);

            //// THEN
            //Assert.IsTrue(trigger);
            //this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), true), Times.Exactly(bindings.Count));
            //// To complex to check operations...
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Bindings : null
        ///         
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered 
        /// 
        /// THEN :
        ///     The output is triggered
        /// </summary>
        [Test]
        public void Trigger_NullBinding()
        {
            // GIVEN
            DeleteBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
            // To complex to check operations...
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Bindings : valid list
        ///         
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
            DeleteBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }
    }
}
