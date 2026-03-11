using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Action;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.userCapture.binding;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Action
{
    [TestOf(typeof(CreateBindingNode))]
    public class Test_CreateBindingNode : AbstractUMI3DBusinessNodeTest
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
        ///         - Node : valid node
        ///         - Users : null but the server has several connected users
        ///         - BoneType : valid non controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///
        ///     The node context is not null
        ///     
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is triggered
        ///     - a binding is created for each connect user
        ///     
        /// </summary>
        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            List<UMI3DUser> users = null;
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.LeftEye;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNotNull(bindings);
            Assert.AreEqual(defaultUsers.Count, bindings.Count);

            for (int i = 0; i < defaultUsers.Count; i++)
            {
                BoneBinding binding = bindings[i];

                Assert.AreEqual(this.umi3dNode.Id(), binding.boundNodeId);
                Assert.AreEqual(defaultUsers.ElementAt(i).Id(), binding.userId);
                Assert.AreEqual(boneType, binding.boneType);
                Assert.IsTrue(binding.syncPosition);
                Assert.IsTrue(binding.syncRotation);
                Assert.IsFalse(binding.bindToController);
                Assert.AreEqual(positionOffset, binding.offsetPosition);
                Assert.AreEqual(Quaternion.Euler(rotationOffset), binding.offsetRotation);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), true), Times.Exactly(defaultUsers.Count));
            // too complex to check operations
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Node : valid node
        ///         - Users : null but the server has several connected users
        ///         - BoneType : controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is triggered
        ///     - a binding to a controller is created for each connect user
        ///     
        /// </summary>
        [Test]
        public void Trigger_NullUsers_BindToController()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            List<UMI3DUser> users = null;
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.RightHand;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            HashSet<UMI3DUser> defaultUsers = new() { new(), new() };
            this.umi3dServerMock.Setup(s => s.UserSetWhenHasJoined()).Returns(defaultUsers);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNotNull(bindings);
            Assert.AreEqual(defaultUsers.Count, bindings.Count);

            for (int i = 0; i < defaultUsers.Count; i++)
            {
                BoneBinding binding = bindings[i];

                Assert.AreEqual(this.umi3dNode.Id(), binding.boundNodeId);
                Assert.AreEqual(defaultUsers.ElementAt(i).Id(), binding.userId);
                Assert.AreEqual(boneType, binding.boneType);
                Assert.IsTrue(binding.syncPosition);
                Assert.IsTrue(binding.syncRotation);
                Assert.IsTrue(binding.bindToController);
                Assert.AreEqual(positionOffset, binding.offsetPosition);
                Assert.AreEqual(Quaternion.Euler(rotationOffset), binding.offsetRotation);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), true), Times.Exactly(defaultUsers.Count));
            // too complex to check operations
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Node : valid node
        ///         - Users : a list of one user
        ///         - BoneType : controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is triggered
        ///     - a binding is created for the given user
        ///     
        /// </summary>
        [Test]
        public void Trigger_OneUser()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            List<UMI3DUser> users = new() { new() };
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.LeftEye;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNotNull(bindings);
            Assert.AreEqual(1, bindings.Count);

            for (int i = 0; i < users.Count; i++)
            {
                BoneBinding binding = bindings[i];

                Assert.AreEqual(this.umi3dNode.Id(), binding.boundNodeId);
                Assert.AreEqual(users.ElementAt(i).Id(), binding.userId);
                Assert.AreEqual(boneType, binding.boneType);
                Assert.IsTrue(binding.syncPosition);
                Assert.IsTrue(binding.syncRotation);
                Assert.IsFalse(binding.bindToController);
                Assert.AreEqual(positionOffset, binding.offsetPosition);
                Assert.AreEqual(Quaternion.Euler(rotationOffset), binding.offsetRotation);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops => CheckOperations(ops, 0)), true), Times.Once);
            // too complex to check operations
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Node : valid node
        ///         - Users : a list of several users
        ///         - BoneType : controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///   
        ///     The node context is not null
        ///     
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is triggered
        ///     - a binding is created for each given user
        ///     
        /// </summary>
        [Test]
        public void Trigger_SeveralUsers()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            List<UMI3DUser> users = new() { new(), new(), new() };
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.LeftEye;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNotNull(bindings);
            Assert.AreEqual(users.Count, bindings.Count);

            for (int i = 0; i < users.Count; i++)
            {
                BoneBinding binding = bindings[i];

                Assert.AreEqual(this.umi3dNode.Id(), binding.boundNodeId);
                Assert.AreEqual(users.ElementAt(i).Id(), binding.userId);
                Assert.AreEqual(boneType, binding.boneType);
                Assert.IsTrue(binding.syncPosition);
                Assert.IsTrue(binding.syncRotation);
                Assert.IsFalse(binding.bindToController);
                Assert.AreEqual(positionOffset, binding.offsetPosition);
                Assert.AreEqual(Quaternion.Euler(rotationOffset), binding.offsetRotation);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops => CheckOperations(ops, 1)), true), Times.Exactly(users.Count));
            // too complex to check operations
        }

        private bool CheckOperations(IEnumerable<Operation> operations, int userCount)
        {
            foreach (Operation operation in operations)
            {
                if (operation.users.Count != userCount)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Node : a null node
        ///         - Users : a list of several users
        ///         - BoneType : controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///         
        ///     The node context is not null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is triggered
        ///     - no bindings are created
        ///     
        /// </summary>
        [Test]
        public void Trigger_NullNode()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(null);
            List<UMI3DUser> users = null;
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.LeftEye;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNotNull(bindings);
            Assert.AreEqual(0, bindings.Count);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// GIVEN :
        ///     Inputs :
        ///         - Node : a valid node
        ///         - Users : a list of several users
        ///         - BoneType : controller bonetype
        ///         - Position offset : valid
        ///         - Rotation offset : valid
        ///         
        ///     The node context is null
        ///         
        /// WHEN : the node is triggered
        /// 
        /// THEN :
        ///     - the output anchor is nottriggered
        ///     - no bindings are created
        ///     
        /// </summary>
        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            CreateBindingNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            List<UMI3DUser> users = null;
            node.Inputs[2].Trigger(users);
            uint boneType = BoneType.LeftEye;
            node.Inputs[3].Trigger(boneType);
            Vector3 positionOffset = Vector3.one;
            node.Inputs[4].Trigger(positionOffset);
            Vector3 rotationOffset = new(0, 0, 90);
            node.Inputs[5].Trigger(rotationOffset);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            List<BoneBinding> bindings = node.Outputs[1].Value as List<BoneBinding>;
            Assert.IsNull(bindings);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<IEnumerable<Operation>>(), It.IsAny<bool>()), Times.Never);
        }
    }
}
