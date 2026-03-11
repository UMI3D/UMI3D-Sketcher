using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.binding;
using umi3d.edk.userCapture.binding;
using UnityEngine;

namespace Dreamtime.AvatarManagement
{
    /// <summary>
    /// Manage local visibility (own browser)) of the user avatar.
    /// </summary>
    public abstract class AbstractAvatarLocalDisplayMode
    {
        #region Dependency Injection

        public readonly IBindingService bindingService;

        public AbstractAvatarLocalDisplayMode(IBindingService bindingService)
        {
            this.bindingService = bindingService;
        }

        public AbstractAvatarLocalDisplayMode() : this(bindingService: BindingManager.Instance)
        {
        }

        #endregion Dependency Injection

        /// <summary>
        /// Corresponding mode in <see cref="AvatarLocalDisplayMode"/>.
        /// </summary>
        public abstract AvatarLocalDisplayMode ModeType { get; }

        /// <summary>
        /// Provide the operations to enable the mode for the user having this avatar.
        /// </summary>
        /// <param name="avatarInstance"></param>
        /// <returns></returns>
        public virtual IEnumerable<Operation> Enable(AvatarInstance avatarInstance)
        {
            AbstractBinding avatarBindingForUser = CreateLocalBinding(avatarInstance);

            if (avatarBindingForUser is null)
                return null;

            return this.bindingService.AddBinding(avatarBindingForUser, users: new UMI3DUser[] { avatarInstance.user });
        }

        /// <summary>
        /// Provide the operations to disable the mode for the user having this avatar.
        /// </summary>
        /// <param name="avatarInstance"></param>
        /// <returns></returns>
        public virtual IEnumerable<Operation> Disable(AvatarInstance avatarInstance)
        {
            AbstractBinding binding = BindingManager.Instance.bindings.GetValue(avatarInstance.model.Id(), avatarInstance.user);

            return this.bindingService.RemoveBinding(binding, avatarInstance.user);
        }

        /// <summary>
        /// Check if a bone belongs to a finger.
        /// </summary>
        /// <param name="boneType"></param>
        /// <returns></returns>
        protected static bool IsFingerBone(uint boneType)
        {
            return boneType >= BoneType.LeftThumbProximal && boneType <= BoneType.RightLittleDistal;
        }

        /// <summary>
        /// Scale hands for precise hand tracking.
        /// </summary>
        /// <param name="avatarInstance"></param>
        /// <returns></returns>
        protected IEnumerable<AbstractSingleBinding> ScaleHands(AvatarInstance avatarInstance)
        {
            return new List<AbstractSingleBinding>
            {
                new RigBoneBinding(avatarInstance.model.Id(), "mixamorig:LeftHand", avatarInstance.user.Id(), BoneType.LeftHand)
                {
                    syncScale = true,
                    offsetScale = Vector3.one,
                    bindToController = true,
                    resetWhenRemoved = true
                },
                new RigBoneBinding(avatarInstance.model.Id(), "mixamorig:RightHand", avatarInstance.user.Id(), BoneType.RightHand)
                {
                    syncScale = true,
                    offsetScale = Vector3.one,
                    bindToController = true,
                    resetWhenRemoved = true
                }
            };
        }

        public virtual HashSet<uint> BonesToHide => this.bonesToHide;
        protected HashSet<uint> bonesToHide = new();

