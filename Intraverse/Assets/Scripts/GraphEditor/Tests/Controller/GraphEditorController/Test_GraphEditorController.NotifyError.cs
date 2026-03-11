using Intraverse.GraphEditor.Controller;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void NotifyError()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            string errorMessage = "Error";

            // WHEN
            controller.NotifyError(errorMessage);

            // THEN
            this.loggerMock.Verify(l => l.LogError(errorMessage, false));
        }
    }
}
