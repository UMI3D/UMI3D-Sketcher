using Intraverse.GraphEditor.Controller.Node.Flow;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Controller.Node.Flow
{
    [TestOf(typeof(YieldNode))]
    public class Test_YieldNode : AbstractNodeTester
    {
        [Test]
        public void DefineNode()
        {
            // GIVEN
            YieldNode node = new(this.graphControllerMock.Object);

            // THEN
            Assert.IsNotEmpty(node.Node.Tooltip);
        }

        [Test]
        public async Task Execute()
        {
            // GIVEN
            YieldNode node = new(this.graphControllerMock.Object);
            bool triggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => triggered = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(triggered);
            await Task.Yield();
            await Task.Yield();
            Assert.IsTrue(triggered);
        }
    }
}