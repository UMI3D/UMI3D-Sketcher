using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using inetum.unityUtils;
using Intraverse.ExperienceSaveAndLoad.Loaders;
using Intraverse.ExperienceSaveAndLoad.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Intraverse.ExperienceSaveAndLoad.Managers
{
    /// <summary>
    /// Manages <see cref="ExperienceModel"/>.
    /// </summary>
    public class ExperienceManager : SingleBehaviour<ExperienceManager>
    {
        #region Fields

        /// <summary>
        /// Provider used to push/pull data.
        /// </summary>
        private IExperienceProvider provider = null;

        /// <summary>
        /// List of all available experience loaders. (Key : type loaded by loader; loader).
        /// </summary>
        private Dictionary<string, IExperienceLoader> loaders = new();

        #endregion

        #region Methods

        #region Register

        /// <summary>
        /// Registers an <see cref="ExperienceModel"/> provider.
        /// </summary>
        /// <param name="provider"></param>
        public void RegisterProvider(IExperienceProvider provider)
        {
            this.provider = provider;
        }

        /// <summary>
        /// Registers a new experience loader.
        /// </summary>
        /// <param name="loader"></param>
        public void RegisterLoader(IExperienceLoader loader)
        {
            if (loader == null)
                return;

            if (this.loaders.ContainsKey(loader.GetLoaderType()))
            {
                Console.LogError("Impossible to register a new experience loader, there is already a loader for " + loader.GetLoaderType() + " in the scene.", LOG_SEVERITY.High);
            }
            else
            {
                this.loaders.Add(loader.GetLoaderType(), loader);
            }
        }

        /// <summary>
        /// Unregisters a new experience loader.
        /// </summary>
        /// <param name="loader"></param>
        public void UnregisterLoader(IExperienceLoader loader)
        {
            if (this.loaders.ContainsKey(loader.GetLoaderType()))
            {
                this.loaders.Remove(loader.GetLoaderType());
            }
        }

        #endregion

        #region CRUD

        /// <summary>
        /// Pulls <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="keywords">Keywords to search for an experience</param>
        /// <param name="tags">Tags to search</param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ExperienceModel>> GetExperiences(string keywords, string[] tags, string userId)
        {
            if (this.provider == null)
            {
                Console.Log("Impossible to pull experiences, no provider found", LOG_SEVERITY.Medium);
                return new List<ExperienceModel>();
            }

            return await this.provider.GetExperiences(keywords, tags, userId);
        }

        /// <summary>
        /// Adds a new <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public async Task<bool> AddExperience(ExperienceModel experience, string userId)
        {
            if (this.provider == null)
            {
                Console.Log("Impossible to pull experiences, no provider found", LOG_SEVERITY.Medium);
                return false;
            }

            return await this.provider.AddExperience(experience, userId);
        }

        /// <summary>
        /// Updates an existing <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public async Task<bool> UpdateExperience(ExperienceModel experience, string userId)
        {
            if (this.provider == null)
            {
                Console.Log("Impossible to pull experiences, no provider found", LOG_SEVERITY.Medium);
                return false;
            }

            return await this.provider.UpdateExperience(experience, userId);
        }

        /// <summary>
        /// Delete an existing <see cref="ExperienceModel"/>.
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public async Task<bool> DeleteExperience(ExperienceModel experience, string userId)
        {
            if (this.provider == null)
            {
                Console.Log("Impossible to pull experiences, no provider found", LOG_SEVERITY.Medium);
                return false;
            }

            return await this.provider.DeleteExperience(experience, userId);
        }

        #endregion

        /// <summary>
        /// Loads an experience.
        /// </summary>
        /// <param name="experience">Model to load</param>
        /// <param name="edit">Load experience in edit or read mode ?</param>
        /// <param name="centerOfMass">Will be set with the enter of mass of the loaded experience</param>
        /// <returns>Objects loaded, center of mass</returns>
        public async Task<(List<AbstractAsset>, Vector3)> LoadExperience(ExperienceModel experience, bool edit)
        {
            if (experience == null)
            {
                return (new List<AbstractAsset>(), default);
            }

            if (this.loaders.ContainsKey(experience.type))
            {
                return await this.loaders[experience.type].LoadExperience(experience, edit);
            }
            else
            {
                Console.Log("Impossible to load experience, no loader found for " + experience.type, LOG_SEVERITY.Medium);
                return (new List<AbstractAsset>(), default);
            }
        }

        #endregion
    }
}