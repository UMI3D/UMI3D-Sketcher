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
        public List<Scenario> scenarios = new List<Scenario>();

        public Project(string name, int? id, DateTime lastModification)
        {
            this.name = name;
            this.projectId = id;
            this.lastModification = lastModification;
        }

        public void UpdateLastModification()
        {
            if (scenarios.Count == 0)
                return;

            lastModification = DateTime.MinValue;

            foreach (Scenario scenario in scenarios)
                if (scenario.lastModification > lastModification)
                    lastModification = scenario.lastModification;
        }
    }

}