using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller.Node.Logic;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace Controller.Node.Logic
{
    [TestOf(typeof(EqualNode))]
    public class Test_EqualNode : AbstractNodeTester
    {
        private enum TestEnum { Foo, Bar };

        private class Foo { }

        [Test]
        public void DefineNode()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);

            // THEN
            Assert.IsNotEmpty(node.Node.Tooltip);
            Assert.AreEqual(GraphEditorColor.booleanColor, node.Node.Color);
        }

        [Test]
        public void Equals_PrimitiveTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(6);
            node.Inputs[1].Trigger(6);

            //THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Not_Equals_PrimitiveTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(6);
            node.Inputs[1].Trigger(8);

            //THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Equals_ValueTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(TestEnum.Bar);
            node.Inputs[1].Trigger(TestEnum.Bar);

            //THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Not_Equals_ValueTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(TestEnum.Foo);
            node.Inputs[1].Trigger(TestEnum.Bar);

            //THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Equals_ReferenceTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);
            Foo foo = new();

            // WHEN
            node.Inputs[0].Trigger(foo);
            node.Inputs[1].Trigger(foo);

            //THEN
            Assert.IsTrue((bool)node.Outputs[0].Value);
        }

        [Test]
        public void Not_Equals_ReferenceTypes()
        {
            // GIVEN
            EqualNode node = new(this.graphControllerMock.Object);
            Foo foo1 = new(), foo2 = new();

            // WHEN
            node.Inputs[0].Trigger(foo1);
            node.Inputs[1].Trigger(foo2);

            //THEN
            Assert.IsFalse((bool)node.Outputs[0].Value);
        }
    }
}