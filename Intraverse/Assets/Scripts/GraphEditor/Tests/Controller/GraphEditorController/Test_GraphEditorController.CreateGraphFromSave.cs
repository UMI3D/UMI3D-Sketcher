using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void CreateGraphFromSave_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            bool onCreated = false;
            Graph created = null;
            controller.OnGraphCreated += (g) => { onCreated = true; created = g; };

            // WHEN
            controller.CreateGraphFromSave(new Graph()
            {
                Name = "Test"
            });

            // THEN
            Assert.IsTrue(onCreated);
            Assert.AreEqual("Test", created.Name);
        }
    }
}