using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using System;
using System.Collections.Generic;

namespace DigitalTwinMaker.Scene
{
    public class DataSource
    {
        public IConnector connector;
        public int id;
        public string name;
        public JSONObject metadata;
        public Dictionary<string, DataEntry> entries;

        public Dictionary<string, List<Action<DataEntry>>> dataEntryWaitList;

        public DataSource()
        {
            this.id = TwinPlayer.IdGenerator();
            TwinPlayer.Instance.AddDataSource(this);
        }

        public DataSource(int id)
        {
            this.id = TwinPlayer.IdGenerator(id);
            TwinPlayer.Instance.AddDataSource(this);
        }

        public void LoadEntries(ICollection<DataEntry> entries)
        {
            foreach (DataEntry entry in entries)
            {
                LoadEntry(entry);
            }
        }

        public void LoadEntry(DataEntry entry)
        {
            if (this.entries == null)
                this.entries = new Dictionary<string, DataEntry>();

            if (this.entries.ContainsKey(entry.Name))
            {
                this.entries[entry.Name].LoadEntry(entry);
            }
            else
            {
                entry.source = this;
                this.entries.Add(entry.Name, entry);

                if (this.dataEntryWaitList != null && this.dataEntryWaitList.ContainsKey(entry.Name))
                {
                    foreach (Action<DataEntry> callback in this.dataEntryWaitList[entry.Name])
                        callback.Invoke(entry);

                    this.dataEntryWaitList.Remove(entry.Name);

                    if (this.dataEntryWaitList.Count == 0)
                        this.dataEntryWaitList = null;
                }
            }
        }

        public void RenameEntry(string name, string newName)
        {
            if (this.entries.ContainsKey(name) && !this.entries.ContainsKey(newName))
            {
                this.entries[name].Name = newName;
                this.entries.Add(newName, this.entries[name]);
                this.entries.Remove(name);
            }
        }

        public void RemoveEntry(string name)
        {
            if (this.entries.ContainsKey(name))
            {
                this.entries[name].GetRemoved();
                this.entries.Remove(name);
            }
        }

        public DataEntry GetEntry(string name)
        {
            if (this.entries != null && this.entries.ContainsKey(name))
                return this.entries[name];

            return null;
        }

        public IEnumerable<DataEntry> GetEntries()
        {
            if (this.entries != null)
                return this.entries.Values;
            else
                return new List<DataEntry>();
        }

        public void WaitForDataEntry(string name, Action<DataEntry> callback)
        {
            if (this.dataEntryWaitList == null)
                this.dataEntryWaitList = new Dictionary<string, List<Action<DataEntry>>>();

            if (!this.dataEntryWaitList.ContainsKey(name))
                this.dataEntryWaitList.Add(name, new List<Action<DataEntry>>());

            this.dataEntryWaitList[name].Add(callback);
        }

        public void RemoveWaitForDataEntry(string name, Action<DataEntry> callback)
        {
            if (this.dataEntryWaitList != null && this.dataEntryWaitList.ContainsKey(name) && this.dataEntryWaitList[name].Contains(callback))
            {
                this.dataEntryWaitList[name].Remove(callback);

                if (this.dataEntryWaitList[name].Count == 0)
                {
                    this.dataEntryWaitList.Remove(name);

                    if (this.dataEntryWaitList.Count == 0)
                        this.dataEntryWaitList = null;
                }
            }
        }
    }
}