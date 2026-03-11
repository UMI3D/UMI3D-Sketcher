#if UNITY_REFERENCES
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(QuaternionInverseNode))]
    public class Test_QuaternionInverseNode : AbstractNodeTester
    {
        [Test]
        public void Inverse([Random(-360f, 360f, 1)] float x,
            [Random(-360f, 360f, 1)] float y,
            [Random(-360f, 360f, 1)] float z)
        {
            // GIVEN
            QuaternionInverseNode node = new(this.graphControllerMock.Object);
            Quaternion angle = Quaternion.Euler(x, y, z);
            Quaternion inverse = Quaternion.Inverse(angle);

            // WHEN
            node.Inputs[0].Trigger(angle);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is Quaternion);
            Assert.IsTrue(Quaternion.Angle(inverse, (Quaternion)res) < Mathf.Epsilon);
        }
    }
}
#endif