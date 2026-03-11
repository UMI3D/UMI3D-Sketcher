using Intraverse.GraphEditor.Controller.Node.UtilityLogic;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityLogic
{
    [TestOf(typeof(SwitchCaseValueNode))]
    public class Test_SwitchCaseValueNode : AbstractNodeTester
    {
        [Test]
        public void SetNumberOfCase_Valid()
        {
            // GIVEN
            SwitchCaseValueNode node = new(this.graphControllerMock.Object);

            // WHEN
            int nbCases = 5;
            node.Inputs[1].Trigger(nbCases);

            // THEN
            Assert.AreEqual(nbCases + 1, node.Outputs.Count);
            Assert.AreEqual(nbCases + 2, node.Inputs.Count);
        }

        [Test]
        public void SetNumberOfCase_Negative()
        {
            // GIVEN
            SwitchCaseValueNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(-56);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
            Assert.AreEqual(2, node.Inputs.Count);
        }

        [Test]
        public void Switch()
        {
            // GIVEN
            List<int> cases = new() { 1, 2, 3 };
            SwitchCaseValueNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(cases.Count);
            for (int i = 2; i < node.Inputs.Count; i++)
            {
                node.Inputs[i].Trigger(cases[i - 2]);
            }

            // WHEN
            int input = 2;
            node.Inputs[0].Trigger(input);

            // THEN
            for (int i = 0; i < cases.Count + 1; i++)
            {
                Assert.AreEqual(i == input, node.Outputs[i].Value);
            }
        }

        [Test]
        public void Switch_Default()
        {
            // GIVEN
            List<int> cases = new() { 1, 2, 3 };
            SwitchCaseValueNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(cases.Count);
            for (int i = 2; i < node.Inputs.Count; i++)
            {
                node.Inputs[i].Trigger(cases[i - 2]);
            }

            // WHEN
            node.Inputs[0].Trigger(99);

            // THEN
            for (int i = 0; i < cases.Count + 1; i++)
            {
                Assert.AreEqual(i == 0, node.Outputs[i].Value);
            }
        }
    }
}
