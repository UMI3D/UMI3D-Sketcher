using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller.Node.UtilityList
{
    [TestOf(typeof(DoNode))]
    public class Test_DoNode : AbstractNodeTester
    {
        [Test]
        public void SetList()
        {
            // GIVEN
            DoNode node = new(this.graphControllerMock.Object);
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
        }

        [Test]
        public void Compute()
        {
            DoNode node = new(this.graphControllerMock.Object);
            List<int> list = new() { 1, 2, 3 };
            node.Inputs[1].Trigger(list);

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);
            object computed = null;
            node.Outputs[1].AddValueOutputListener(v => computed = v);
            int nbStep = 0;
            int currentElement = 0;
            List<int> elements = new();
            node.Outputs[2].AddTriggerOutputListener(() =>
            {
                elements.Add(currentElement * 2);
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
            Assert.AreEqual(list.Count, elements.Count);
            List<object> res = (List<object>)computed;
            Assert.AreEqual(list.Count, res.Count);
            for (int i = 0; i < list.Count; i++)
            {
                Assert.AreEqual(2 * list[i], elements[i]);
                Assert.AreEqual(list[i], res[i]);
            }
        }
    }
}

