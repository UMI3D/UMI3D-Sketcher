#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(VectorOperationNode))]
    public class Test_VectorOperationNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            VectorOperationNode node = new(this.graphControllerMock.Object);

            Assert.IsNotNull(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.vectorColor, node.Node.Color);
        }
        private void Test(Vector3 a, Vector3 b, VectorOperationNode.VectorOperationMode mode)
        {
            VectorOperationNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(mode);
            node.Inputs[1].Trigger(a);
            node.Inputs[2].Trigger(b);
            object result = node.Outputs[0].Value;

            switch (mode)
            {
                case VectorOperationNode.VectorOperationMode.Addition:
                    Assert.IsTrue(result is Vector3);
                    Assert.LessOrEqual(Vector3.Distance(a + b, (Vector3)result), Mathf.Epsilon);
                    break;
                case VectorOperationNode.VectorOperationMode.Subtraction:
                    Assert.IsTrue(result is Vector3);
                    Assert.LessOrEqual(Vector3.Distance(a - b, (Vector3)result), Mathf.Epsilon);
                    break;
                case VectorOperationNode.VectorOperationMode.DotProduct:
                    Assert.IsTrue(result is float);
                    Assert.AreEqual(Vector3.Dot(a, b), result);
                    break;
                case VectorOperationNode.VectorOperationMode.CrossProduct:
                    Assert.IsTrue(result is Vector3);
                    Assert.LessOrEqual(Vector3.Distance(Vector3.Cross(a, b), (Vector3)result), Mathf.Epsilon);
                    break;
                default:
                    Assert.IsTrue(false);
                    break;
            }
        }

        [Test]
        public void Addition(
            [Random(-360f, 360f, 1)] float x1,
            [Random(-360f, 360f, 1)] float y1,
            [Random(-360f, 360f, 1)] float z1,
            [Random(-360f, 360f, 1)] float x2,
            [Random(-360f, 360f, 1)] float y2,
            [Random(-360f, 360f, 1)] float z2)
        {
            Vector3 v1 = new(x1, y1, z1);
            Vector3 v2 = new(x2, y2, z2);

            Test(v1, v2, VectorOperationNode.VectorOperationMode.Addition);
        }

        [Test]
        public void Subtraction(
            [Random(-360f, 360f, 1)] float x1,
            [Random(-360f, 360f, 1)] float y1,
            [Random(-360f, 360f, 1)] float z1,
            [Random(-360f, 360f, 1)] float x2,
            [Random(-360f, 360f, 1)] float y2,
            [Random(-360f, 360f, 1)] float z2)
        {
            Vector3 v1 = new(x1, y1, z1);
            Vector3 v2 = new(x2, y2, z2);

            Test(v1, v2, VectorOperationNode.VectorOperationMode.Subtraction);
        }

        [Test]
        public void DotProduct(
            [Random(-360f, 360f, 1)] float x1,
            [Random(-360f, 360f, 1)] float y1,
            [Random(-360f, 360f, 1)] float z1,
            [Random(-360f, 360f, 1)] float x2,
            [Random(-360f, 360f, 1)] float y2,
            [Random(-360f, 360f, 1)] float z2)
        {
            Vector3 v1 = new(x1, y1, z1);
            Vector3 v2 = new(x2, y2, z2);

            Test(v1, v2, VectorOperationNode.VectorOperationMode.DotProduct);
        }

        [Test]
        public void CrossProduct(
            [Random(-360f, 360f, 1)] float x1,
            [Random(-360f, 360f, 1)] float y1,
            [Random(-360f, 360f, 1)] float z1,
            [Random(-360f, 360f, 1)] float x2,
            [Random(-360f, 360f, 1)] float y2,
            [Random(-360f, 360f, 1)] float z2)
        {
            Vector3 v1 = new(x1, y1, z1);
            Vector3 v2 = new(x2, y2, z2);

            Test(v1, v2, VectorOperationNode.VectorOperationMode.CrossProduct);
        }

        [Test]
        public void MultiplyByScalar(
            [Random(-360f, 360f, 1)] float x,
            [Random(-360f, 360f, 1)] float y,
            [Random(-360f, 360f, 1)] float z,
            [Random(-360f, 360f, 1)] float scalar)
        {
            Vector3 v = new(x, y, z);
            VectorOperationNode node = new(this.graphControllerMock.Object);

            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.MultiplyByScalar);
            node.Inputs[1].Trigger(v);
            node.Inputs[2].Trigger(scalar);
            object result = node.Outputs[0].Value;

            Assert.IsTrue(result is Vector3);
            Assert.LessOrEqual(Vector3.Distance(scalar * v, (Vector3)result), Mathf.Epsilon);
        }

        #region SetMode

        [Test]
        public void SetMode_Addition()
        {
            // GIVEN
            VectorOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.Addition);

            // THEN
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[1].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        [Test]
        public void SetMode_Subtraction()
        {
            // GIVEN
            VectorOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.Subtraction);

            // THEN
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[1].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        [Test]
        public void SetMode_CrossProduct()
        {
            // GIVEN
            VectorOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.CrossProduct);

            // THEN
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[1].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        [Test]
        public void SetMode_DotProduct()
        {
            // GIVEN
            VectorOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.DotProduct);

            // THEN
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[1].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        [Test]
        public void SetMode_MultiplyByScalar()
        {
            // GIVEN
            VectorOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(VectorOperationNode.VectorOperationMode.MultiplyByScalar);

            // THEN
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Inputs[1].Type);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(Vector3).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        #endregion
    }
}
#endif