using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Controller.Node.UtilityList
{
    [TestOf(typeof(WhereNode))]
    public class Test_WhereNode : AbstractNodeTester
    {
        [Test]
        public void SetList()
        {
            // GIVEN
            WhereNode node = new(this.graphControllerMock.Object);
            List<string> list = new();
            GraphAnchor anchor = new()
            {
                AnchorType = AnchorType.ValueOut,
                Type = list.GetType().AssemblyQualifiedName
            };

            // WHEN
            node.Inputs[1].CanLink(anchor, node.Inputs[1]);
            node.Inputs[1].NotifyLinkCreated(new GraphLink());
            node.Inputs[1].Trigger(list);

            // THEN
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[3].Type);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[3].Type);
        }

        [Test]
        public void Compute()
        {
            WhereNode node = new(this.graphControllerMock.Object);
            List<int> list = new() { 1, 2, 3 };
            node.Inputs[1].Trigger(list);

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);
            object computed = null;
            node.Outputs[1].AddValueOutputListener(v => computed = v);
            int nbStep = 0;
            int currentElement = 0;
            node.Outputs[2].AddTriggerOutputListener(() =>
            {
                node.Inputs[3].Trigger(currentElement >= 2);
                node.Inputs[2].Trigger(null);
            });
            node.Outputs[3].AddValueOutputListener((v) =>
            {
                currentElement = (int)v;
            });
            node.Outputs[4].AddValueOutputListener((v) =>
            {
                nbStep = (int)v;
            });

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(outputTriggered);
            Assert.IsNotNull(computed);
            Assert.AreEqual(typeof(List<object>), computed.GetType());
            Assert.AreEqual(list.Count - 1, nbStep);
            List<object> res = (List<object>)computed;
            List<int> expected = list.Where(elt => elt >= 2).ToList();
            Assert.AreEqual(expected.Count, res.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }
        }
    }
}

