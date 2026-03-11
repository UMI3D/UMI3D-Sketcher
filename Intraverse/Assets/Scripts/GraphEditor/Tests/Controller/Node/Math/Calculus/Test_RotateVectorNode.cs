#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(RotateVectorNode))]
    public class Test_RotateVectorNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            RotateVectorNode node = new(this.graphControllerMock.Object);

            Assert.IsNotNull(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.vectorColor, node.Node.Color);
        }

        [Test]
        public void Rotation_SetRotationThenSetVector(
            [Random(-360f, 360f, 1)] float xRotation,
            [Random(-360f, 360f, 1)] float yRotation,
            [Random(-360f, 360f, 1)] float zRotation,
            [Random(-360f, 360f, 1)] float x,
            [Random(-360f, 360f, 1)] float y,
            [Random(-360f, 360f, 1)] float z)
        {
            // GIVEN
            Quaternion rotation = Quaternion.Euler(xRotation, yRotation, zRotation);
            Vector3 vec3 = new(x, y, z);
            Vector3 expected = rotation * vec3;
            RotateVectorNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(rotation);
            node.Inputs[1].Trigger(vec3);

            // THEN
            object resObj = node.Outputs[0].Value;
            Assert.IsTrue(resObj is Vector3);
            Assert.IsTrue(Vector3.Distance(expected, (Vector3)resObj) < Mathf.Epsilon);
        }

        [Test]
        public void Rotation_SetVectorThenSetRotation(
            [Random(-360f, 360f, 1)] float xRotation,
            [Random(-360f, 360f, 1)] float yRotation,
            [Random(-360f, 360f, 1)] float zRotation,
            [Random(-360f, 360f, 1)] float x,
            [Random(-360f, 360f, 1)] float y,
            [Random(-360f, 360f, 1)] float z)
        {
            // GIVEN
            Quaternion rotation = Quaternion.Euler(xRotation, yRotation, zRotation);
            Vector3 vec3 = new(x, y, z);
            Vector3 expected = rotation * vec3;
            RotateVectorNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(vec3);
            node.Inputs[0].Trigger(rotation);

            // THEN
            object resObj = node.Outputs[0].Value;
            Assert.IsTrue(resObj is Vector3);
            Assert.LessOrEqual(Vector3.Distance(expected, (Vector3)resObj), Mathf.Epsilon);
        }
    }
}
#endif