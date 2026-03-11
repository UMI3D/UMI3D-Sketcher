using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(ClampNode))]
    public class Test_ClampNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            ClampNode node = new(this.graphControllerMock.Object);

            Assert.IsNotNull(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.numberColor, node.Node.Color);
        }

        [Test]
        public void Clamp_Float_ValueInRange()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(78f);

            // WHEN
            node.Inputs[0].Trigger(10f);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is float);
            Assert.AreEqual(10f, res);
        }

        [Test]
        public void Clamp_Float_TooHigh()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(78f);

            // WHEN
            node.Inputs[0].Trigger(90f);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is float);
            Assert.AreEqual(78f, res);
        }

        [Test]
        public void Clamp_Float_TooHigh_ModifyMaxRangeAfter()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(100f);
            node.Inputs[0].Trigger(90f);

            // WHEN
            node.Inputs[2].Trigger(78f);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is float);
            Assert.AreEqual(78f, res);
        }

        [Test]
        public void Clamp_Float_TooLow()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(78f);

            // WHEN
            node.Inputs[0].Trigger(-7f);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is float);
            Assert.AreEqual(6f, res);
        }

        [Test]
        public void Clamp_Float_TooLow_ModifyMinRangeAfter()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(-50f);
            node.Inputs[0].Trigger(-7f);
            node.Inputs[2].Trigger(78f);

            // WHEN
            node.Inputs[1].Trigger(6f);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is float);
            Assert.AreEqual(6f, res);
        }

        [Test]
        public void Clamp_Int_ValueInRange()
        {
            // GIVEN
            ClampNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(6f);
            node.Inputs[2].Trigger(78f);

            // WHEN
            node.Inputs[0].Trigger(10);

            // THEN
            object res = node.Outputs[0].Value;
            Assert.IsTrue(res is int);
            Assert.AreEqual(10, res);
        }
    }
}
