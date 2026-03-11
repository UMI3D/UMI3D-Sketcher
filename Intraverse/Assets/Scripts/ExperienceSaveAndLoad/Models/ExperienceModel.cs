using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.ExperienceSaveAndLoad.Models
{
    /// <summary>
    /// Represents an experience that can be loaded inside an Intraverse experience.
    /// </summary>
    public class ExperienceModel
    {
        /// <summary>
        /// Experience unique id.
        /// </summary>
        public int id = 0;

        /// <summary>
        /// Id of user who created this experience.
        /// </summary>
        public string ownerId = string.Empty;

        /// <summary>
        /// Type of experience (like a file extension).
        /// </summary>
        public string type = string.Empty;

        /// <summary>
        /// Experience name.
        /// </summary>
        public string name = string.Empty;

        /// <summary>
        /// Experience description;
        /// </summary>
        public string description = string.Empty;

        /// <summary>
        /// Date when experience was created. (YYYY-MM-DD HH:mm:ss)
        /// </summary>
        public readonly string creationDate = default(DateTime).ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// Date when experience was updated. (YYYY-MM-DD HH:mm:ss)
        /// </summary>
        public string lastEditDate = default(DateTime).ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// Global size of the experience
        /// </summary>
        public SerializableVector3 size = Vector3.zero;

        /// <summary>
        /// Tags to help find this experience.
        /// </summary>
        public List<string> tags = new();

        /// <summary>
        /// If this save can only be deployed in certain experiences.
        /// </summary>
        public List<int> associatedExperienceIds = new();

        /// <summary>
        /// If this save can only be deployed in certain spots.
        /// </summary>
        public List<int> associatedSpotIds = new();

        /// <summary>
        /// Global data to load this save.
        /// </summary>
        public string data = string.Empty;

        /// <summary>
        /// Can this experience be opened by everyone ?
        /// </summary>
        public bool canBeOpenedByEveryone = true;

        /// <summary>
        /// Users who can read this save.
        /// </summary>
        public List<string> authorizedOpenUsers = new();

        /// <summary>
        /// Can this experience be edited by everyone ?
        /// </summary>
        public bool canBeEditedByEveryone = false;

        /// <summary>
        /// Users who can edit this save.
        /// </summary>
        public List<string> authorizedEditUsers = new();

        #region Methods

        /// <summary>
        /// Constructor to create a new experience from scratch.
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="tags"></param>
        /// <param name="data"></param>
        /// <param name="canBeOpenedByEveryone"></param>
        /// <param name="canBeEditedByEveryone"></param>
        /// <param name="authorizedOpenUsers"></param>
        /// <param name="authorizedEditUsers"></param>
        public ExperienceModel(string ownerId, string name, string description, string type, IEnumerable<string> tags, string data, bool canBeOpenedByEveryone, bool canBeEditedByEveryone, List<string> authorizedOpenUsers = null, List<string> authorizedEditUsers = null)
        {
            this.ownerId = ownerId;
            this.type = type;
            this.name = name;
            this.description = description;
            this.tags.AddRange(tags ?? new List<string>());
            this.data = data;
            this.canBeOpenedByEveryone = canBeOpenedByEveryone;
            this.canBeEditedByEveryone = canBeEditedByEveryone;

            if (authorizedOpenUsers != null)
            {
                this.authorizedOpenUsers = authorizedOpenUsers;
            }

            if (authorizedEditUsers != null)
            {
                this.authorizedEditUsers = authorizedEditUsers;
            }

            this.creationDate = this.lastEditDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// Returns percentage [0; 1] of keywords found in experience description.
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public float MatchKeywords(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return 1;

            if (string.IsNullOrEmpty(this.name) && string.IsNullOrEmpty(this.description)) return 0;

            string words = (this.name + " " + this.description).Trim().ToLower();

            float nbMatches = 0;

            var keywords = new List<string>();
            foreach (string word in keyword.Split(null))
            {
                keywords.Add(word);

                if (words.Contains(word.Trim().ToLower()))
                {
                    nbMatches++;
                }
            }

            return nbMatches / keywords.Count;
        }

        /// <summary>
        /// Returns percentage [0; 1] of tags found in experience tags.
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public float MatchTags(string[] tags)
        {
            if (tags == null || tags.Length == 0) return 1;

            if (this.tags.Count == 0) return 0;

            float nbMatches = 0;

            foreach (string tag in tags)
            {
                bool found = false;

                foreach (string t in this.tags)
                {
                    if (t.Trim().ToLower().Contains(tag))
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                    nbMatches++;
            }

            return nbMatches / tags.Length;
        }

        public override string ToString()
        {
            string tags = string.Empty;

            foreach (string tag in this.tags)
            {
                tags += tag + "; ";
            }

            return $"[Experience mode] Owner : {this.ownerId}; name : {this.name}; description : {this.description}; type : {this.type}; tags [{tags}].";
        }

        #endregion
    }
}
