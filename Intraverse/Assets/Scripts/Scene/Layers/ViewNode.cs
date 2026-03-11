using System.Collections.Generic;


namespace DigitalTwinMaker.Scene
{
    public class ViewNode
    {
        public enum NODE_TYPE { None, Custom, Imported, SQL }

        public int id;
        protected string name;

        protected ViewNode parent = null;
        protected List<ViewNode> childs = new List<ViewNode>();

        public NODE_TYPE type = NODE_TYPE.None;

        public Layer layer;
        public ConnectorLayer importedLayer;
        public string sql;

        public string Name
        {
            get => name;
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
            return parent;
        }

        public IEnumerable<ViewNode> GetChilds()
        {
            return childs;
        }

        public void RemoveNode(ViewNode viewNode)
        {
            if (childs.Contains(viewNode))
            {
                childs.Remove(viewNode);
                viewNode.parent = null;

                UpdatePlayAPI();
                viewNode.UpdatePlayAPI();
            }
        }

        public void AddNode(ViewNode newChild, int position = -1)
        {
            newChild.GetParent()?.RemoveNode(newChild);

            if (position != -1 && position <= childs.Count)
                childs.Insert(position, newChild);
            else
                childs.Add(newChild);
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
            importedLayer = layer;

            UpdatePlayAPI();
        }

        public void SetSQLRequest(string sqlRequest)
        {
            sql = sqlRequest;

            UpdatePlayAPI();
        }

        public HashSet<AbstractAsset> GetAssets()
        {
            var assets = new HashSet<AbstractAsset>();
            bool hasChilds = (childs.Count > 0);

            foreach (ViewNode node in childs)
                assets.UnionWith(node.GetAssets());

            switch (type)
            {
                case NODE_TYPE.None:
                    break;
                case NODE_TYPE.Custom:
                    if (layer != null)
                        assets.UnionWith(new HashSet<AbstractAsset>(layer.assets));
                    break;
                case NODE_TYPE.Imported:
                    if (importedLayer != null)
                        assets.UnionWith(new HashSet<AbstractAsset>(importedLayer.assets));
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
            if (notify_parent && parent != null)
                parent.RemoveNode(this);

            TwinPlayer.Instance.RemoveViewNode(this);

            foreach (ViewNode child in childs)
                child.GetDeleted(false);

            PlayAPI.OnViewNodeRemoved(this);
        }

        private void UpdatePlayAPI()
        {
            PlayAPI.OnViewNodeModified(this);
        }
    }
}