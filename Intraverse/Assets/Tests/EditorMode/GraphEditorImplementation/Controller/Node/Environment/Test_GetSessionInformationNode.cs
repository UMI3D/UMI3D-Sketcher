using Intraverse.GraphEditor.Implementation.Controller.Node.Environment;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Environment
{
    [TestOf(typeof(GetSessionInformationNode))]
    public class Test_GetSessionInformationNode : AbstractIntraverseNodeTester
    {
        private const int DEFAULT_WORLD_ID = 22;

        private const string DEFAULT_PLACE_ID = "Test Place ID";

        private const int DEFAULT_ORGANIZATION_ID = 4;

        private const int DEFAULT_NOT_VALID_ID = -1;

        public override void SetUp()
        {
            base.SetUp();

            DTMWorldController.WorldId = DEFAULT_WORLD_ID;
            DTMWorldController.VirtualPlaceInstanceGuid = DEFAULT_PLACE_ID;
            DTMWorldController.OrganizationId = DEFAULT_ORGANIZATION_ID;
        }

        public override void TearDown()
        {
            base.TearDown();

            DTMWorldController.VirtualPlaceInstanceGuid = string.Empty;
            DTMWorldController.OrganizationId = DTMWorldController.WorldId = DEFAULT_NOT_VALID_ID;
        }

        [Test]
        public void CreateAndGet()
        {
            // GIVEN
            GetSessionInformationNode node = new(this.graphControllerMock.Object);

            // THEN
            Assert.AreEqual(DEFAULT_WORLD_ID, node.Outputs[0].Value);
            Assert.AreEqual(DEFAULT_PLACE_ID, node.Outputs[1].Value);
            Assert.AreEqual(DEFAULT_ORGANIZATION_ID, node.Outputs[2].Value);
        }
    }
}
