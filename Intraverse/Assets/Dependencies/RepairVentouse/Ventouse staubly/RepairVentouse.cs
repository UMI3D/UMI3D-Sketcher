using System.Collections;
using umi3d.edk;
using UnityEngine;

public class RepairVentouse : MonoBehaviour
{
    public UnlockVentouse unlockVentouse;
    public RemoveVentouse removeVentouse;
    public PutVentouse putVentouse;
    public LockVentouse lockVentouse;
    private bool isRunning = false;

    public void OnPick(UMI3DUser user)
    {
        if (!isRunning)
            StartCoroutine(AnimateVentouse());
    }

    private IEnumerator AnimateVentouse()
    {
        isRunning = true;

        removeVentouse?.SaveInitialValues();
        putVentouse?.SaveInitialValues();
        lockVentouse?.SaveInitialValue();

        unlockVentouse?.Run();
        yield return new WaitWhile(() => ((unlockVentouse != null) ? unlockVentouse.isPlay : false));
        removeVentouse?.Run1();
        yield return new WaitWhile(() => ((removeVentouse != null) ? removeVentouse.isPlay : false));
        yield return new WaitForSeconds(1f);
        putVentouse?.Run1();
        yield return new WaitWhile(() => ((putVentouse != null) ? putVentouse.isPlay : false));
        lockVentouse?.Run();

        isRunning = false;
    }
}
