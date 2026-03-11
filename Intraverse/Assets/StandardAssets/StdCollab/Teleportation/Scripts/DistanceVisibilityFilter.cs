using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

public class DistanceVisibilityFilter : ConnectionLoadFilter
{
    public Transform originTarget;
    public float distance = 1;

    public override bool Accept(umi3d.edk.UMI3DUser _user)
    {
        var user = _user as UMI3DCollaborationUser;
        return true;
        //todo
        // return (user.Avatar.objectPosition.GetValue(user) - originTarget.position).magnitude < distance;
    }

    // Start is called before the first frame update
    private void Start()
    {
        if (originTarget == null)
            originTarget = transform;
    }
}
