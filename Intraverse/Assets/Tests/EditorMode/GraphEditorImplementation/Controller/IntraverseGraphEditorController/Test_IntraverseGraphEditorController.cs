using DigitalTwinMaker;
using Intraverse.Back.Portal;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Intraverse.GraphEditor.Implementation.Controller;
using Moq;
using NUnit.Framework;
using System;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    [TestOf(typeof(IntraverseGraphEditorController))]
    public partial class Test_IntraverseGraphEditorController
    {
        private Mock<IIntraverseLogger> logger;
        private Mock<ITransactionDispatcher> transactionDispatcher;
        private Mock<IParametersManager> parametersManager;
        private Mock<IPortalAuthenticator> authenticator;
        private Mock<IServiceProvider> serviceProviderMock;
        private Mock<IInternalEventController> eventModuleControllerMock;

        [SetUp]
        public void Setup()
        {
            this.logger = new();
            this.transactionDispatcher = new();
            this.parametersManager = new();
            this.authenticator = new();
            this.eventModuleControllerMock = new();
            this.serviceProviderMock = new();
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IInternalEventController))).Returns(this.eventModuleControllerMock.Object);
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IEventController))).Returns(this.eventModuleControllerMock.Object);

            GraphEditor.Common.GraphEditor.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            GraphEditor.Common.GraphEditor.Clear();
        }
    }
}