        /// <summary>
        /// Create local binding for a user on its own browser.
        /// </summary>
        /// <param name="avatarInstance"></param>
        /// <returns></returns>
        public virtual AbstractBinding CreateLocalBinding(AvatarInstance avatarInstance)
        {
            List<AbstractSingleBinding> bindingsForUser = avatarInstance.template.Binds.Select(bind =>
            {
                if (this.BonesToHide.Contains(bind.boneType))
                {
                    return new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, avatarInstance.user.Id(), bind.boneType)
                    {
                        syncScale = true,
                        offsetScale = Vector3.zero,
                        resetWhenRemoved = true
                    };
                }
                else if (avatarInstance.user.HasHeadMountedDisplay && IsFingerBone(bind.boneType))
                {
                    if (avatarInstance.template.HasCustomRiggingOffsets)
                    {
                        return new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, avatarInstance.user.Id(), bind.boneType)
                        {
                            applyOriginalRotation = true,
                            resetWhenRemoved = true
                        };
                    }
                    else
                    {
                        return new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, avatarInstance.user.Id(), bind.boneType)
                        {
                            syncRotation = true,
                            offsetRotation = Quaternion.Euler(bind.rotationOffset),
                            resetWhenRemoved = true
                        };
                    }
                }
                else if (avatarInstance.template.HasCustomRiggingOffsets)
                {
                    return new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, avatarInstance.user.Id(), bind.boneType)
                    {
                        syncPosition = avatarInstance.template.BonesToForcePositionSyncFor.Contains(bind.boneType),
                        syncRotation = true,
                        applyOriginalRotation = true,
                        syncScale = true,
                        offsetScale = Vector3.one,
                        resetWhenRemoved = true
                    };
                }
                else
                {
                    return new RigBoneBinding(avatarInstance.model.Id(), bind.rigName, avatarInstance.user.Id(), bind.boneType)
                    {
                        syncPosition = true,
                        offsetPosition = bind.positionOffset,
                        syncRotation = true,
                        offsetRotation = Quaternion.Euler(bind.rotationOffset),
                        syncScale = true,
                        offsetScale = Vector3.one,
                        resetWhenRemoved = true
                    };
                }
            }).Cast<AbstractSingleBinding>().ToList();

            if (avatarInstance.user.HasHeadMountedDisplay)
                bindingsForUser.AddRange(ScaleHands(avatarInstance));

            MultiBinding multiBinding = new(avatarInstance.model.Id())
            {
                partialFit = false,
                priority = 100,
                bindings = bindingsForUser,
                resetWhenRemoved = true
            };

            return multiBinding;
        }
    }

    /// <summary>
    /// Define how an avatar should be displayed in the own browser of a user.
    /// </summary>
    public enum AvatarLocalDisplayMode
    {
        /// <summary>
        /// Display the whole avatar
        /// </summary>
        FULL_BODY,

        /// <summary>
        /// Do not display the avatar locally
        /// </summary>
        NO_BODY,

        /// <summary>
        /// Hide the head
        /// </summary>
        FULL_BODY_NO_HEAD,

        /// <summary>
        /// Hide legs
        /// </summary>
        UPPER_BODY_NO_HEAD,
    }

    public static class AvatarLocalDisplayModeConverter
    {
        public static Dictionary<AvatarLocalDisplayMode, string> Labels = new()
        {
            { AvatarLocalDisplayMode.FULL_BODY, "Full body"},
            { AvatarLocalDisplayMode.NO_BODY, "Invisible"},
            { AvatarLocalDisplayMode.FULL_BODY_NO_HEAD, "Full body, no head"},
            { AvatarLocalDisplayMode.UPPER_BODY_NO_HEAD, "Upper body only, no head"},
        };
    }

    public class FullBodyAvatarDisplayMode : AbstractAvatarLocalDisplayMode
    {
        public override AvatarLocalDisplayMode ModeType => AvatarLocalDisplayMode.FULL_BODY;

        public FullBodyAvatarDisplayMode() : base()
        {
            this.bonesToHide = new();
        }
    }

    public class NoBodyAvatarDisplayMode : AbstractAvatarLocalDisplayMode
    {
        public override AvatarLocalDisplayMode ModeType => AvatarLocalDisplayMode.NO_BODY;

        public override IEnumerable<Operation> Enable(AvatarInstance avatarInstance)
        {
            var operations = new List<Operation>();

            operations.Add(avatarInstance.model.objectActive.SetValue(avatarInstance.user, false)); // note : scaling hips at (0,0,0) is also an option.

            return operations;
        }

        public override IEnumerable<Operation> Disable(AvatarInstance avatarInstance)
        {
            var operations = new List<Operation>();

            operations.Add(avatarInstance.model.objectActive.SetValue(avatarInstance.user, true));

            return operations;
        }
    }

    public class FullBodyNoHeadAvatarDisplayMode : AbstractAvatarLocalDisplayMode
    {
        public override AvatarLocalDisplayMode ModeType => AvatarLocalDisplayMode.FULL_BODY_NO_HEAD;

        public FullBodyNoHeadAvatarDisplayMode() : base()
        {
            this.bonesToHide = bonesHiddenByMode;
        }

        protected static HashSet<uint> bonesHiddenByMode = new()
        {
            BoneType.Head,
            BoneType.Neck,
        };
    }

    public class UpperBodyNoHeadAvatarDisplayMode : AbstractAvatarLocalDisplayMode
    {
        public override AvatarLocalDisplayMode ModeType => AvatarLocalDisplayMode.UPPER_BODY_NO_HEAD;

        public UpperBodyNoHeadAvatarDisplayMode() : base()
        {
            this.bonesToHide = bonesHiddenByMode;
        }

        protected static HashSet<uint> bonesHiddenByMode = new()
        {
            BoneType.Head,
            BoneType.Neck,
            BoneType.LeftHip,
            BoneType.RightHip
        };
    }
}