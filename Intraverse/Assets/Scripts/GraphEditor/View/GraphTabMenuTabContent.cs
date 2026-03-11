using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class GraphTabMenuTabContent
    {
        public Label header;

        public GraphTabMenuTabContent(VisualElement container)
        {
            this.header = container.Q<Label>();
        }
    }
}
