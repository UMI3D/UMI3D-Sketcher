using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Controller.Node.Event;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Controller.Node.Event
{
    [TestOf(typeof(SendEventNode))]
    public class Test_SendEventNode : AbstractNodeTester
    {
        public override void SetUp()
        {
            base.SetUp();
            this.graphControllerMock.Setup(c => c.Context).Returns(true);
        }

        #region SetEvent

        [Test]
        public void SetEvent_Valid()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            List<(Type type, string name)> awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                    (typeof(object), "object"),
                    (typeof(float), "float"),
                };
            IntraverseEvent ev = new() { awaitedValues = awaitedValues };

            // WHEN
            node.Inputs[1].Trigger(ev);

            // THEN
            Assert.AreEqual(2 + awaitedValues.Count, node.Inputs.Count);
            for (int i = 0; i < awaitedValues.Count; i++)
            {
                Assert.AreEqual(awaitedValues[i].type.AssemblyQualifiedName, node.Inputs[2 + i].Type);
                Assert.AreEqual(awaitedValues[i].name, node.Inputs[2 + i].Name);
            }
        }

        [Test]
        public void SetEvent_Null()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(null);

            // THEN
            Assert.AreEqual(2, node.Inputs.Count);
        }

        #endregion

        #region OnEventUpdated

        [Test]
        public void OnEventUpdated_CurrentEvent()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            List<(Type type, string name)> awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                    (typeof(object), "object"),
                    (typeof(float), "float"),
                };
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(int), "int"),
                    (typeof(bool), "b"),
                }
            };
            node.Inputs[1].Trigger(ev);
            ev.awaitedValues = awaitedValues;

            // WHEN
            this.eventModuleControllerMock.Raise(e => e.OnEventUpdated += null, ev);

            // THEN
            Assert.AreEqual(2 + awaitedValues.Count, node.Inputs.Count);
            for (int i = 0; i < awaitedValues.Count; i++)
            {
                Assert.AreEqual(awaitedValues[i].type.AssemblyQualifiedName, node.Inputs[2 + i].Type);
                Assert.AreEqual(awaitedValues[i].name, node.Inputs[2 + i].Name);
            }
        }

        [Test]
        public void OnEventUpdated_OtherEvent()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            List<(Type type, string name)> awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                    (typeof(object), "object"),
                    (typeof(float), "float"),
                };
            IntraverseEvent ev = new()
            {
                awaitedValues = awaitedValues
            };
            node.Inputs[1].Trigger(ev);
            IntraverseEvent otherEv = new();

            // WHEN
            this.eventModuleControllerMock.Raise(e => e.OnEventUpdated += null, otherEv);

            // THEN
            Assert.AreEqual(2 + awaitedValues.Count, node.Inputs.Count);
            for (int i = 0; i < awaitedValues.Count; i++)
            {
                Assert.AreEqual(awaitedValues[i].type.AssemblyQualifiedName, node.Inputs[2 + i].Type);
                Assert.AreEqual(awaitedValues[i].name, node.Inputs[2 + i].Name);
            }
        }

        #endregion

        #region UpdateEvent

        [Test]
        public void UpdateEvent_DeleteLink()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            List<(Type type, string name)> awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                    (typeof(object), "object"),
                    (typeof(float), "float"),
                };
            IntraverseEvent ev = new() { awaitedValues = awaitedValues };
            node.Inputs[1].Trigger(ev);
            node.Inputs[2 + 3].Links.Add(new());
            for (int i = 2; i < node.Inputs.Count; i++)
            {
                node.Inputs[i].Id = (ulong)i;
            }

            // THEN
            IntraverseEvent newEv = new()
            {
                awaitedValues = new()
                {
                    (typeof(int), "string"),
                    (typeof(string), "int"),
                }
            };
            node.Inputs[1].Trigger(newEv);

            // THEN
            Assert.AreEqual(2 + newEv.awaitedValues.Count, node.Inputs.Count);
            for (int i = 0; i < newEv.awaitedValues.Count; i++)
            {
                Assert.AreEqual(newEv.awaitedValues[i].valueType.AssemblyQualifiedName, node.Inputs[2 + i].Type);
                Assert.AreEqual(newEv.awaitedValues[i].name, node.Inputs[2 + i].Name);
            }

            this.controllerMock.Verify(c => c.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Once());
            this.graphControllerMock.Verify(g => g.Unregister(It.IsAny<ulong>()), Times.Exactly(awaitedValues.Count - newEv.awaitedValues.Count));
        }

        #endregion

        #region SendEvent

        [Test]
        public void SendEvent()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            IntraverseEvent ev = new()
            {
                awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                }
            };
            List<object> parameters = null;
            ev.OnInvoke += (param) => parameters = param;
            string str = "Test";
            int nb = 2;
            node.Inputs[1].Trigger(ev);
            node.Inputs[2].Trigger(str);
            node.Inputs[3].Trigger(nb);
            bool outputTrigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsNotNull(parameters);
            Assert.AreEqual(str, parameters[0]);
            Assert.AreEqual(nb, parameters[1]);
            Assert.IsTrue(outputTrigger);
        }

        #endregion

        #region On Delete

        [Test]
        public void OnDelete()
        {
            // GIVEN
            SendEventNode node = new(this.graphControllerMock.Object);
            List<(Type type, string name)> awaitedValues = new()
                {
                    (typeof(string), "str"),
                    (typeof(int), "int"),
                    (typeof(object), "object"),
                    (typeof(float), "float"),
                };
            IntraverseEvent ev = new()
            {
                awaitedValues = awaitedValues
            };
            node.Inputs[1].Trigger(ev);
            ev.awaitedValues = new()
            {
                (typeof(int), "int"),
                (typeof(bool), "b"),
            };
            node.OnDelete();

            // WHEN
            this.eventModuleControllerMock.Raise(e => e.OnEventUpdated += null, ev);

            // THEN
            Assert.AreEqual(2 + awaitedValues.Count, node.Inputs.Count);
            for (int i = 0; i < awaitedValues.Count; i++)
            {
                Assert.AreEqual(awaitedValues[i].type.AssemblyQualifiedName, node.Inputs[2 + i].Type);
                Assert.AreEqual(awaitedValues[i].name, node.Inputs[2 + i].Name);
            }
        }

        #endregion
    }
}