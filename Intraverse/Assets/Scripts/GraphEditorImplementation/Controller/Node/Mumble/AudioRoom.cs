using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.AudioConv
{
    public class AudioRoom
    {
        public int? RoomID { get; private set; } = null;

        private Action onRoomCreated = null, onRoomDeleted = null;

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

        public AudioRoom(Action onRoomCreated, Action onRoomDeleted) : this()
        {
            this.onRoomCreated = onRoomCreated;
            this.onRoomDeleted = onRoomDeleted;
        }

        private async void OnServerStart()
        {
            try
            {
                if (UMI3DCollaborationServer.MumbleManager != null)
                {
                    this.RoomID = await UMI3DCollaborationServer.MumbleManager.CreateRoomAsync();
                    this.onRoomCreated?.Invoke();
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError("Impossible to init audio room");
                UnityEngine.Debug.LogException(ex);
            }
        }

        public void OnDelete()
        {
            if (this.RoomID.HasValue)
            {
                UMI3DCollaborationServer.MumbleManager.DeleteRoom(this.RoomID.Value);
                this.onRoomDeleted?.Invoke();
            }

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
                foreach (UMI3DUser user in users)
                    if (user is UMI3DCollaborationUser cUser)
                        t.AddIfNotNull(UMI3DCollaborationServer.MumbleManager.SwitchUserRoom(cUser));
                t.Dispatch();
            }
        }

        public override string ToString() => $"[AudioRoom {(this.RoomID.HasValue ? this.RoomID.Value.ToString() : "-1")}]";
    }
}