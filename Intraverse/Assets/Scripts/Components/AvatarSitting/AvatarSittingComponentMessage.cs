using BeardedManStudios;
using DigitalTwinMaker.Inspector;
using Dreamtime.Pose;
using Gfi.Utils.Json;
using umi3d.common.userCapture.pose;
using UnityEngine;

public class AvatarSittingComponentMessage : AbstractComponentMessage
{
    public class InformationMessage : AvatarSittingComponentMessage
    {
        public SerializableVector3 PosOffset;
        public SerializableVector3 RotOffset;
    }

    public class SetSittingPosOffsetMessage : AvatarSittingComponentMessage
    {
        public SerializableVector3 PosOffset;
    }

    public class SetSittingRotOffsetMessage : AvatarSittingComponentMessage
    {
        public SerializableVector3 RotOffset;
    }
}
