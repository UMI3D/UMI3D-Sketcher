using umi3d.edk;
using UnityEngine;

public class UnlockVentouse : MonoBehaviour
{
    private UMI3DAbstractNode node = null;

    [SerializeField] private float duration = 2f;
    [SerializeField] private float angle = 360f;
    public bool isPlay => step == 1;
    public bool finished => step == 2;

    private int step = 0;
    private float T0 = 0f;

    public Vector3 axe = new Vector3(0, 0, 1);

    public void Run()
    {
        T0 = Time.realtimeSinceStartup;
        step = 1;

        node = GetComponent<UMI3DAbstractNode>();
    }

    public void Stop()
    {
        step = 2;
        transform.Rotate(axe, -angle, Space.Self);
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));
        TransactionHelper.Dispatch(transaction);
    }

    private void Update()
    {
        if (step == 0)
        {

        }

        if (step == 1 && Time.realtimeSinceStartup - T0 < duration)
        {
            if (duration > 0)
            {
                Transaction transaction = TransactionHelper.Create(false);
                transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));
                TransactionHelper.Dispatch(transaction);
            }
        }
        else if (step == 1 && Time.realtimeSinceStartup - T0 >= duration)
        {
            Stop();
        }
    }
}
