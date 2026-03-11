using umi3d.common.interaction;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

public class AvatarForm : MonoBehaviour
{
    public UMI3DForm avatarForm;
    public UMI3DCollaborationServer collaborativeServer;

    [SerializeField]
    private StringParameter userNameParameter = null;

    private void Start() => SetForm();

    private void OnEnable() => ((DTMIdentifier)this.collaborativeServer.Identifier).DTMIdentifierEvent.AddListener(OnFormReceived);

    private void OnDisable() => ((DTMIdentifier)this.collaborativeServer.Identifier).DTMIdentifierEvent.RemoveListener(OnFormReceived);

    // set the form in current DTMIdentifier 
    public void SetForm() => ((DTMIdentifier)this.collaborativeServer.Identifier).form.SetValue(this.avatarForm);

    private void OnFormReceived(UMI3DCollaborationUser user, FormAnswerDto answers)
    {
        if (answers == null)
            return;

        foreach (ParameterSettingRequestDto answer in answers.answers)
        {
            if (answer.id == this.userNameParameter.Id())
            {
                user.identityDto.displayName = answer.parameter?.ToString();
            }
        }
    }
}
