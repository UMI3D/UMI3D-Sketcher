using System.Collections.Generic;
using umi3d.edk;

namespace Dreamtime.AvatarManagement
{
    /// <summary>
    /// Info about the current avatar of a user.
    /// </summary>
    public class AvatarInstance
    {
        public AvatarInstance(UMI3DUser user, IAvatarTemplate template, UMI3DModel model)
        {
            this.user = user ?? throw new System.ArgumentNullException(nameof(user));
            this.template = template;
            this.model = model;
        }

        /// <summary>
        /// Owner of the avatar instance.
        /// </summary>
        public readonly UMI3DUser user;

        /// <summary>
        /// Description of the user avatar instance.
        /// </summary>
        public readonly IAvatarTemplate template;

        /// <summary>
        /// Model instance representing the user.
        /// </summary>
        public UMI3DModel model;

        /// <summary>
        /// Define how the avatar should be displayed on the own browser of its owner.
        /// </summary>
        public AbstractAvatarLocalDisplayMode displayMode;

        /// <summary>
        /// Display the avatar model for all users.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Operation> Display()
        {
            return new Operation[] { this.model.objectActive.SetValue(true) };
        }

        /// <summary>
        /// Hide the avatar model for all users.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Operation> Hide()
        {
            return new Operation[] { this.model.objectActive.SetValue(false) };
        }
    }
}