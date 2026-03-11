using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.AudioConv
{
    public class AudioRoom
    {
        public int? RoomID { get; private set; } = null;

        public AudioRoom()
        {
            if (!Application.isPlaying)
                return;

            if (UMI3DCollaborationServer.MumbleManager is null)
            {
                UMI3DCollaborationServer.Instance.OnServerStart.AddListener(OnServerStart);
            }
            else
                this.RoomID = UMI3DCollaborationServer.MumbleManager.CreateRoom();
        }

        private void OnServerStart()
        {
            if (UMI3DCollaborationServer.MumbleManager != null)
                this.RoomID = UMI3DCollaborationServer.MumbleManager.CreateRoom();
        }

        public void OnDelete()
        {
            if (this.RoomID.HasValue)
                UMI3DCollaborationServer.MumbleManager.DeleteRoom(this.RoomID.Value);
            this.RoomID = null;
        }

        public void AddUser(IEnumerable<UMI3DUser> users)
        {
            if (this.RoomID.HasValue)
            {
                var t = new Transaction(true);
                foreach (UMI3DUser user in users)
                    if (user is UMI3DCollaborationUser cUser)
                        t.AddIfNotNull(UMI3DCollaborationServer.MumbleManager.SwitchUserRoom(cUser, this.RoomID.Value));
                t.Dispatch();
            }
        }

        public void RemoveUser(IEnumerable<UMI3DUser> users)
        {
            if (this.RoomID.HasValue)
            {
                var t = new Transaction(true);
                foreach(UMI3DUser user in users)
                    if(user is UMI3DCollaborationUser cUser)
                        t.AddIfNotNull(UMI3DCollaborationServer.MumbleManager.SwitchUserRoom(cUser));
                t.Dispatch();
            }
        }
    }
}