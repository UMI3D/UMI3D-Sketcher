using Intraverse.GraphEditor.Implementation;
using Intraverse.GraphEditor.Implementation.Controller;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    public partial class Test_IntraverseGraphEditorController
    {
        const string DUMMY_DATA = "DummyData";

        class DummyService
        {
            public string GetData() => DUMMY_DATA;
        }

        [Test]
        public void Services()
        {
            ServiceCollection services = new();
            services.AddSingleton<DummyService>();

            // GIVEN
            IIntraverseGraphEditorController controller = new IntraverseGraphEditorController(this.transactionDispatcher.Object,
                this.parametersManager.Object,
                this.logger.Object,
                this.authenticator.Object, services.BuildServiceProvider());

            // WHEN
            DummyService service = controller.ServiceProvider.GetService<DummyService>();

            // THEN
            Assert.IsNotNull(service);
            Assert.AreEqual(DUMMY_DATA, service.GetData());
        }
    }
}
