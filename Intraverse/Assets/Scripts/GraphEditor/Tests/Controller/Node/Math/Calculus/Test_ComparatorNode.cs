using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(Test_ComparatorNode))]
    public class Test_ComparatorNode : AbstractNodeTester
    {
        [Test]
        public void CompareDifferent_True()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Different);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareDifferent_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Different);

            // WHEN
            node.Inputs[1].Trigger(12f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void CompareEqual_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Equal);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void CompareEqual_True()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Equal);

            // WHEN
            node.Inputs[1].Trigger(12f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareGreater_True()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Greater);

            // WHEN
            node.Inputs[1].Trigger(20f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareGreater_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Greater);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void CompareLower_True()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Lower);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareLower_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Lower);

            // WHEN
            node.Inputs[1].Trigger(20f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void CompareLowerOrEqual_True_Lower()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.LowerOrEqual);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareLowerOrEqual_True_Equal()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.LowerOrEqual);

            // WHEN
            node.Inputs[1].Trigger(12f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareLowerOrEqual_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.LowerOrEqual);

            // WHEN
            node.Inputs[1].Trigger(22f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void CompareGreaterOrEqual_True_Greater()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.GreaterOrEqual);

            // WHEN
            node.Inputs[1].Trigger(20f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareGreaterOrEqual_True_Equal()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.GreaterOrEqual);

            // WHEN
            node.Inputs[1].Trigger(12f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsTrue((bool)res);
        }

        [Test]
        public void CompareGreaterOrEqual_False()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.GreaterOrEqual);

            // WHEN
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(12f);
            object res = node.Outputs[0].Value;

            // THEN
            Assert.IsTrue(res is bool);
            Assert.IsFalse((bool)res);
        }

        [Test]
        public void SetMode_SetLabel()
        {
            // GIVEN
            ComparatorNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Different);
            Assert.AreEqual(ComparatorNode.DIFFERENT_LABEL, node.Outputs[0].Name);

            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Equal);
            Assert.AreEqual(ComparatorNode.EQUAL_LABEL, node.Outputs[0].Name);

            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Lower);
            Assert.AreEqual(ComparatorNode.LOWER_LABEL, node.Outputs[0].Name);

            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.Greater);
            Assert.AreEqual(ComparatorNode.GREATER_LABEL, node.Outputs[0].Name);

            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.LowerOrEqual);
            Assert.AreEqual(ComparatorNode.LOWER_OR_EQUAL_LABEL, node.Outputs[0].Name);

            node.Inputs[0].Trigger(ComparatorNode.ComparatorMode.GreaterOrEqual);
            Assert.AreEqual(ComparatorNode.GREATER_OR_EQUAL_LABEL, node.Outputs[0].Name);
        }
    }
}
