using System.Collections.Generic;

namespace DigitalTwinMaker.Scene
{
    public class ViewNode
    {
        public enum NODE_TYPE { None, Custom, Imported, SQL }

        public int id;
        protected string name;

        protected ViewNode parent = null;
        protected List<ViewNode> childs = new();

        public NODE_TYPE type = NODE_TYPE.None;

        public Layer layer;
        public ConnectorLayer importedLayer;
        public string sql;

        public string Name
        {
            get => this.name;
            set => Rename(value);
        }

        public ViewNode(string name, NODE_TYPE type = NODE_TYPE.None, int id = -1)
        {
            this.name = name;
            this.type = type;

            if (id != -1)
                this.id = TwinPlayer.IdGenerator(id);
            else
                this.id = TwinPlayer.IdGenerator();

            TwinPlayer.Instance.AddViewNode(this);

            PlayAPI.OnViewNodeAdded(this);
        }

        public void Rename(string name)
        {
            this.name = name;

            UpdatePlayAPI();
        }

        public ViewNode GetParent()
        {
            return this.parent;
        }

        public IEnumerable<ViewNode> GetChilds()
        {
            return this.childs;
        }

        public void RemoveNode(ViewNode viewNode)
        {
            if (this.childs.Contains(viewNode))
            {
                this.childs.Remove(viewNode);
                viewNode.parent = null;

                UpdatePlayAPI();
                viewNode.UpdatePlayAPI();
            }
        }

        public void AddNode(ViewNode newChild, int position = -1)
        {
            newChild.GetParent()?.RemoveNode(newChild);

            if (position != -1 && position <= this.childs.Count)
                this.childs.Insert(position, newChild);
            else
                this.childs.Add(newChild);
            newChild.parent = this;

            UpdatePlayAPI();
            newChild.UpdatePlayAPI();
        }

        public void SetType(NODE_TYPE type)
        {
            if (this.type != type)
            {
                this.type = type;

                UpdatePlayAPI();
            }
        }

        public void SetCustomLayer(Layer layer)
        {
            this.layer = layer;

            UpdatePlayAPI();
        }

        public void SetImportedLayer(ConnectorLayer layer)
        {
            this.importedLayer = layer;

            UpdatePlayAPI();
        }

        public void SetSQLRequest(string sqlRequest)
        {
            this.sql = sqlRequest;

            UpdatePlayAPI();
        }

        public HashSet<AbstractAsset> GetAssets()
        {
            var assets = new HashSet<AbstractAsset>();
            bool hasChilds = (this.childs.Count > 0);

            foreach (ViewNode node in this.childs)
                assets.UnionWith(node.GetAssets());

            switch (this.type)
            {
                case NODE_TYPE.None:
                    break;
                case NODE_TYPE.Custom:
                    if (this.layer != null)
                        assets.UnionWith(new HashSet<AbstractAsset>(this.layer.assets));
                    break;
                case NODE_TYPE.Imported:
                    if (this.importedLayer != null)
                        assets.UnionWith(new HashSet<AbstractAsset>(this.importedLayer.assets));
                    break;
                case NODE_TYPE.SQL:
                    if (hasChilds)
                        assets = GetAssetsFromSQL(assets);
                    break;
            }

            return assets;
        }

        public HashSet<AbstractAsset> GetAssetsFromSQL(HashSet<AbstractAsset> assets)
        {
            Console.Log("SQL Node not implemented yet.", LOG_SEVERITY.Low);

            return assets;
        }

        public void GetDeleted(bool notify_parent = true)
        {
            if (notify_parent && this.parent != null)
                this.parent.RemoveNode(this);

            TwinPlayer.Instance.RemoveViewNode(this);

            foreach (ViewNode child in this.childs)
                child.GetDeleted(false);

            PlayAPI.OnViewNodeRemoved(this);
        }

        private void UpdatePlayAPI()
        {
            PlayAPI.OnViewNodeModified(this);
        }
    }
}