using System.Collections.Generic;

namespace Intraverse.ExperienceSaveAndLoad.Models
{
    /// <summary>
    /// Represents an object which can load <see cref="ExperienceModel"/> inside an Intraverse experience.
    /// </summary>
    public class SpotModel
    {
        /// <summary>
        /// Experience unique id.
        /// </summary>
        public readonly int id = 0;

        /// <summary>
        /// Associated experience id.
        /// </summary>
        public readonly int experienceId = 0;

        /// <summary>
        /// Associated world id.
        /// </summary>
        public readonly int worldId = 0;

        /// <summary>
        /// Current experience loaded by this spot.
        /// </summary>
        public int currentExperienceId = 0;

        /// <summary>
        /// Last experiences loaded by this spot.
        /// </summary>
        public List<int> lastExperiencesIds = new();

        /// <summary>
        /// Accepted <see cref="ExperienceModel.type"/>.
        /// </summary>
        public List<string> acceptedTypes = new();

        /// <summary>
        /// Accepted <see cref="ExperienceModel.tags"/>.
        /// </summary>
        public List<string> acceptedTags = new();

        /// <summary>
        /// Users who can edit this spot.
        /// </summary>
        public List<string> authorizedEditUsers = new();
    }
}