using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Factory
{

    public class Scenario : JsonEntity
    {
        public Project project;
        public string name;
        public int? scenarioId = null;
        public DateTime lastModification;
        public DateTime creationDate;

        public (string, int?) lastVersion = ("", null);
        public List<(string, int?)> versions = new();

        public bool isLocalOnly = false;

        public string loaderVersion = "";

        public Scenario(Project project, string name, int? id, DateTime lastModification, DateTime creationDate, string loaderVersion)
        {
            this.project = project;
            this.name = name;
            this.scenarioId = id;
            this.lastModification = lastModification;
            this.creationDate = creationDate;
            this.loaderVersion = loaderVersion;
        }

        public Version GetLastVersion()
        {
            return toVersion(this.lastVersion.Item1);
        }

        public void CheckLastVersion()
        {
            Version v = GetLastVersion();

            foreach ((string, int?) version in this.versions)
            {
                Version v2 = toVersion(version.Item1);
                if (((v == null) && (v2 != null)) || ((v != null) && (v2 != null) && (v2 > v)))
                {
                    this.lastVersion = version;
                    v = v2;
                }
            }
        }

        #region Static Utilitary

        public static Version toVersion(string version)
        {
            if (string.IsNullOrEmpty(version))
                return null;

            string[] strs = version.Split('.');

            (bool validMaj, int maj) = TwinPlayer.ValidateInt(strs[0]);
            (bool validMin, int min) = (strs.Length > 1) ? TwinPlayer.ValidateInt(strs[1]) : (false, 0);
            (bool validBui, int bui) = (strs.Length > 2) ? TwinPlayer.ValidateInt(strs[2]) : (false, 0);

            if (validMaj && validMin && validBui)
                return new Version(maj, min, bui);
            else if (validMaj && validMin)
                return new Version(maj, min);
            else if (validMaj)
                return new Version(maj);
            else
                return null;
        }

        #endregion
    }
}