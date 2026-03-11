using DigitalTwinMaker.UI;

namespace DigitalTwinMaker.Scene
{
    public class SceneGraphPanel : AssetGraphPanel
    {
        private static SceneGraphPanel instance;
        public static SceneGraphPanel Instance
        {
            get
            {
                if (instance == null)
                    instance = new SceneGraphPanel("Scene");

                return instance;
            }
        }

        public SceneGraphPanel(string name) : base(name, -1)
        {
            this.type = GraphPanelType.Scene;
            this.isFoldoutOpen = true;
        }

        public void SetAsset(AbstractAsset asset)
        {
            if (asset == null)
            {
                this.asset = null;
                this.nameOfAssociatedAsset = "Scene";

                return;
            }

            this.asset = asset;

            this.Id = asset.id;
            this.nameOfAssociatedAsset = asset.Name;
            this.transform = asset.transform;
        }

        public override void Remove()
        {
            this.Components?.Clear();
        }
    }
}