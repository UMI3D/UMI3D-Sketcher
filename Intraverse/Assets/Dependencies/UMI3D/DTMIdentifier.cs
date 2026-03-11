using System;
using umi3d.common;
using umi3d.common.collaboration.dto.signaling;
using umi3d.common.interaction;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;
using UnityEngine.Events;

public class DTMIdentifierEvent : UnityEvent<UMI3DCollaborationUser, FormAnswerDto> { }

[CreateAssetMenu(fileName = "DTMIdentifier", menuName = "DTM UMI3D /Identifier")]
public class DTMIdentifier : IdentifierApi
{
    private UMI3DAsyncProperty<UMI3DForm> _form;
    public DTMIdentifierEvent DTMIdentifierEvent = new();

    public UMI3DAsyncProperty<UMI3DForm> form
    {
        get
        {
            if (this._form == null)
                this._form = new UMI3DAsyncProperty<UMI3DForm>(0, 0, null);

            return this._form;
        }
    }

    public override bool getLibrariesUpdateSatus(UMI3DCollaborationUser user)
    {
        return base.getLibrariesUpdateSatus(user);
    }

    public override ConnectionFormDto GetParameterDtosFor(UMI3DCollaborationUser user)
    {
        //UMI3DCollaborationUser user = UMI3DCollaborationServer.Collaboration.Users.FirstOrDefault(u => u?.login == login);
        if (user != null && this.form != null && this.form.GetValue(user) != null)
        {
            return this.form.GetValue(user).ToConnectionFormDto(user);
        }
        else
            return base.GetParameterDtosFor(user);
    }

    public override StatusType UpdateIdentity(UMI3DCollaborationUser user, UserConnectionAnswerDto identity)
    {
        try
        {
            this.DTMIdentifierEvent.Invoke(user, identity?.parameters);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error on DTMIdentifierEvent.Invoke() in DTMIDentifier with message : {e.Message} \n {e.StackTrace}");
        }

        AvatarManager.ReceiveAvatarForm(identity);
        return base.UpdateIdentity(user, identity);
    }
}
