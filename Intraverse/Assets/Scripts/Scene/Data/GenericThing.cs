using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Scene
{
    public class GenericThing : DataSource
    {
        public List<string> ThingTemplateId = new();

        public IEnumerable<DataEntry> GetEntries(Type type)
        {
            var lst = new List<DataEntry>();

            if (this.entries != null)
                foreach (DataEntry entry in this.entries.Values)
                {
                    if (entry is GenericTopic && (entry as GenericTopic).TopicType.GetType().IsAssignableFrom(type))
                        lst.Add(entry);
                }

            return lst;
        }
    }
}