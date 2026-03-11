using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker.Scene
{
    public class DataEntry
    {
        public DataSource source;
        public string Name;
        public string Description;
        public string Units;
        public JSONObject Value = null;
        public JSONObject MetaData;
        public List<AbstractComponent> DataComponents = new List<AbstractComponent>();

        public virtual void LoadEntry(DataEntry entry, bool forceUpdateComponent = false)
        {
            if (Description != entry.Description)
            {
                Description = entry.Description;
                forceUpdateComponent = true;
            }
            if (Units != entry.Units)
            {
                Units = entry.Units;
                forceUpdateComponent = true;
            }
            if (Value != entry.Value)
            {
                Value = entry.Value;
                forceUpdateComponent = true;
            }
            if (MetaData != entry.MetaData)
            {
                MetaData = entry.MetaData;
                forceUpdateComponent = true;
            }

            if (forceUpdateComponent)
                foreach (AbstractComponent component in DataComponents)
                    component.OnDataEntryChange(this);
        }

        public void GetRemoved()
        {
            var lst = new List<AbstractComponent>(DataComponents);

            foreach (AbstractComponent component in lst)
                component?.OnDataEntryDeleted(this);
        }

        public void Subscribe(AbstractComponent component)
        {
            DataComponents.Add(component);
        }

        public void UnSubscribe(AbstractComponent component)
        {
            DataComponents.Remove(component);
        }
    }
}