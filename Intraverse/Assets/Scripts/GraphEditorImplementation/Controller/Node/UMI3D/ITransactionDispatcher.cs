using System.Collections.Generic;
using umi3d.edk;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d
{
    public interface ITransactionDispatcher
    {
        void AddIfNotNull(Operation operation, bool reliable);

        void AddIfNotNull(IEnumerable<Operation> operations, bool reliable);
    }
}