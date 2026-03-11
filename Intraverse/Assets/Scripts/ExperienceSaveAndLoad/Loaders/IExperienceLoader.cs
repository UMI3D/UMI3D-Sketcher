using DigitalTwinMaker.Scene;
using Intraverse.ExperienceSaveAndLoad.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Intraverse.ExperienceSaveAndLoad.Loaders
{
    /// <summary>
    /// Loads <see cref="ExperienceModel"> inside an Intraverse experience.
    /// </summary>
    public interface IExperienceLoader
    {
        /// <summary>
        /// Loads an experience.
        /// </summary>
        /// <param name="experience">Model to load</param>
        /// <param name="edit">Load experience in edit or read mode ?</param>
        /// <param name="centerOfMass">Will be set with the enter of mass of the loaded experience</param>
        /// <returns>Objects loaded</returns>
        public abstract Task<(List<AbstractAsset>, Vector3)> LoadExperience(ExperienceModel experience, bool edit);

        /// <summary>
        /// Returns type that this loader can load.
        /// </summary>
        /// <returns></returns>
        public abstract string GetLoaderType();
    }
}