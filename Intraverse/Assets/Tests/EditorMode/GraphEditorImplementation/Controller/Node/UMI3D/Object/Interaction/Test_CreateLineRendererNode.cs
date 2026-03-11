using Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction;
using Moq;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Interaction
{
    [TestOf(typeof(CreateLineRendererNode))]
    public class Test_CreateLineRendererNode : AbstractUMI3DBusinessNodeTest
    {
        #region Setup

        private CreateStringInteractionNode node;

        private GameObject scene;

        public override void SetUp()
        {
            base.SetUp();

            this.scene = new();
            this.scene.AddComponent<UMI3DScene>();
        }

        public override void TearDown()
        {
            base.TearDown();
            this.node?.OnDelete();
            GameObject.DestroyImmediate(this.scene);
        }

        #endregion

        [Test]
        public void Create()
        {
            // GIVEN
            CreateLineRendererNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<LoadEntity>(), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<SetEntityProperty>(), false), Times.Exactly(3));
            UMI3DLineRenderer line = node.Outputs[0].Value as UMI3DLineRenderer;
            Assert.IsNotNull(line);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            CreateLineRendererNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

            // WHEN
            node.OnDelete();

            // THEN
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.IsAny<DeleteEntity>(), true), Times.Once);
        }

        [Test]
        public void SetMaterial()
        {
            // GIVEN
            CreateLineRendererNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            MaterialSO material = ScriptableObject.CreateInstance<PBRMaterial>();

            // WHEN
            node.Inputs[0].Trigger(material);

            // THEN
            UMI3DLineRenderer line = node.Outputs[0].Value as UMI3DLineRenderer;
            Assert.IsNotNull(line);
            Assert.IsTrue(line.objectMaterialsOverrided.GetValue());
            Assert.AreEqual(1, line.objectMaterialOverriders.GetValue().Count);
            Assert.AreEqual(material, line.objectMaterialOverriders.GetValue()[0].newMaterial);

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
        }

        [Test]
        public void SetThickness()
        {
            // GIVEN
            CreateLineRendererNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            float thickness = 3f;

            // WHEN
            node.Inputs[1].Trigger(thickness);

            // THEN
            UMI3DLineRenderer line = node.Outputs[0].Value as UMI3DLineRenderer;
            Assert.IsNotNull(line);
            Assert.AreEqual(thickness, line.objectStartWidth.GetValue());
            Assert.AreEqual(thickness, line.objectEndWidth.GetValue());

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.LineStartWidth
                && (float)op.value == thickness
            ), true), Times.Once);
            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.LineEndWidth
                && (float)op.value == thickness
            ), true), Times.Once);
        }

        [Test]
        public void SetPositions()
        {
            // GIVEN
            CreateLineRendererNode node = new(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);
            List<Vector3> positions = new() { Vector3.right, Vector3.forward };

            // WHEN
            node.Inputs[2].Trigger(positions);

            // THEN
            UMI3DLineRenderer line = node.Outputs[0].Value as UMI3DLineRenderer;
            Assert.IsNotNull(line);
            Assert.AreEqual(positions.Count, line.objectPositions.GetValue().Count);
            for (int i = 0; i < positions.Count; i++)
            {
                Assert.AreEqual(positions[i], line.objectPositions.GetValue()[i]);
            }

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<SetEntityProperty>(op =>
                op != null
                && op.property == UMI3DPropertyKeys.LinePositions
                && positions.Count == (op.value as List<object>).Count
                && CompareVector(positions[0], (Vector3Dto)(op.value as List<object>)[0])
                && CompareVector(positions[1], (Vector3Dto)(op.value as List<object>)[1])
            ), true), Times.Once);
        }

        private static bool CompareVector(Vector3 v3, Vector3Dto v3Dto)
        {
            if (Mathf.Abs(v3.x - v3Dto.X) > Mathf.Epsilon)
                return false;

            if (Mathf.Abs(v3.y - v3Dto.Y) > Mathf.Epsilon)
                return false;

            if (Mathf.Abs(v3.z - v3Dto.Z) > Mathf.Epsilon)
                return false;

            return true;
        }
    }
}