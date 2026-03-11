using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;

namespace Controller.Node.Event
{
    [TestOf(typeof(ReceivedEventNode))]
    public class Test_ReceivedEventNode : AbstractNodeTester
    {
        public override void SetUp()
        {
            base.SetUp();
            this.graphControllerMock.Setup(c => c.Context).Returns(true);
        }

        [Test]
        public void SetEvent_Valid()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };

            // WHEN
            node.Inputs[0].Trigger(ev);

            // THEN
            Assert.AreEqual(1 + 2, node.Outputs.Count);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[2].Type);
        }

        [Test]
        public void SetEvent_Null()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
        }

        [Test]
        public void ReceiveEvent()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };
            node.Inputs[0].Trigger(ev);
            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            ev.Called(new() { "Test", 4 });

            // THEN
            Assert.IsTrue(outputTrigger);
            Assert.AreEqual("Test", node.Outputs[1].Value);
            Assert.AreEqual(4, node.Outputs[2].Value);
        }

        [Test]
        public void UpdateEvent()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };
            node.Inputs[0].Trigger(ev);
            for (int i = 1; i < node.Outputs.Count; i++)
            {
                node.Outputs[i].Id = (ulong)i;
                node.Outputs[i].Links.Add(new());
            }

            // WHEN
            IntraverseEvent newEv = new()
            {
                awaitedValues = new()
            };
            node.Inputs[0].Trigger(newEv);

            // THEN
            Assert.AreEqual(1, node.Outputs.Count);
            this.graphControllerMock.Verify(g => g.Unregister(It.IsAny<ulong>()), Times.Exactly(2));
            this.controllerMock.Verify(c => c.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Exactly(2));
        }

        [Test]
        public void SetEvent_Reset()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev1 = new();
            node.Inputs[0].Trigger(ev1);
            IntraverseEvent ev2 = new();
            node.Inputs[0].Trigger(ev2);
            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            ev1.Called(new());

            // THEN
            Assert.IsFalse(outputTrigger); ;
        }

        [Test]
        public void OnEventUpdated_CurrentEvent()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };
            node.Inputs[0].Trigger(ev);

            // WHEN
            ev.awaitedValues = new()
            {
                (typeof(float), "f"),
                (typeof(bool), "b"),
                (typeof(string), "str")
            };

            this.eventModuleControllerMock.Raise(e => e.OnEventUpdated += null, ev);

            // THEN
            Assert.AreEqual(1 + 3, node.Outputs.Count);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, node.Outputs[2].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[3].Type);
        }

        [Test]
        public void OnEventUpdated_OtherEvent()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };
            node.Inputs[0].Trigger(ev);
            IntraverseEvent otherEvent = new();

            // WHEN
            this.eventModuleControllerMock.Raise(e => e.OnEventUpdated += null, otherEvent);

            // THEN
            Assert.AreEqual(1 + 2, node.Outputs.Count);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[2].Type);
        }

        [Test]
        public void OnDelete()
        {
            // GIVEN
            ReceivedEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new();
            node.Inputs[0].Trigger(ev);
            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.OnDelete();
            ev.Called(new());

            // THEN
            Assert.IsFalse(outputTrigger);
        }
    }
}