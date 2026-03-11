using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.Properties;
using NUnit.Framework;
using umi3d.edk;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    [TestOf(typeof(SetObjectTraversableNode))]
    public class Test_SetObjectTraversableNode : AbstractSetObjectPropertyNodeTester<bool>
    {
        protected override AbstractNodeController CreateNode()
            => new SetObjectTraversableNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

        protected override UMI3DAsyncProperty<bool> GetProperty(UMI3DModel node) => node.objectTraversable;

        protected override bool GetValueToSet() => false;
    }
}

