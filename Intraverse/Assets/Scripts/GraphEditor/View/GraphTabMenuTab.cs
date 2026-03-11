using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphTabMenuTab
    {
        public string name;
        public string tooltip;
        public Button header;

        public GraphTabMenuTab(string name, string tooltip)
        {
            this.name = name;
            this.header = null;
            this.tooltip = tooltip;
        }
    }
}
