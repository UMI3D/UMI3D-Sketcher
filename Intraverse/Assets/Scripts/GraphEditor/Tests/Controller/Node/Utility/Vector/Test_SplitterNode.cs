using Intraverse.GraphEditor.Common.Model;
#if UNITY_REFERENCES
using Intraverse.GraphEditor.Controller.Node.UtilityVector;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using UnityEngine;

namespace Controller.Node.UtilityVector
{
    [TestOf(typeof(SplitterNode))]
    public class Test_SplitterNode : AbstractNodeTester
    {
        #region Set Value 

        [Test]
        public void SetVector2([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y)
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Vector2Node v2Node = new(this.graphControllerMock.Object);
            v2Node.Inputs[0].Trigger(x);
            v2Node.Inputs[1].Trigger(y);

            // WHEN
            node.Inputs[0].Trigger(v2Node.Outputs[0].Value);

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual(x, node.Outputs[0].Value);
            Assert.AreEqual(y, node.Outputs[1].Value);
        }

        [Test]
        public void SetVector3([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Vector3Node v3Node = new(this.graphControllerMock.Object);
            v3Node.Inputs[0].Trigger(x);
            v3Node.Inputs[1].Trigger(y);
            v3Node.Inputs[2].Trigger(z);

            // WHEN
            node.Inputs[0].Trigger(v3Node.Outputs[0].Value);

            // THEN
            Assert.AreEqual(3, node.Outputs.Count);
            Assert.AreEqual(x, node.Outputs[0].Value);
            Assert.AreEqual(y, node.Outputs[1].Value);
            Assert.AreEqual(z, node.Outputs[2].Value);
        }

        [Test]
        public void SetVector4([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z,
            [Random(-100f, 100f, 1)] float w)
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Vector4Node v4Node = new(this.graphControllerMock.Object);
            v4Node.Inputs[0].Trigger(x);
            v4Node.Inputs[1].Trigger(y);
            v4Node.Inputs[2].Trigger(z);
            v4Node.Inputs[3].Trigger(w);

            // WHEN
            node.Inputs[0].Trigger(v4Node.Outputs[0].Value);

            // THEN
            Assert.AreEqual(4, node.Outputs.Count);
            Assert.AreEqual(x, node.Outputs[0].Value);
            Assert.AreEqual(y, node.Outputs[1].Value);
            Assert.AreEqual(z, node.Outputs[2].Value);
            Assert.AreEqual(w, node.Outputs[3].Value);
        }

        [Test]
        public void SetQuaternion([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Quaternion quaternion = Quaternion.Euler(x, y, z);

            // WHEN
            node.Inputs[0].Trigger(quaternion);

            // THEN
            Assert.AreEqual(3, node.Outputs.Count);
            Assert.AreEqual(quaternion.eulerAngles.x, node.Outputs[0].Value);
            Assert.AreEqual(quaternion.eulerAngles.y, node.Outputs[1].Value);
            Assert.AreEqual(quaternion.eulerAngles.z, node.Outputs[2].Value);
        }

        [Test]
        public void SetColor([Random(0f, 1f, 1)] float r,
            [Random(0f, 1f, 1)] float g,
            [Random(0f, 1f, 1)] float b,
            [Random(0f, 1f, 1)] float a)
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Color color = new(r, g, b, a);

            // WHEN
            node.Inputs[0].Trigger(color);

            // THEN
            Assert.AreEqual(4, node.Outputs.Count);
            Assert.AreEqual(color.r, node.Outputs[0].Value);
            Assert.AreEqual(color.g, node.Outputs[1].Value);
            Assert.AreEqual(color.b, node.Outputs[2].Value);
            Assert.AreEqual(color.a, node.Outputs[3].Value);
        }

        [Test]
        public void SetNull()
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual(0, node.Outputs[0].Value);
            Assert.AreEqual(0, node.Outputs[1].Value);
        }

        [Test]
        public void UpdateStructure_Vector4_To_Vector2()
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Vector4 v4 = Vector4.one;
            node.Inputs[0].Trigger(v4);
            for (int i = 0; i < node.Outputs.Count; i++)
            {
                node.Outputs[i].Id = 99;
                node.Outputs[i].Links.Add(new());
            }

            // WHEN
            Vector2 v2 = Vector2.right;
            node.Inputs[0].Trigger(v2);

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
            this.controllerMock.Verify(c => c.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Exactly(2));
            this.graphControllerMock.Verify(c => c.Unregister(It.IsAny<ulong>()), Times.Exactly(2));
        }

        #endregion

        #region Link

        [Test]
        public void OnLinkDeleted()
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            Vector4 v4 = Vector4.one;
            node.Inputs[0].Trigger(v4);

            // WHEN
            node.Inputs[0].NotifyLinkDeleted();

            // THEN
            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual(0, node.Outputs[0].Value);
            Assert.AreEqual(0, node.Outputs[1].Value);
        }

        [Test]
        public void CanLink_Vector()
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(Vector2).AssemblyQualifiedName
            };

            // WHEN
            bool? canLink = node.Inputs[0].CanLink(from, node.Inputs[0]);

            // THEN
            Assert.IsTrue(canLink.HasValue);
            Assert.IsTrue(canLink.Value);
        }

        [Test]
        public void CanLink_Object()
        {
            // GIVEN
            SplitterNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(object).AssemblyQualifiedName
            };

            // WHEN
            bool? canLink = node.Inputs[0].CanLink(from, node.Inputs[0]);

            // THEN
            Assert.IsTrue(canLink.HasValue);
            Assert.IsFalse(canLink.Value);
        }

        #endregion
    }
}
#endif