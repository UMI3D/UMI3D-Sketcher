using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.Utility
{
    [TestOf(typeof(TryCastNode))]

    public class Test_TryCastNode : AbstractNodeTester
    {
        [Test]
        public void ValidTypes()
        {
            Dictionary<string, string>.ValueCollection types = TryCastNode.availableTypes.Values;

            foreach (string typeName in types)
            {
                Assert.IsNotNull(System.Type.GetType(typeName), $"Type {typeName} could not be found.");
            }
        }

        [Test]
        public void TryCast_Valid()
        {
            // WHEN
            TryCastNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger("Graph Instance");
            object value = new Mock<IGraphController>().Object;
            node.Inputs[2].Trigger(value);

            bool okTrigger = false;
            bool errorTrigger = false;
            object res = null;
            node.Outputs[0].AddTriggerOutputListener(() => okTrigger = true);
            node.Outputs[1].AddValueOutputListener((o) => res = o);
            node.Outputs[2].AddTriggerOutputListener(() => errorTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(okTrigger);
            Assert.IsFalse(errorTrigger);
            Assert.AreEqual(value, res);
        }

        [Test]
        public void TryCast_TypeNotSet()
        {
            // WHEN
            TryCastNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(string.Empty);
            object value = new Mock<IGraphController>().Object;
            node.Inputs[2].Trigger(value);

            bool okTrigger = false;
            bool errorTrigger = false;
            object res = null;
            node.Outputs[0].AddTriggerOutputListener(() => okTrigger = true);
            node.Outputs[1].AddValueOutputListener((o) => res = o);
            node.Outputs[2].AddTriggerOutputListener(() => errorTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(okTrigger);
            Assert.IsTrue(errorTrigger);
            Assert.IsNull(res);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void TryCast_NotMatchingType()
        {
            // WHEN
            TryCastNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger("Graph Instance");
            object value = "Not a graph instance";
            node.Inputs[2].Trigger(value);

            bool okTrigger = false;
            bool errorTrigger = false;
            object res = null;
            node.Outputs[0].AddTriggerOutputListener(() => okTrigger = true);
            node.Outputs[1].AddValueOutputListener((o) => res = o);
            node.Outputs[2].AddTriggerOutputListener(() => errorTrigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(okTrigger);
            Assert.IsTrue(errorTrigger);
            Assert.IsNull(res);
        }

        [Test]
        public void SetType()
        {
            // WHEN
            TryCastNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger("Graph Instance");

            // THEN
            Assert.AreEqual(typeof(IGraphController).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        [Test]
        public void SetType_RemoveLinks()
        {
            // WHEN
            TryCastNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger("Graph Instance");

            // WHEN
            node.Outputs[1].Links.Add(new GraphLink()
            {
                Id = 99
            });
            node.Inputs[1].Trigger("String");

            // THEN
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[1].Type);
            this.controllerMock.Verify(c => c.DeleteLink(DEFAULT_GRAPH_ID, 99), Times.Once);
        }
    }
}