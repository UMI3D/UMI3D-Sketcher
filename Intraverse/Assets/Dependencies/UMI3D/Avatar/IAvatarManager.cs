using Dreamtime.AvatarManagement;
using System;
using System.Collections.Generic;
using umi3d.edk;


/// <summary>
/// Manage a new user join and give them a new avatar.
/// </summary>
public interface IAvatarManager
{
    /// <summary>
    /// Scene where avatar are stored.
    /// </summary>
    UMI3DScene AvatarScene { get; }

    /// <summary>
    /// Receive a new user and give them an avatar.
    /// </summary>
    /// <param name="user"></param>
    void Handle(UMI3DUser user);

    /// <summary>
    /// Forget a user and remove their avatar.
    /// </summary>
    /// <param name="user"></param>
    void UnHandle(Transaction transaction, UMI3DUser user);

    void Activate();

    void Deactivate();

    /// <summary>
    /// Raised when an avatar has been attributed to a user and properly setup.
    /// </summary>
    event System.Action<AvatarInstance> Handled;

    /// <summary>
    /// Raised when an avatar has been loaded for a user and is ready.
    /// </summary>
    event Action<AvatarInstance> AvatarReady;

    /// <summary>
    /// Use to change the local appearance of the avatar of a user on its own browser.
    /// </summary>
    /// <param name="user"></param>
    /// <param name="displayMode"></param>
    /// <returns></returns>
    IEnumerable<Operation> ChangeLocalDisplayMode(UMI3DUser user, AvatarLocalDisplayMode displayMode);

    /// <summary>
    /// Get the avatar for a user.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    AvatarInstance GetAvatarInstance(UMI3DUser user);
}
