using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using static Intraverse.GraphEditor.Controller.Node.Math.Calculus.OperationNode;

namespace Controller.Node.Math.Calculus
{
    [TestFixture, TestOf(typeof(OperationNode))]
    public class Test_OperationCalculusNode : AbstractNodeTester
    {
        private object Test(OperationMode mode, object a, object b)
        {
            OperationNode node = new(this.graphControllerMock.Object);

            node.Inputs[0].OnTrigger(node.Inputs[0], mode);
            node.Inputs[1].OnTrigger(node.Inputs[1], a);
            node.Inputs[2].OnTrigger(node.Inputs[2], b);

            return node.Outputs[0].Value;
        }

        #region Addition

        [Test]
        public void Addition_Integer_Integer()
        {
            object res = Test(OperationMode.Addition, 4, 5);

            Assert.IsTrue(res is int);
            Assert.AreEqual(9, res);
        }

        [Test]
        public void Addition_Float_Float()
        {
            object res = Test(OperationMode.Addition, 4f, 5f);

            Assert.IsTrue(res is float);
            Assert.AreEqual(9f, res);
        }

        [Test]
        public void Addition_String_Float()
        {
            object res = Test(OperationMode.Addition, "Test", 5f);

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(5f, res);
        }

        [Test]
        public void Addition_Integer_String()
        {
            object res = Test(OperationMode.Addition, 4, "Test");

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(4, res);
        }

        #endregion

        #region Mutiplication

        [Test]
        public void Multiplication_Integer_Integer()
        {
            object res = Test(OperationMode.Multiplication, 4, 5);

            Assert.IsTrue(res is int);
            Assert.AreEqual(20, res);
        }

        [Test]
        public void Multiplication_Float_Float()
        {
            object res = Test(OperationMode.Multiplication, 4f, 5f);

            Assert.IsTrue(res is float);
            Assert.AreEqual(20f, res);
        }

        [Test]
        public void Multiplication_String_Float()
        {
            object res = Test(OperationMode.Multiplication, "Test", 5f);

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(0f, res);
        }

        [Test]
        public void Multiplication_Integer_String()
        {
            object res = Test(OperationMode.Multiplication, 4, "Test");

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(0, res);
        }

        #endregion

        #region Soustraction

        [Test]
        public void Subtraction_Integer_Integer()
        {
            object res = Test(OperationMode.Subtraction, 4, 5);

            Assert.IsTrue(res is int);
            Assert.AreEqual(-1, res);
        }

        [Test]
        public void Subtraction_Float_Float()
        {
            object res = Test(OperationMode.Subtraction, 4f, 5f);

            Assert.IsTrue(res is float);
            Assert.AreEqual(-1f, res);
        }

        [Test]
        public void Subtraction_String_Float()
        {
            object res = Test(OperationMode.Subtraction, "Test", 5f);

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(-5f, res);
        }

        [Test]
        public void Subtraction_Integer_String()
        {
            object res = Test(OperationMode.Subtraction, 4, "Test");

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(4, res);
        }

        #endregion

        #region Division

        [Test]
        public void Division_Integer_Integer()
        {
            object res = Test(OperationMode.Division, 10, 5);

            Assert.IsTrue(res is int);
            Assert.AreEqual(2, res);
        }

        [Test]
        public void Division_Float_Float()
        {
            object res = Test(OperationMode.Division, 10f, 5f);

            Assert.IsTrue(res is float);
            Assert.AreEqual(2f, res);
        }

        [Test]
        public void Division_Float_Zero()
        {
            object res = Test(OperationMode.Division, 10f, 0f);

            Assert.IsTrue(res is float);
            Assert.AreEqual(0f, res);
        }

        [Test]
        public void Division_String_Float()
        {
            object res = Test(OperationMode.Division, "Test", 5f);

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(0f, res);
        }

        [Test]
        public void Division_Integer_String()
        {
            object res = Test(OperationMode.Division, 4, "Test");

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(0, res);
        }

        #endregion

        #region Modulo

        [Test]
        public void Modulo_Integer_Integer()
        {
            int a = 11, b = 5;
            object res = Test(OperationMode.Modulo, a, b);

            Assert.IsTrue(res is int);
            Assert.AreEqual(a % b, res);
        }

        [Test]
        public void Modulo_Float_Float()
        {
            float a = 11f, b = 5f;
            object res = Test(OperationMode.Modulo, a, b);

            Assert.IsTrue(res is float);
            Assert.AreEqual((float)(a % b), res);
        }

        [Test]
        public void Modulo_Float_Zero()
        {
            float a = 11f, b = 0f;
            object res = Test(OperationMode.Modulo, a, b);

            Assert.IsTrue(res is float);
            Assert.AreEqual((float)(a % b), res);
        }

        [Test]
        public void Modulo_String_Float()
        {
            object res = Test(OperationMode.Modulo, "Test", 5f);

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual(0f % 5f, res);
        }

        [Test]
        public void Modulo_Integer_String()
        {
            object res = Test(OperationMode.Modulo, 4, "Test");

            Assert.IsTrue(res is float, res.GetType().Name + " should be float");
            Assert.AreEqual((float)(4 % 0f), res);
        }

        #endregion
    }
}