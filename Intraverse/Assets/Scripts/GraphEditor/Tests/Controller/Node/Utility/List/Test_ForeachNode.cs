using Intraverse.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestOf(typeof(ForeachNode))]
    public class Test_ForeachNode : AbstractNodeTester
    {
        [Test]
        public void SetList()
        {
            // GIVEN
            ForeachNode node = new(this.graphControllerMock.Object);
            List<string> list = new();
            GraphAnchor anchor = new()
            {
                Id = 1,
                AnchorType = AnchorType.ValueOut,
                Type = list.GetType().AssemblyQualifiedName
            };
            EntityCollection<GraphEntity> collection = new();
            anchor.Id = collection.Register(anchor);
            this.graphControllerMock.Setup(g => g.Entities).Returns(collection);

            // WHEN
            node.Inputs[1].CanLink(anchor, node.Inputs[1]);
            node.Inputs[1].NotifyLinkCreated(new GraphLink() { From = anchor.Id });
            node.Inputs[1].Trigger(list);

            // THEN
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[2].Type, node.Outputs[2].Name);
        }

        [Test]
        public void SetNotAList()
        {
            // GIVEN
            ForeachNode node = new(this.graphControllerMock.Object);
            GraphAnchor anchor = new()
            {
                Id = 1,
                AnchorType = AnchorType.ValueOut,
                Type = typeof(string).AssemblyQualifiedName
            };
            EntityCollection<GraphEntity> collection = new();
            anchor.Id = collection.Register(anchor);
            this.graphControllerMock.Setup(g => g.Entities).Returns(collection);

            // WHEN
            node.Inputs[1].CanLink(anchor, node.Inputs[1]);
            node.Inputs[1].NotifyLinkCreated(new GraphLink() { From = anchor.Id });
            node.Inputs[1].Trigger(string.Empty);

            // THEN
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[2].Type);
        }

        [Test]
        public void SetList_ThenDeleteLink()
        {
            // GIVEN
            ForeachNode node = new(this.graphControllerMock.Object);
            List<string> list = new();
            GraphAnchor anchor = new()
            {
                Id = 1,
                AnchorType = AnchorType.ValueOut,
                Type = list.GetType().AssemblyQualifiedName
            };
            EntityCollection<GraphEntity> collection = new();
            anchor.Id = collection.Register(anchor);
            this.graphControllerMock.Setup(g => g.Entities).Returns(collection);
            node.Inputs[1].CanLink(anchor, node.Inputs[1]);
            node.Inputs[1].NotifyLinkCreated(new GraphLink() { From = anchor.Id });
            node.Inputs[1].Trigger(list);

            // THEN
            node.Inputs[1].NotifyLinkDeleted();

            // THEN
            Assert.AreEqual(typeof(object).AssemblyQualifiedName, node.Outputs[2].Type, node.Outputs[2].Name);
        }

        [Test]
        public void Foreach()
        {
            // GIVEN
            ForeachNode node = new(this.graphControllerMock.Object);
            List<int> list = new() { 1, 2, 3 };
            node.Inputs[1].Trigger(list);
            bool outputTriggered = false;
            node.Outputs[1].AddTriggerOutputListener(() => outputTriggered = true);
            int nbStepsTriggered = 0;
            int currentCount = 0;
            List<int> parameters = new();
            node.Outputs[0].AddTriggerOutputListener(() =>
            {
                nbStepsTriggered++;
                Assert.AreEqual(nbStepsTriggered - 1, currentCount);
                Assert.AreEqual(list[currentCount], parameters[currentCount]);
            });
            node.Outputs[2].AddValueOutputListener(v => parameters.Add((int)v));
            node.Outputs[3].AddValueOutputListener(v => currentCount = (int)v);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(list.Count, parameters.Count);
            Assert.AreEqual(list.Count, currentCount + 1);
            Assert.IsTrue(outputTriggered);
            for (int i = 0; i < list.Count; i++)
            {
                Assert.AreEqual(list[i], parameters[i]);
            }
        }

        [Test]
        public void Foreach_NotAList()
        {
            // GIVEN
            ForeachNode node = new(this.graphControllerMock.Object);
            float value = 4f;
            node.Inputs[1].Trigger(value);
            bool outputTriggered = false;
            node.Outputs[1].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            Assert.IsNull(node.Outputs[2].Value);
            Assert.AreEqual(0, node.Outputs[4].Value);
        }
    }
}
