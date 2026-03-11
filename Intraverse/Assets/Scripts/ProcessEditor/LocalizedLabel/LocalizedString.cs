using Gfi.Utils.Json;
using System.Collections.Generic;

namespace dtm.process.localization
{

    /// <summary>
    /// Defines a string with different value according to the language.
    /// </summary>
    public class LocalizedString
    {
        #region Fields

        /// <summary>
        /// Unique id.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Name associated to the string.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Stores each translation for each language.
        /// </summary>
        private readonly Dictionary<Language, string> values = new Dictionary<Language, string>();

        #endregion

        #region Methods

        /// <summary>
        /// Creates a new localized string.
        /// </summary>
        /// <param name="defaultName"></param>
        public LocalizedString(string defaultName = "")
        {
            Name = defaultName;

            Id = LocalizedStringManager.GenerateUniqueId();

            LocalizedStringManager.RegisterString(this);
        }

        /// <summary>
        /// Creates a localized string from a save.
        /// </summary>
        /// <param name="information"></param>
        public LocalizedString(LocalizedStringInformation information)
        {
            Id = information.id;

            Name = information.name;

            foreach (KeyValuePair<Language, string> v in information.values)
            {
                values.Add(v.Key, v.Value);
            }

            LocalizedStringManager.RegisterString(this);
        }

        /// <summary>
        /// Destroyes the string.
        /// </summary>
        public void Clear()
        {
            LocalizedStringManager.UnregisterString(this);
        }

        /// <summary>
        /// Gets value for a specific <paramref name="language"/>.
        /// </summary>
        /// <param name="language"></param>
        /// <returns></returns>
        public string GetValue(Language language)
        {
            if (values.ContainsKey(language))
                return values[language];
            else
                return string.Empty;
        }

        public LocalizedStringInformation GetInformation()
        {
            return new LocalizedStringInformation
            {
                id = Id,
                name = Name,
                values = values
            };
        }

        /// <summary>
        /// Sets value for a specific language.
        /// </summary>
        /// <param name="language"></param>
        /// <param name="value"></param>
        public void SetValue(Language language, string value)
        {
            if (values.ContainsKey(language))
                values[language] = value;
            else
                values.Add(language, value);

            LocalizedStringManager.HasDiff = true;
        }

        /// <summary>
        /// Creates a copy of this localized string.
        /// </summary>
        /// <returns></returns>
        public LocalizedString Clone(string name)
        {
            var clone = new LocalizedString(name);

            foreach (KeyValuePair<Language, string> entry in values)
            {
                clone.values.Add(entry.Key, entry.Value);
            }

            return clone;
        }

        public override string ToString()
        {
            string res = "{";
            foreach (KeyValuePair<Language, string> item in values)
            {
                res += item.Key + " : " + item.Value + ", ";
            }
            res += "}";

            return "[ <b>" + Id + "</b>. LocalizedString : " + Name + " | " + res + " ]";
        }

        #endregion
    }

    public class LocalizedStringInformation : JsonEntity
    {
        public int id = 0;

        public string name = string.Empty;

        public Dictionary<Language, string> values = new Dictionary<Language, string>();
    }
}
