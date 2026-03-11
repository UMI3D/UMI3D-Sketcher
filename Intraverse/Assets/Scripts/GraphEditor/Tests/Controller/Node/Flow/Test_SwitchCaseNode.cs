using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Flow
{
    [TestOf(typeof(SwitchCaseNode))]
    public class Test_SwitchCaseNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            SwitchCaseNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void SetNumberOfCase_Valid()
        {
            // GIVEN
            SwitchCaseNode node = new(this.graphControllerMock.Object);

            // WHEN
            int nbCases = 5;
            node.Inputs[2].Trigger(nbCases);

            // THEN
            Assert.AreEqual(nbCases + 1, node.Outputs.Count);
            Assert.AreEqual(nbCases + 3, node.Inputs.Count);
        }

        [Test]
        public void SetNumberOfCase_Negative()
        {
            // GIVEN
            SwitchCaseNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[2].Trigger(-56);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
            Assert.AreEqual(3, node.Inputs.Count);
        }

        [Test]
        public void SwitchOn_PrimitiveTypes()
        {
            SwitchOn_Template(1, 2, 3);
        }

        private enum TestEnum { Foo, Bar, Test }

        [Test]
        public void SwitchOn_ValueTypes()
        {
            SwitchOn_Template(TestEnum.Foo, TestEnum.Bar, TestEnum.Test);
        }

        [Test]
        public void SwitchOn_ObjectTypes()
        {
            SwitchOn_Template(new object(), new object(), new object());
        }

        [Test]
        public void SwitchOn_ObjectTypes_NullCase()
        {
            SwitchOn_Template(null, new object(), new object());
        }

        public void SwitchOn_Template(object case1, object case2, object case3)
        {
            // GIVEN
            SwitchCaseNode node = new(this.graphControllerMock.Object);
            node.Inputs[2].Trigger(3);
            bool triggered1 = false;
            bool triggered2 = false;
            bool triggered3 = false;
            bool defaultTriggered = false;
            node.Inputs[3].Trigger(case1);
            node.Inputs[4].Trigger(case2);
            node.Inputs[5].Trigger(case3);
            node.Outputs[0].AddTriggerOutputListener(() => defaultTriggered = true);
            node.Outputs[1].AddTriggerOutputListener(() => triggered1 = true);
            node.Outputs[2].AddTriggerOutputListener(() => triggered2 = true);
            node.Outputs[3].AddTriggerOutputListener(() => triggered3 = true);

            // WHEN
            node.Inputs[1].Trigger(case3);
            node.Inputs[0].Trigger(null);

            Assert.IsFalse(defaultTriggered);
            Assert.IsFalse(triggered1);
            Assert.IsFalse(triggered2);
            Assert.IsTrue(triggered3);
            defaultTriggered = triggered1 = triggered2 = triggered3 = false;

            node.Inputs[1].Trigger(case2);
            node.Inputs[0].Trigger(null);

            Assert.IsFalse(defaultTriggered);
            Assert.IsFalse(triggered1);
            Assert.IsTrue(triggered2);
            Assert.IsFalse(triggered3);
            defaultTriggered = triggered1 = triggered2 = triggered3 = false;

            node.Inputs[1].Trigger(case1);
            node.Inputs[0].Trigger(null);

            Assert.IsFalse(defaultTriggered);
            Assert.IsTrue(triggered1);
            Assert.IsFalse(triggered2);
            Assert.IsFalse(triggered3);
            defaultTriggered = triggered1 = triggered2 = triggered3 = false;

            node.Inputs[1].Trigger(99);
            node.Inputs[0].Trigger(null);

            Assert.IsTrue(defaultTriggered);
            Assert.IsFalse(triggered1);
            Assert.IsFalse(triggered2);
            Assert.IsFalse(triggered3);
            defaultTriggered = triggered1 = triggered2 = triggered3 = false;
        }
    }
}