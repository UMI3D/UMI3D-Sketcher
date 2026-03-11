using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Controller.Node.Flow
{
    [TestOf(typeof(CycleNode))]
    public class Test_CycleNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            CycleNode node = new(this.graphControllerMock.Object);

            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public void SetOutputs_Valid()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 10;

            // WHEN
            node.Inputs[2].Trigger(nbOutputs);

            // THEN
            Assert.AreEqual(nbOutputs, node.Outputs.Count);
        }

        [Test]
        public void SetOutputs_Negative()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = -5;

            // WHEN
            node.Inputs[2].Trigger(nbOutputs);

            // THEN
            Assert.AreEqual(0, node.Outputs.Count);
        }

        [Test]
        public void SetOutputs_Object()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[2].Trigger("Test");

            // THEN
            Assert.AreEqual(0, node.Outputs.Count);
        }

        [Test]
        public void Execute_LoopMode_LoopOn()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.Loop;
            bool isLoop = true;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            List<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs * 2, triggers.Count);
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                Assert.AreEqual(i % nbOutputs, triggers[i]);
            }
        }

        [Test]
        public void Execute_LoopMode_LoopOff()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.Loop;
            bool isLoop = false;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            List<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs, triggers.Count);
            for (int i = 0; i < nbOutputs; i++)
            {
                Assert.AreEqual(i % nbOutputs, triggers[i]);
            }
        }

        [Test]
        public void Execute_LoopMode_LoopOff_Reset()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.Loop;
            bool isLoop = false;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            List<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            node.Inputs[1].Trigger(null);
            for (int i = 0; i < nbOutputs; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs * 2, triggers.Count);
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                Assert.AreEqual(i % nbOutputs, triggers[i]);
            }
        }

        [Test]
        public void Execute_RandomMode_LoopOn()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.Random;
            bool isLoop = true;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            List<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs * 2, triggers.Count);
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                Assert.IsTrue(triggers[i] >= 0 && triggers[i] < nbOutputs);
            }
        }

        [Test]
        public void Execute_RandomMode_LoopOff()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.Random;
            bool isLoop = false;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            List<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs * 2, triggers.Count);
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                Assert.IsTrue(triggers[i] >= 0 && triggers[i] < nbOutputs);
            }
        }

        [Test]
        public void Execute_RandomLoopMode_LoopOff()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.RandomLoop;
            bool isLoop = false;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            HashSet<int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() => triggers.Add(current));
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs, triggers.Count);
            for (int i = 0; i < nbOutputs; i++)
            {
                Assert.IsTrue(triggers.ElementAt(i) >= 0 && triggers.ElementAt(i) < nbOutputs);
            }
        }

        [Test]
        public void Execute_RandomLoopMode_LoopOn()
        {
            // GIVEN
            CycleNode node = new(this.graphControllerMock.Object);
            int nbOutputs = 2;
            CycleNode.CycleMode mode = CycleNode.CycleMode.RandomLoop;
            bool isLoop = true;
            node.Inputs[2].Trigger(nbOutputs);
            node.Inputs[3].Trigger(mode);
            node.Inputs[4].Trigger(isLoop);
            Dictionary<int, int> triggers = new();
            for (int i = 0; i < nbOutputs; i++)
            {
                int current = i;
                node.Outputs[i].AddTriggerOutputListener(() =>
                {
                    if (triggers.ContainsKey(current))
                        triggers[current]++;
                    else
                        triggers[current] = 1;
                });
            }

            // WHEN
            for (int i = 0; i < nbOutputs * 2; i++)
            {
                node.Inputs[0].Trigger(null);
            }

            // THEN
            Assert.AreEqual(nbOutputs, triggers.Count);
            for (int i = 0; i < nbOutputs; i++)
            {
                Assert.AreEqual(2, triggers[i]);
            }
        }
    }
}
