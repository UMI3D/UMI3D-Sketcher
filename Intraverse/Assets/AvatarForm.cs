using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

public class AvatarForm : MonoBehaviour
{
    public UMI3DForm avatarForm;
    public UMI3DCollaborationServer collaborativeServer;

    // Start is called before the first frame update
    private void Start()
    {
        SetForm();
    }

    // set the form in current DTMIdentifier 
    public void SetForm()
    {
        ((DTMIdentifier)collaborativeServer.Identifier).form.SetValue(avatarForm);
    }
}
