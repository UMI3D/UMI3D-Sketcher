using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public class Layer : IDiffSave
    {
        public string name;
        public int id;

        public List<AbstractAsset> assets = new();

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
            if (TwinPlayer.Instance.OnLayerRename(this, this.name, newName))
            {
                this.name = newName;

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
            this.assets.Add(asset);

            UpdatePlayAPI();
        }

        public virtual void Remove(AbstractAsset asset)
        {
            this.assets.Remove(asset);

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

        public TwinMemoryDiffModification currentState = null;
        public TwinMemoryDiffModification CurrentState => this.currentState;

        public bool needDeleteDiff = false;

        public bool NeedDeleteDiff { get => this.needDeleteDiff; set => this.needDeleteDiff = value; }

        public virtual TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new TwinMemoryDiffModification { Type = DiffType.Layer };
            int diffs = 0;

            diffJson.SetField("layerId", this.id);

            if (this.currentState.GetField<string>("name") != this.name && ++diffs >= 0)
                diffJson.SetField("name", this.name);

            var lastLst = new List<int>();

            foreach (Gfi.Utils.Json.JSONObject json in this.currentState.GetField<List<Gfi.Utils.Json.JSONObject>>("assets"))
                lastLst.Add((int)json.i);

            var added = new List<int>();

            foreach (AbstractAsset asset in this.assets)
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

                diffJson.SetField("removedAssets", lst);
            }

            if (added.Count > 0 && ++diffs >= 0)
            {
                var lst = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

                foreach (int i in added)
                    lst.Add(i);

                diffJson.SetField("addedAssets", lst);
            }

            return (diffs > 0) ? diffJson : null;
        }

        public virtual TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff)
            {
                deleteJson = new TwinMemoryDiffModification { Type = DiffType.Layer };
                deleteJson.SetField("layerId", this.id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("name"))
                Rename(diff.GetField<string>("name"));

            if (diff.HasField("addedAssets"))
            {
                var ids = new List<int>();

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField<List<Gfi.Utils.Json.JSONObject>>("addedAssets"))
                    ids.Add((int)json.i);

                foreach (int id in ids)
                {
                    AbstractAsset asset = TwinPlayer.Instance.GetAsset(id);

                    if (asset == null)
                        Debug.LogError("Asset with id : " + id + " could not be found. Not added to Layer " + this.name + ".");
                    else
                        Add(asset);
                }
            }

            if (diff.HasField("removedAssets"))
            {
                var ids = new List<int>();

                foreach (Gfi.Utils.Json.JSONObject json in diff.GetField<List<Gfi.Utils.Json.JSONObject>>("removedAssets"))
                    ids.Add((int)json.i);

                foreach (int id in ids)
                {
                    AbstractAsset asset = TwinPlayer.Instance.GetAsset(id);

                    if (asset == null)
                        Debug.LogError("Asset with id : " + id + " could not be found. Not removed from Layer " + this.name + ".");
                    else
                        Remove(asset);
                }
            }

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (this.currentState == null)
                this.currentState = new TwinMemoryDiffModification() { Type = DiffType.Layer };

            this.currentState.SetField("name", this.name);

            var lst = Gfi.Utils.Json.JSONObject.Create(Gfi.Utils.Json.JSONObject.Type.ARRAY);

            foreach (AbstractAsset asset in this.assets)
                lst.Add(asset.id);

            this.currentState.SetField("assets", lst);

            this.needDeleteDiff = true;
        }

        #endregion
    }
}