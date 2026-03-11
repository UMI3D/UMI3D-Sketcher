using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Factory
{

    public class Project : JsonEntity
    {
        public string name;
        public int? projectId = null;
        public DateTime lastModification;
        public List<Scenario> scenarios = new();

        public Project(string name, int? id, DateTime lastModification)
        {
            this.name = name;
            this.projectId = id;
            this.lastModification = lastModification;
        }

        public void UpdateLastModification()
        {
            if (this.scenarios.Count == 0)
                return;

            this.lastModification = DateTime.MinValue;

            foreach (Scenario scenario in this.scenarios)
                if (scenario.lastModification > this.lastModification)
                    this.lastModification = scenario.lastModification;
        }
    }
}