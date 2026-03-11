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
            id = TwinPlayer.IdGenerator();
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
            if (entries == null)
                entries = new Dictionary<string, DataEntry>();

            if (entries.ContainsKey(entry.Name))
            {
                entries[entry.Name].LoadEntry(entry);
            }
            else
            {
                entry.source = this;
                entries.Add(entry.Name, entry);

                if (dataEntryWaitList != null && dataEntryWaitList.ContainsKey(entry.Name))
                {
                    foreach (Action<DataEntry> callback in dataEntryWaitList[entry.Name])
                        callback.Invoke(entry);

                    dataEntryWaitList.Remove(entry.Name);

                    if (dataEntryWaitList.Count == 0)
                        dataEntryWaitList = null;
                }
            }
        }

        public void RenameEntry(string name, string newName)
        {
            if (entries.ContainsKey(name) && !entries.ContainsKey(newName))
            {
                entries[name].Name = newName;
                entries.Add(newName, entries[name]);
                entries.Remove(name);
            }
        }

        public void RemoveEntry(string name)
        {
            if (entries.ContainsKey(name))
            {
                entries[name].GetRemoved();
                entries.Remove(name);
            }
        }

        public DataEntry GetEntry(string name)
        {
            if (entries != null && entries.ContainsKey(name))
                return entries[name];

            return null;
        }

        public IEnumerable<DataEntry> GetEntries()
        {
            if (entries != null)
                return entries.Values;
            else
                return new List<DataEntry>();
        }

        public void WaitForDataEntry(string name, Action<DataEntry> callback)
        {
            if (dataEntryWaitList == null)
                dataEntryWaitList = new Dictionary<string, List<Action<DataEntry>>>();

            if (!dataEntryWaitList.ContainsKey(name))
                dataEntryWaitList.Add(name, new List<Action<DataEntry>>());

            dataEntryWaitList[name].Add(callback);
        }

        public void RemoveWaitForDataEntry(string name, Action<DataEntry> callback)
        {
            if (dataEntryWaitList != null && dataEntryWaitList.ContainsKey(name) && dataEntryWaitList[name].Contains(callback))
            {
                dataEntryWaitList[name].Remove(callback);

                if (dataEntryWaitList[name].Count == 0)
                {
                    dataEntryWaitList.Remove(name);

                    if (dataEntryWaitList.Count == 0)
                        dataEntryWaitList = null;
                }
            }
        }
    }
}