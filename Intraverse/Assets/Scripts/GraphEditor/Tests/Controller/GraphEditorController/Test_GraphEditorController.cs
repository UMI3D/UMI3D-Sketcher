using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;

namespace Controller
{
    [TestOf(typeof(GraphEditorController))]
    public partial class Test_GraphEditorController : AbstractGraphTester
    {
        private Mock<IServiceProvider> serviceProviderMock;

        public override void SetUp()
        {
            base.SetUp();

            this.serviceProviderMock = new();
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IInternalEventController))).Returns(this.eventModuleControllerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IEventController))).Returns(this.eventModuleControllerMock.Object);
        }
    }
}
