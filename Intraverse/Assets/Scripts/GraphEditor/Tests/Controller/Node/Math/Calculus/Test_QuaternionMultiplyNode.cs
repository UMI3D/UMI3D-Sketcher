#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(QuaternionMultiplyNode))]
    public class Test_QuaternionMultiplyNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            QuaternionMultiplyNode node = new(this.graphControllerMock.Object);

            Assert.IsNotNull(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.vectorColor, node.Node.Color);
        }

        [Test]
        public void Multiply_Valid(
            [Random(-360f, 360f, 1)] float x1,
            [Random(-360f, 360f, 1)] float y1,
            [Random(-360f, 360f, 1)] float z1,
            [Random(-360f, 360f, 1)] float x2,
            [Random(-360f, 360f, 1)] float y2,
            [Random(-360f, 360f, 1)] float z2)
        {
            // GIVEN
            Quaternion angle1 = Quaternion.Euler(x1, y1, z1);
            Quaternion angle2 = Quaternion.Euler(x2, y2, z2);
            Quaternion expected = angle1 * angle2;

            QuaternionMultiplyNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(angle1);
            node.Inputs[1].Trigger(angle2);

            // THEN
            object resObj = node.Outputs[0].Value;
            Assert.IsTrue(resObj is Quaternion);
            Assert.LessOrEqual(Quaternion.Angle(expected, (Quaternion)resObj), Mathf.Epsilon);
        }
    }
}
#endif