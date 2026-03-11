namespace Intraverse.GraphEditor.Controller.Node.Umi3d
{
    public abstract class AbstractUMI3DNodeController : AbstractNodeController
    {
        protected ITransactionDispatcher TransactionDispatcher { get; }

        protected AbstractUMI3DNodeController(IGraphController controller,
            ITransactionDispatcher transactionDispatcher) : base(controller)
        {
            this.TransactionDispatcher = transactionDispatcher;
        }
    }
}
