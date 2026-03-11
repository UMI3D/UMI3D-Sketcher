using Intraverse.ExperienceSaveAndLoad.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace Intraverse.ExperienceSaveAndLoad.Managers
{
    public class LocalExperienceProvider : MonoBehaviour, IExperienceProvider
    {
        List<ExperienceModel> experiences = new();

        string path = "";

        void Start()
        {
            this.path = Application.persistentDataPath + "/local-experiences.bdd";

            ExperienceManager.Instance.RegisterProvider(this);

            //MetadataManager.Instance.SetUrl("https://metadata--api.azurewebsites.net/api/Metadata");
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        public async Task<bool> DeleteExperience(ExperienceModel experience, string userId)
        {
            if (experience.ownerId != userId)
                return false;

            this.experiences = await GetExperiences(userId);

            ExperienceModel found = this.experiences.Find(elt => elt.id == experience.id);

            if (found != null)
            {
                this.experiences.Remove(found);
                SaveExperiences();

                return true;
            }
            else
            {
                Debug.LogError("Impossible to found experience to delete. " + experience);
                return false;
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="keywords"></param>
        /// <param name="tags"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<ExperienceModel>> GetExperiences(string keywords, string[] tags, string userId)
        {
            this.experiences = await GetExperiences(userId);

            this.experiences = this.experiences.Where(exp => exp.MatchKeywords(keywords) > 0 && exp.MatchTags(tags) > 0).ToList();

            return this.experiences;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="experience"></param>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public async Task<bool> AddExperience(ExperienceModel experience, string userId)
        {
            this.experiences = await GetExperiences(userId);

            int id = 1;

            while (this.experiences.Find(elt => elt.id == id) != null)
            {
                id++;
            }

            experience.id = id;

            this.experiences.Add(experience);

            SaveExperiences();

            return true;
        }

        public async Task<bool> UpdateExperience(ExperienceModel experience, string userId)
        {
            this.experiences = await GetExperiences(userId);

            ExperienceModel found = this.experiences.Find(elt => elt.id == experience.id);

            if (found != null)
            {
                this.experiences.Remove(experience);
                this.experiences.Add(experience);
                found.lastEditDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                SaveExperiences();
                return true;
            }
            else
            {
                return false;
            }
        }

        private async Task<List<ExperienceModel>> GetExperiences(string userId)
        {
            if (!File.Exists(this.path))
            {
                using (FileStream fileStream = File.Create(this.path))
                {

                }
            }

            try
            {
                string data = await File.ReadAllTextAsync(this.path);

                List<ExperienceModel> res = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ExperienceModel>>(data) ?? new List<ExperienceModel>();

                res = res.Where(exp =>
                {
                    return exp.canBeEditedByEveryone || exp.authorizedOpenUsers.Contains(userId);
                }).ToList();

                return res;
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to read file " + ex.Message);

                return new List<ExperienceModel>();
            }
        }

        private async void SaveExperiences()
        {
            if (!File.Exists(this.path))
            {
                using (FileStream fileStream = File.Create(this.path))
                {

                }
            }

            try
            {
                string data = Newtonsoft.Json.JsonConvert.SerializeObject(this.experiences, Newtonsoft.Json.Formatting.Indented);

                await File.WriteAllTextAsync(this.path, data);

                Debug.Log("Successfully saved " + this.path);
            }
            catch (Exception ex)
            {
                Debug.LogError("Impossible to save file " + ex.Message);
            }
        }
    }
}