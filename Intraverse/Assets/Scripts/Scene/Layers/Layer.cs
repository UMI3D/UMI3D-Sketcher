using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public class Layer : IDiffSave
    {
        public string name;
        public int id;

        public List<AbstractAsset> assets = new List<AbstractAsset>();

        public Layer(string name, int id = -1)
        {
            if (TwinPlayer.Instance.GetLayer(name) != null)
            {
                int i = 1;

                while (TwinPlayer.Instance.GetLayer(name + " (" + i + ")") != null)
                    i++;

                this.name = name + " (" + i + ")";
            }
            else
            {
                this.name = name;
            }

            if (id != -1)
                this.id = TwinPlayer.IdGenerator(id);
            else
                this.id = TwinPlayer.IdGenerator();

            TwinPlayer.Instance.AddLayer(this);

            PlayAPI.OnLayerAdded(this);
        }

        protected Layer(string name, int id = -1, bool forceName = false)
        {
            if (!forceName && TwinPlayer.Instance.GetLayer(name) != null)
            {
                int i = 1;

                while (TwinPlayer.Instance.GetLayer(name + " (" + i + ")") != null)
                    i++;

                this.name = name + " (" + i + ")";
            }
            else
            {
                this.name = name;
            }

            if (id != -1)
                this.id = TwinPlayer.IdGenerator(id);
            else
                this.id = TwinPlayer.IdGenerator();
        }

        public virtual bool Rename(string newName)
        {
            if (TwinPlayer.Instance.OnLayerRename(this, name, newName))
            {
                name = newName;

                UpdatePlayAPI();

                return true;
            }
            else
            {
                Console.Log("A Layer with the name <b>" + newName + "</b> already exists.", LOG_SEVERITY.Low, true);

                return false;
            }
        }

        public virtual void Add(AbstractAsset asset)
        {
            assets.Add(asset);

            UpdatePlayAPI();
        }

        public virtual void Remove(AbstractAsset asset)
        {
            assets.Remove(asset);

            UpdatePlayAPI();
        }

        public virtual void GetDeleted()
        {
            TwinPlayer.Instance.RemoveLayer(this);

            PlayAPI.OnLayerRemoved(this);
        }

        public virtual bool IsImported()
        {
            return false;
        }

        public void UpdatePlayAPI()
        {
            PlayAPI.OnLayerModified(this);
        }

        #region Diff

        public Gfi.Utils.Json.JSONObject currentState = null;
        public Gfi.Utils.Json.JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        public virtual Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new Gfi.Utils.Json.JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.Layer.ToString());
            diffJson.AddField("layerId", id);

            if (currentState.GetField("name").str != name && ++diffs >= 0)
                diffJson.AddField("name", name);

            var lastLst = new List<int>();

            foreach (Gfi.Utils.Json.JSONObject json in currentState.GetField("assets").list)
                lastLst.Add((int)json.i);

            var added = new List<int>();

            foreach (AbstractAsset asset in assets)
            {
                if (lastLst.Contains(asset.id))
                    lastLst.Remove(asset.id);
                else
                    added.Add(asset.id);
            }

            if (lastLst.Count > 0 && ++diffs >= 0)
            {
                var lst = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (int i in lastLst)
                    lst.Add(i);

                diffJson.AddField("removedAssets", lst);
            }

            if (added.Count > 0 && ++diffs >= 0)
            {
                var lst = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (int i in added)
                    lst.Add(i);

                diffJson.AddField("addedAssets", lst);
            }

            return (diffs > 0) ? diffJson : null;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.Layer.ToString());
                deleteJson.AddField("layerId", id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("name"))
                Rename(diff.GetField("name").str);

            if (diff.HasField("addedAssets"))
            {
                var ids = new List<int>();

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField("addedAssets").list)
                    ids.Add((int)json.i);

                foreach (int id in ids)
                {
                    AbstractAsset asset = TwinPlayer.Instance.GetAsset(id);

                    if (asset == null)
                        Debug.LogError("Asset with id : " + id + " could not be found. Not added to Layer " + name + ".");
                    else
                        Add(asset);
                }
            }

            if (diff.HasField("removedAssets"))
            {
                var ids = new List<int>();

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField("removedAssets").list)
                    ids.Add((int)json.i);

                foreach (int id in ids)
                {
                    AbstractAsset asset = TwinPlayer.Instance.GetAsset(id);

                    if (asset == null)
                        Debug.LogError("Asset with id : " + id + " could not be found. Not removed from Layer " + name + ".");
                    else
                        Remove(asset);
                }
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            currentState.SetField("name", name);

            var lst = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

            foreach (AbstractAsset asset in assets)
                lst.Add(asset.id);

            currentState.SetField("assets", lst);

            needDeleteDiff = true;
        }

        #endregion
    }
}