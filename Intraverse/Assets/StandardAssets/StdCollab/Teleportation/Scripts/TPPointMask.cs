using umi3d.edk;
using UnityEngine;

public class TPPointMask : MonoBehaviour
{

    public UMI3DAbstractNode node = null;

    private void OnTriggerExit(Collider other)
    {
        if (other.tag.Equals("Head"))
        {
            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(node.objectActive.SetValue(true));

            TransactionHelper.Dispatch(transaction);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag.Equals("Head"))
        {
            Transaction transaction = TransactionHelper.Create(true);

            transaction.AddIfNotNull(node.objectActive.SetValue(false));

            TransactionHelper.Dispatch(transaction);
        }
    }

}
