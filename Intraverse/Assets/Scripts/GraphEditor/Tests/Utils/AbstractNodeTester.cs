using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Moq;
using System;

namespace Intraverse.GraphEditor.TestUtils
{
    public abstract class AbstractNodeTester : AbstractGraphTester
    {
        protected const ulong DEFAULT_GRAPH_ID = 10;

        protected Mock<IGraphController> graphControllerMock;

        protected Mock<IInternalGraphEditorController> controllerMock;

        protected Mock<IServiceProvider> serviceProviderMock;

        protected Mock<IRemoteGraphRunner> remoteGraphRunnerMock;

        public override void SetUp()
        {
            base.SetUp();

            this.remoteGraphRunnerMock = new();

            this.serviceProviderMock = new();
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IEventController))).Returns(this.eventModuleControllerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IInternalEventController))).Returns(this.eventModuleControllerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IRemoteGraphRunner))).Returns(this.remoteGraphRunnerMock.Object);

            this.controllerMock = new();
            this.controllerMock.Setup(c => c.ServiceProvider).Returns(this.serviceProviderMock.Object);

            this.graphControllerMock = new Mock<IGraphController>();
            this.graphControllerMock.Setup(g => g.Graph).Returns(new Common.Model.Graph() { Id = DEFAULT_GRAPH_ID });
            this.graphControllerMock.Setup(g => g.Logger).Returns(this.loggerMock.Object);
            this.graphControllerMock.Setup(g => g.Controller).Returns(this.controllerMock.Object);
        }
    }
}
