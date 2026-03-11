using umi3d.edk;
using UnityEngine;

public class LockVentouse : MonoBehaviour
{
    private UMI3DAbstractNode node = null;

    [SerializeField] private float duration = 2f;
    [SerializeField] private float angle = 360f;
    public bool isPlay => step == 1;
    public bool finished => step == 2;

    private int step = 0;
    private float T0 = 0f;

    public Vector3 axe = new Vector3(0, 0, 1);
    private Quaternion startingRotation;

    public void SaveInitialValue()
    {
        startingRotation = transform.localRotation;
        node = GetComponent<UMI3DAbstractNode>();
    }

    public void Run()
    {
        T0 = Time.realtimeSinceStartup;
        step = 1;
    }

    public void Stop()
    {
        step = 2;
        transform.localRotation = startingRotation;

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
                transform.Rotate(axe, Time.deltaTime * (angle / duration), Space.Self);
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
