using System.Collections.Generic;

namespace Intraverse.Common.Services.Metadata
{
#nullable enable
    public class Metadata
    {
        public Metadata() { }

        public class MetaDataAccess
        {

            /// <value>Property <c>EntityId</c> represents the unique Id of Intraverse entity having access to the MetaData.</value>
            public string EntityId { get; set; }

            /// <value>Property <c>Read</c> indicates if the user can access the data.</value>
            public bool Read { get; set; }

            /// <value>Property <c>Writte</c> indicates if the user can modify the data.</value>
            public bool Write { get; set; }

            /// <value>Property <c>Share</c> indicates if the user can share the data.</value>
            public bool Share { get; set; }
        }

        public string? IntraverseId { get; set; }

        /// <value>Property <c>WorldId</c> represents the Id of the Intraverse world.</value>
        public string? WorldId { get; set; }

        /// <value>Property <c>ExperienceId</c> represents the Id of the Intraverse Experience.</value>
        public string? ExperienceId { get; set; }

        /// <value>Property <c>PlaceId</c> represents the Id of the Intraverse Place inside the world.</value>
        public string? PlaceId { get; set; }

        /// <value>Property <c>OwnerId</c> represents the Id of the Intraverse User owning the data.</value>
        public List<string>? Tags { get; set; }

        /// <value>Property <c>OwnerId</c> represents the Id of the Intraverse User owning the data.</value>
        public List<string>? OwnerIds { get; set; }

        /// <value>Property <c>UserId</c> represents the Id of the Intraverse User the data is about.</value>
        public string? UserId { get; set; }

        /// <value>Property <c>Vector</c> represents an optional semantic vector for the data.</value>
        public float[]? Vector { get; set; }

        /// <value>Property <c>IsPublic</c> indicates if the data is shared to any group of users.</value>
        public bool? IsPublic { get; set; }

        /// <value>Property <c>IsInternal</c> indicates if the data access is restrained to internal places.</value>
        public bool? IsInternal { get; set; }

        /// <value>Property <c>SharedWithGroups</c> indicates a list of groups having access to this metadata.</value>
        public List<MetaDataAccess>? SharedWithGroups { get; set; }

        /// <value>Property <c>SharedWithUsers</c> indicates a list of users having access to this metadata.</value>
        public List<MetaDataAccess>? SharedWithUsers { get; set; }

        /// <value>Property <c>Data</c> represents the metadata content.</value>
        public string? Data { get; set; } = null!;
        public bool CanRead(string userId, List<string>? userGroups, bool isInternalUser)
        {
            if (isInternalUser && this.IsPublic != null && (bool)this.IsPublic) // Internal user access data that is public for internal users
                return true;
            else if (this.IsPublic != null && (bool)this.IsPublic && this.IsInternal != null && !(bool)this.IsInternal) // Accessing public data
                return true;
            else if (this.OwnerIds != null && this.OwnerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (this.SharedWithUsers != null && this.SharedWithUsers.Exists(access => access.Read && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && this.SharedWithGroups != null && this.SharedWithGroups.Exists(access => access.Read && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }

        public bool CanUpdate(string userId, List<string>? userGroups)
        {
            if (this.OwnerIds != null && this.OwnerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (this.SharedWithUsers != null && this.SharedWithUsers.Exists(access => access.Write && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && this.SharedWithGroups != null && this.SharedWithGroups.Exists(access => access.Write && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }

        public bool CanShare(string userId, List<string>? userGroups)
        {
            if (this.OwnerIds != null && this.OwnerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (this.SharedWithUsers != null && this.SharedWithUsers.Exists(access => access.Share && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && this.SharedWithGroups != null && this.SharedWithGroups.Exists(access => access.Share && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }
    }
#nullable disable
}
