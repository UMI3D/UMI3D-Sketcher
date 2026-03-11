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
            type = GraphPanelType.Scene;
            isFoldoutOpen = true;
        }

        public void SetAsset(AbstractAsset asset)
        {
            if (asset == null)
            {
                this.asset = null;
                nameOfAssociatedAsset = "Scene";

                return;
            }

            this.asset = asset;

            Id = asset.id;
            nameOfAssociatedAsset = asset.Name;
            transform = asset.transform;
        }

        public override void Remove()
        {
            Components?.Clear();
        }
    }

}