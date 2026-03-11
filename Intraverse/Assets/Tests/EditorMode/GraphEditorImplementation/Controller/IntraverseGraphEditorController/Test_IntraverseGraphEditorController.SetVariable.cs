using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Implementation.Controller;
using Moq;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    public partial class Test_IntraverseGraphEditorController
    {
        [Test]
        public void SetVariable_LaunchParameter()
        {
            // GIVEN
            IGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object,
                this.serviceProviderMock.Object);
            GraphVariable variable = controller.CreateVariable(0, new() { Type = typeof(string).AssemblyQualifiedName }, string.Empty);

            // WHEN
            GraphVariable newVariable = new(variable) { IsLaunchParameter = true };
            controller.SetVariable(0, newVariable);

            // THEN
            this.parametersManager.Verify(p => p.AddRequiredParameter(It.IsAny<Parameter>()), Times.Once());

            // WHEN
            GraphVariable newVariable2 = new(newVariable) { IsLaunchParameter = false };
            controller.SetVariable(0, newVariable2);

            // THEN
            this.parametersManager.Verify(p => p.RemoveRequiredParameter(It.IsAny<Parameter>()), Times.Once());
        }
    }
}