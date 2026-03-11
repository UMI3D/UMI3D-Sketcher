using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        [Test]
        public void ResetGlobalVariables()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            int nbVariables = 5;
            for (int i = 0; i < nbVariables; i++)
            {
                _ = controller.CreateVariable(0, new()
                {
                    GraphVariableType = GraphVariableType.Variable,
                    Name = "Global",
                    Type = typeof(string).AssemblyQualifiedName
                }, string.Empty);
            }

            int nbVariableReset = 0;
            controller.SubscribeOnGlobalVariableChanged((varId, value) => nbVariableReset++);

            // WHEN
            controller.ResetGlobalVariableValues();

            // THEN
            Assert.AreEqual(nbVariables, nbVariableReset);
        }
    }
}