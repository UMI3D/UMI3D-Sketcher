using Intraverse.GraphEditor.Controller.Node.Umi3d.Properties.Material;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties.Material
{
    [TestOf(typeof(SetObjectMaterialNode))]
    public class Test_SetObjectMaterialNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private UMI3DModel model;

        public override void SetUp()
        {
            base.SetUp();

            GameObject go = new();
            this.model = go.AddComponent<UMI3DModel>();
        }

        public override void TearDown()
        {
            base.TearDown();

            GameObject.DestroyImmediate(this.model);
        }

        #endregion

        [Test]
        public void Trigger_NullUsers()
        {
            // GIVEN
            SetObjectMaterialNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            PBRMaterial material = ScriptableObject.CreateInstance<PBRMaterial>();
            node.Inputs[1].Trigger(material);
            node.Inputs[2].Trigger(this.model);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(this.model.objectMaterialsOverrided.GetValue());
            Assert.AreEqual(1, this.model.objectMaterialOverriders.GetValue().Count);
            Assert.AreEqual(material, this.model.objectMaterialOverriders.GetValue()[0].newMaterial);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.ApplyCustomMaterial
                && (bool)op.value == true
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.OverideMaterialId
                && ((op.value as IList)[0] as MaterialOverrideDto).newMaterialId == material.Id()
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Exactly(2));
        }

        [Test]
        public void Trigger_Users()
        {
            // GIVEN
            SetObjectMaterialNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            PBRMaterial material = ScriptableObject.CreateInstance<PBRMaterial>();
            node.Inputs[1].Trigger(material);
            node.Inputs[2].Trigger(this.model);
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
                Assert.IsTrue(this.model.objectMaterialsOverrided.GetValue(user));
                Assert.AreEqual(1, this.model.objectMaterialOverriders.GetValue(user).Count);
                Assert.AreEqual(material, this.model.objectMaterialOverriders.GetValue(user)[0].newMaterial);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.ApplyCustomMaterial
                && (bool)op.value == true
                && op.users.Count == 1
            ), true), Times.Exactly(users.Count));
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.OverideMaterialId
                && ((op.value as IList)[0] as MaterialOverrideDto).newMaterialId == material.Id()
                && op.users.Count == 1
            ), true), Times.Exactly(users.Count));
        }

        [Test]
        public void Trigger_NullContext()
        {
            // GIVEN
            SetObjectMaterialNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            PBRMaterial material = ScriptableObject.CreateInstance<PBRMaterial>();
            node.Inputs[1].Trigger(material);
            node.Inputs[2].Trigger(this.model);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsFalse(this.model.objectMaterialsOverrided.GetValue());
            Assert.AreEqual(0, this.model.objectMaterialOverriders.GetValue().Count);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<SetEntityProperty>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void Trigger_NullNode()
        {
            // GIVEN
            SetObjectMaterialNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            PBRMaterial material = ScriptableObject.CreateInstance<PBRMaterial>();
            node.Inputs[1].Trigger(material);
            node.Inputs[2].Trigger(null);
            node.Inputs[3].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsFalse(this.model.objectMaterialsOverrided.GetValue());
            Assert.AreEqual(0, this.model.objectMaterialOverriders.GetValue().Count);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<SetEntityProperty>(), It.IsAny<bool>()), Times.Never);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            SetObjectMaterialNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            PBRMaterial material = ScriptableObject.CreateInstance<PBRMaterial>();
            node.Inputs[1].Trigger(material);
            node.Inputs[2].Trigger(this.model);
            node.Inputs[3].Trigger(null);
            node.Inputs[0].Trigger(null);

            // WHEN
            node.OnDelete();

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.ApplyCustomMaterial
                && (bool)op.value == false
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.OverideMaterialId
                && (op.value as IList).Count == 0
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull((Operation)null, true), Times.Exactly(2 + 2));
        }
    }
}
