using System.Collections;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

public class Teleporter : MonoBehaviour
{

    public Transform spawnPosition;

    protected virtual void Start()
    {
        //UMI3D.OnUserCreate.AddListener((user) => { StartCoroutine( TeleportWithDelay(user,2f)); });
    }

    public void TeleportUser(umi3d.edk.UMI3DUser _user, Transform pos)
    {
        var user = _user as UMI3DCollaborationUser;
        //Debug.Log("tp user : " + user.name + " to " + pos.ToString());
        var spawnPos = new Vector3(
            pos.position.x,
            pos.position.y,
            pos.position.z
            );
        var tp = new TeleportRequest(spawnPos, spawnPosition.rotation) { users = new System.Collections.Generic.HashSet<UMI3DUser> { user } };
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(tp);
        transaction.Dispatch();
    }

    protected IEnumerator TeleportWithDelay(umi3d.edk.UMI3DUser user, float delay)
    {
        yield return new WaitForSeconds(delay);
        TeleportUser(user, spawnPosition);
        //Debug.Log("tp after delay " + initSpawnPosition.position);
    }
}
