using Intraverse.GraphEditor.Controller.Node.UtilityString;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Controller.Node.UtilityString
{
    [TestOf(typeof(SplitStringNode))]
    public class Test_SplitStringNode : AbstractNodeTester
    {
        [Test]
        public void Set_Null_Null()
        {
            // GIVEN
            SplitStringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);
            node.Inputs[1].Trigger(null);

            // THEN
            Assert.AreEqual(string.Empty, node.Outputs[0].Value);
        }

        [Test]
        public void Set_Null_String()
        {
            // GIVEN
            SplitStringNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(null);
            node.Inputs[1].Trigger("Sep");

            // THEN
            Assert.AreEqual(string.Empty, node.Outputs[0].Value);
        }

        [Test]
        public void Set_String_Null()
        {
            // GIVEN
            SplitStringNode node = new(this.graphControllerMock.Object);

            var expected = new List<string> { "Aaa", "Bbbb" };
            string separator = "Sep";
            string value = expected.Aggregate((current, next) => current + separator + next);

            // WHEN
            node.Inputs[0].Trigger(value);
            node.Inputs[1].Trigger(null);

            // THEN
            Assert.AreEqual(value, node.Outputs[0].Value);
        }

        [Test]
        public void Set_String_String()
        {
            // GIVEN
            SplitStringNode node = new(this.graphControllerMock.Object);

            var expected = new List<string> { "Aaa", "Bbbb" };
            string separator = "Sep";
            string value = expected.Aggregate((current, next) => current + separator + next);

            // WHEN
            node.Inputs[0].Trigger(value);
            node.Inputs[1].Trigger(separator);

            // THEN

            List<string> result = node.Outputs[0].TryConvertValue<IEnumerable<string>>().ToList();

            Assert.AreEqual(expected.Count, result.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i], result[i]);
            }
        }
    }
}
