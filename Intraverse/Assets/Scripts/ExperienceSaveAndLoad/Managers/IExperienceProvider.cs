using Intraverse.ExperienceSaveAndLoad.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.ExperienceSaveAndLoad.Managers
{
    /// <summary>
    /// Manager which push and pull <see cref="ExperienceModel"/>.
    /// </summary>
    public interface IExperienceProvider
    {
        #region Methods

        /// <summary>
        /// Pulls <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="keywords">Keywords to search for an experience</param>
        /// <param name="tags">Tags to search</param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public abstract Task<IEnumerable<ExperienceModel>> GetExperiences(string keywords, string[] tags, string userId);

        /// <summary>
        /// Add an new <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public abstract Task<bool> AddExperience(ExperienceModel experience, string userId);

        /// <summary>
        /// Updates an existing <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public abstract Task<bool> UpdateExperience(ExperienceModel experience, string userId);

        /// <summary>
        /// Delete an existing <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public abstract Task<bool> DeleteExperience(ExperienceModel experience, string userId);

        #endregion
    }
}