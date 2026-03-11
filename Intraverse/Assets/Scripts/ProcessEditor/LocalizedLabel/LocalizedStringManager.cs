using DigitalTwinMaker;
using System.Collections.Generic;
using System.Linq;

namespace dtm.process.localization
{
    /// <summary>
    /// Manages all <see cref="LocalizedString"/>
    /// </summary>
    public static class LocalizedStringManager
    {
        #region Fields

        /// <summary>
        /// All <see cref="LocalizedString"/> of the current project.
        /// </summary>
        private static readonly Dictionary<int, LocalizedString> localizedStrings = new Dictionary<int, LocalizedString>();

        /// <summary>
        /// Stores all deleted <see cref="LocalizedString"/> of a session in case they need to be recretead by an undo/redo.
        /// </summary>
        private static readonly Dictionary<int, LocalizedString> deletedLocalizedStrings = new Dictionary<int, LocalizedString>();

        /// <summary>
        /// Base int to generate unique id.
        /// </summary>
        private static int idCounter = 0;

        #endregion

        #region Methods

        /// <summary>
        /// Registers a <see cref="LocalizedString"/>.
        /// </summary>
        /// <param name="str"></param>
        public static void RegisterString(LocalizedString str)
        {
            if (!localizedStrings.ContainsKey(str.Id))
            {
                localizedStrings.Add(str.Id, str);

                if (idCounter <= str.Id)
                    idCounter = str.Id + 1;

                HasDiff = true;
            }
            else
            {
                Console.LogError("A localized string already exist with this id : " + str.Id, LOG_SEVERITY.High);
            }

            if (deletedLocalizedStrings.ContainsKey(str.Id))
                deletedLocalizedStrings.Remove(str.Id);

            HasDiff = true;
        }

        /// <summary>
        /// Unregisters a <see cref="LocalizedString"/>.
        /// </summary>
        /// <param name="str"></param>
        public static void UnregisterString(LocalizedString str)
        {
            if (localizedStrings.ContainsKey(str.Id))
            {
                localizedStrings.Remove(str.Id);

                HasDiff = true;
            }
            else
            {
                Console.LogError("No localized string found with id : " + str.Id, LOG_SEVERITY.High);
            }

            if (deletedLocalizedStrings.ContainsKey(str.Id))
            {
                deletedLocalizedStrings[str.Id] = str;
            }
            else
            {
                deletedLocalizedStrings.Add(str.Id, str);
            }
        }

        /// <summary>
        /// Save all <see cref="localizedStrings"/>.
        /// </summary>
        public static List<LocalizedStringInformation> GetSave()
        {
            var data = new List<LocalizedStringInformation>();

            foreach (LocalizedString str in localizedStrings.Values.OrderBy(s => s.Id))
                data.Add(str.GetInformation());

            return data;
        }

        /// <summary>
        /// Loads <see cref="localizedStrings"/> from a save.
        /// </summary>
        public static void Load(List<LocalizedStringInformation> stringInformation)
        {
            Reset();

            foreach (LocalizedStringInformation info in stringInformation)
            {
                new LocalizedString(info);
            }
        }

        /// <summary>
        /// Resets all data.
        /// </summary>
        public static void Reset()
        {
            localizedStrings.Clear();
            ClearDeletedCache();

            idCounter = 0;
        }

        public static void ClearDeletedCache()
        {
            deletedLocalizedStrings.Clear();
        }

        /// <summary>
        /// Generates a unique Id for a <see cref="LocalizedString"/>.
        /// </summary>
        /// <returns></returns>
        public static int GenerateUniqueId()
        {
            while (localizedStrings.ContainsKey(idCounter))
                idCounter++;

            return idCounter;
        }

        /// <summary>
        /// Gets the current language used for this project.
        /// </summary>
        /// <returns></returns>
        public static Language GetCurrentLanguage()
        {
            return Language.EN;
        }

        /// <summary>
        /// Returns, if exists, <see cref="LocalizedString"/> with id : <paramref name="id"/>.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static LocalizedString GetLocalizedString(int id)
        {
            if (localizedStrings.ContainsKey(id))
            {
                return localizedStrings[id];
            }
            else
            {
                if (deletedLocalizedStrings.ContainsKey(id))
                {
                    LocalizedString res = deletedLocalizedStrings[id];
                    RegisterString(res);

                    return res;
                }
                else
                {
                    return null;
                }
            }
        }

        #region Diff

        public static bool HasDiff = false;

        #endregion

        #endregion
    }

    public enum Language { EN, FR, SP, GER, ITA, PT };
}