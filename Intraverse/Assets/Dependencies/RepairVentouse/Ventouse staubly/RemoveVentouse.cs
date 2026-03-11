using umi3d.edk;
using UnityEngine;

public class RemoveVentouse : MonoBehaviour
{
    private UMI3DAbstractNode node = null;

    [SerializeField] private float duration1 = 1f;
    [SerializeField] private float duration2 = 1f;
    [SerializeField] private float angle1 = 30f;
    [SerializeField] private float distance2 = 0.1f;
    private int step = 0;
    private float T0 = 0f;
    private float T1 = 0f;

    public bool isPlay => step > 0 && step < 4;
    public bool finished => step == 4;

    public Vector3 axe = new Vector3(0, 0, 1);
    private Vector3 startPosition;
    private Quaternion startRotation;

    public void SaveInitialValues()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        node = GetComponent<UMI3DAbstractNode>();
    }

    public void Run1()
    {
        T0 = Time.realtimeSinceStartup;
        step = 1;
    }

    public void Run2()
    {
        T1 = Time.realtimeSinceStartup;
        step = 2;

        transform.localRotation = startRotation;
        transform.Rotate(axe, -angle1);
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));

        transform.localPosition = startPosition;
        transaction.AddIfNotNull(node?.objectPosition.SetValue(transform.localPosition));

        TransactionHelper.Dispatch(transaction);
    }

    public void Stop()
    {
        step = 4;

        transform.localRotation = startRotation;
        transform.Rotate(axe, -angle1);
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));

        transform.localPosition = startPosition;
        transform.Translate(axe * (-distance2), Space.Self);
        transaction.AddIfNotNull(node?.objectPosition.SetValue(transform.localPosition));

        TransactionHelper.Dispatch(transaction);
    }

    private void Update()
    {
        if (step == 0)
        {

        }

        if (step == 1 && Time.realtimeSinceStartup - T0 < duration1)
        {
            if (duration1 > 0)
            {
                transform.Rotate(axe, -Time.deltaTime * (angle1 / duration1), Space.Self);
                Transaction transaction = TransactionHelper.Create(false);
                transaction.AddIfNotNull(node?.objectRotation.SetValue(transform.localRotation));
                TransactionHelper.Dispatch(transaction);
            }
        }
        else if (step == 1 && Time.realtimeSinceStartup - T0 >= duration1)
        {
            Run2();
        }
        else if (step == 2 && Time.realtimeSinceStartup - T1 < duration2)
        {
            if (duration2 > 0)
            {
                transform.Translate(axe * (-Time.deltaTime * distance2 / duration2), Space.Self);
                Transaction transaction = TransactionHelper.Create(false);
                transaction.AddIfNotNull(node?.objectPosition.SetValue(transform.localPosition));
                TransactionHelper.Dispatch(transaction);
            }
        }
        else if (step == 2 && Time.realtimeSinceStartup - T1 >= duration2)
            Stop();
    }
}
