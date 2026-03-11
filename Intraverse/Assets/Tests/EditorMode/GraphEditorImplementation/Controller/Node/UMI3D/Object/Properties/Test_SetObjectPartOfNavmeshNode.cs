using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.Properties;
using NUnit.Framework;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    [TestOf(typeof(SetObjectPartOfNavmeshNode))]
    public class Test_SetObjectPartOfNavmeshNode : AbstractSetObjectPropertyNodeTester<bool>
    {
        protected override AbstractNodeController CreateNode()
            => new SetObjectPartOfNavmeshNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

        protected override UMI3DAsyncProperty<bool> GetProperty(UMI3DModel node) => node.objectPartOfNavmesh;

        protected override bool GetValueToSet() => true;
    }
}
