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
        public List<AbstractComponent> DataComponents = new();

        public virtual void LoadEntry(DataEntry entry, bool forceUpdateComponent = false)
        {
            if (this.Description != entry.Description)
            {
                this.Description = entry.Description;
                forceUpdateComponent = true;
            }

            if (this.Units != entry.Units)
            {
                this.Units = entry.Units;
                forceUpdateComponent = true;
            }

            if (this.Value != entry.Value)
            {
                this.Value = entry.Value;
                forceUpdateComponent = true;
            }

            if (this.MetaData != entry.MetaData)
            {
                this.MetaData = entry.MetaData;
                forceUpdateComponent = true;
            }

            if (forceUpdateComponent)
                foreach (AbstractComponent component in this.DataComponents)
                    component.OnDataEntryChange(this);
        }

        public void GetRemoved()
        {
            var lst = new List<AbstractComponent>(this.DataComponents);

            foreach (AbstractComponent component in lst)
                component?.OnDataEntryDeleted(this);
        }

        public void Subscribe(AbstractComponent component)
        {
            this.DataComponents.Add(component);
        }

        public void UnSubscribe(AbstractComponent component)
        {
            this.DataComponents.Remove(component);
        }
    }
}