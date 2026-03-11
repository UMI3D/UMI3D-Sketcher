using umi3d.edk;
using UnityEngine;

public class AirLeakPosition : MonoBehaviour
{
    private UMI3DAbstractNode node = null;

    private void Start()
    {
        node = GetComponent<UMI3DAbstractNode>();
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 v = transform.parent.lossyScale;
        if (v.x != 0 && v.y != 0 && v.z != 0) v = new Vector3(1 / v.x, 1 / v.y, 1 / v.z);

        transform.localScale = v;

        Transaction transaction = TransactionHelper.Create(false);

        transaction.AddIfNotNull(node?.objectScale.SetValue(transform.localScale));
        transform.rotation = Quaternion.identity;
        transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));

        TransactionHelper.Dispatch(transaction);
    }
}
