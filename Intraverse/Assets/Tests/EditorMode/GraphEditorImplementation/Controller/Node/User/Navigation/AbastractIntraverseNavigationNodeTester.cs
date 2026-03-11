using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Intraverse.Tests.GraphEditorImplementation.Controller.Node;
using Moq;
using umi3d.edk;
using UnityEngine;

public class AbastractIntraverseNavigationNodeTester : AbstractIntraverseNodeTester
{
    protected UMI3DEnvironment environmentFake;
    protected Mock<IUMI3DServer> umi3dServerMock;
    protected Mock<ITransactionDispatcher> transactionDispatcherMock;

    public override void SetUp()
    {
        base.SetUp();
        this.environmentFake = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
        _ = UMI3DEnvironment.Instance; // cannot always inject mock and init method is not always public
        this.umi3dServerMock = new();
        this.transactionDispatcherMock = new();
    }

    public override void TearDown()
    {
        base.TearDown();
        UnityEngine.Object.DestroyImmediate(this.environmentFake.gameObject);
    }
}
