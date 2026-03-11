using System.Collections.Generic;
using System.Linq;
using umi3d.edk;

public static class TransactionHelper
{
    public static Transaction Create(bool reliable)
    {
        return new Transaction() { reliable = reliable };
    }

    public static void DispatchAsTransaction(IEnumerable<Operation> operations, bool reliable = true)
    {
        if (operations is null || operations.All(x => x is null))
            return;

        Transaction transaction = new Transaction(reliable);
        transaction.AddIfNotNull(operations);
        transaction.Dispatch();
    }

    public static void Dispatch(this Transaction transaction)
    {
        if (transaction != null && transaction.Count() > 0) UMI3DServer.Dispatch(transaction);
    }
}