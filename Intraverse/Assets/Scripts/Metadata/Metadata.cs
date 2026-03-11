

using System.Collections.Generic;

namespace DigitalTwinMaker
{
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

        public string? intraverseId { get; set; }

        /// <value>Property <c>WorldId</c> represents the Id of the Intraverse world.</value>
        public string? worldId { get; set; }

        /// <value>Property <c>ExperienceId</c> represents the Id of the Intraverse Experience.</value>
        public string? experienceId { get; set; }

        /// <value>Property <c>PlaceId</c> represents the Id of the Intraverse Place inside the world.</value>
        public string? placeId { get; set; }

        /// <value>Property <c>OwnerId</c> represents the Id of the Intraverse User owning the data.</value>
        public List<string>? tags { get; set; }

        /// <value>Property <c>OwnerId</c> represents the Id of the Intraverse User owning the data.</value>
        public List<string>? ownerIds { get; set; }

        /// <value>Property <c>UserId</c> represents the Id of the Intraverse User the data is about.</value>
        public string? userId { get; set; }

        /// <value>Property <c>Vector</c> represents an optional semantic vector for the data.</value>
        public float[]? vector { get; set; }

        /// <value>Property <c>IsPublic</c> indicates if the data is shared to any group of users.</value>
        public bool? isPublic { get; set; }

        /// <value>Property <c>IsInternal</c> indicates if the data access is restrained to internal places.</value>
        public bool? isInternal { get; set; }

        /// <value>Property <c>SharedWithGroups</c> indicates a list of groups having access to this metadata.</value>
        public List<MetaDataAccess>? sharedWithGroups { get; set; }

        /// <value>Property <c>SharedWithUsers</c> indicates a list of users having access to this metadata.</value>
        public List<MetaDataAccess>? sharedWithUsers { get; set; }

        /// <value>Property <c>Data</c> represents the metadata content.</value>
        public string? Data { get; set; } = null!;
        public bool CanRead(string userId, List<string>? userGroups, bool isInternalUser)
        {
            if (isInternalUser && isPublic != null && (bool)isPublic) // Internal user access data that is public for internal users
                return true;
            else if (isPublic != null && (bool)isPublic && isInternal != null && !(bool)isInternal) // Accessing public data
                return true;
            else if (ownerIds != null && ownerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (sharedWithUsers != null && sharedWithUsers.Exists(access => access.Read && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && sharedWithGroups != null && sharedWithGroups.Exists(access => access.Read && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }

        public bool CanUpdate(string userId, List<string>? userGroups)
        {
            if (ownerIds != null && ownerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (sharedWithUsers != null && sharedWithUsers.Exists(access => access.Write && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && sharedWithGroups != null && sharedWithGroups.Exists(access => access.Write && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }

        public bool CanShare(string userId, List<string>? userGroups)
        {
            if (ownerIds != null && ownerIds.Contains(userId))// The user is one of the owners
                return true;
            else if (sharedWithUsers != null && sharedWithUsers.Exists(access => access.Share && userId == access.EntityId))// The data is shared with the user
                return true;
            else if (userGroups != null && sharedWithGroups != null && sharedWithGroups.Exists(access => access.Share && userGroups.Contains(access.EntityId)))// The data is shared with one of the user's groups
                return true;
            else return false;
        }

    }

}
