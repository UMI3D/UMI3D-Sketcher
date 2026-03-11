using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.Flow
{
    [TestOf(typeof(SequenceNode))]
    public class Test_SequenceNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            SequenceNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void SetNumberOfOutputs_Valid()
        {
            // GIVEN
            SequenceNode node = new(this.graphControllerMock.Object);
            int nbCases = 5;

            // WHEN
            node.Inputs[1].Trigger(nbCases);

            // THEN
            Assert.AreEqual(nbCases, node.Outputs.Count);
        }

        [Test]
        public void SetNumberOfOutputs_Negative()
        {
            // GIVEN
            SequenceNode node = new(this.graphControllerMock.Object);
            int nbCases = -1;

            // WHEN
            node.Inputs[1].Trigger(nbCases);

            // THEN
            Assert.AreEqual(0, node.Outputs.Count);
        }

        [Test]
        public void UpdateNumberOfOutputs()
        {
            // GIVEN
            SequenceNode node = new(this.graphControllerMock.Object);
            int nbCases = 10;
            node.Inputs[1].Trigger(nbCases);
            for (int i = 0; i < node.Outputs.Count; i++)
            {
                node.Outputs[i].Id = (ulong)i;
                node.Outputs[i].Links.Add(new());
            }

            // WHEN
            int newNbCases = 2;
            node.Inputs[1].Trigger(newNbCases);

            // THEN
            Assert.AreEqual(newNbCases, node.Outputs.Count);
            this.graphControllerMock.Verify(g => g.Unregister(It.IsAny<ulong>()), Times.Exactly(nbCases - newNbCases));
            this.controllerMock.Verify(g => g.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Exactly(nbCases - newNbCases));
        }

        [Test]
        public void Execute()
        {
            // GIVEN
            SequenceNode node = new(this.graphControllerMock.Object);
            int nbCases = 5;
            List<int> triggers = new();
            node.Inputs[1].Trigger(nbCases);
            for (int i = 0; i < nbCases; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(nbCases, triggers.Count);
            for (int i = 0; i < nbCases; i++)
            {
                Assert.AreEqual(i, triggers[i]);
            }
        }
    }
}