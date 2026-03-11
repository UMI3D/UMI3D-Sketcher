# Send transaction from nodes

Nodes are single units. This can lead to some network issues.

![Two nodes which send two transactions](img/node-transaction-order.png)

In this example, the graph has two nodes, both of which send network transactions. The *Set Position* node sends a single transaction containing one operation to set an object's position,
while the *Set Object Active* node sends a transaction with one operation to adjust an object's visibility. However, because two transactions are sent, we cannot guarantee that
these transactions will reach each user in the same order. This is not a guarantee provided by the UMI3D SDK. This behavior can be problematic, as Sketcher users design a sequential
set of actions and expect these actions to be executed in the same order.

To overcome this issue, all Intraverse nodes which send UMI3D transactions do not inherit from `AbstractNodeController` but from
`AbstractUMI3DNodeController`. This class provides a `AbstractUMI3DNodeController.TransactionDispatcher` member of type `ITransactionDispatcher`.
This dispatcher stores all operations sent during the same frame and at this end of the frame concatenate them in the same order. Then it sent these
operations in a single transaction.
`ITransactionDispatcher` provides two methods :

- `void AddIfNotNull(Operation operation, bool reliable)`
- `void AddIfNotNull(IEnumerable<Operation> operations, bool reliable)`

The transaction generated is reliable if one of the operation added during the frame is reliable.

You should use `AbstractUMI3DNodeController` instead of `AbstractNodeController` if your node sends UMI3D transactions.