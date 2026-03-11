using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public class DragAndDropCursor
    {
        VisualElement ok;
        VisualElement fail;
        VisualElement container;

        public DragAndDropCursor(VisualElement root)
        {
            this.container = root.Q<VisualElement>("drag-drop-cursor");
            this.container.style.display = DisplayStyle.None;
            this.ok = root.Q<VisualElement>("drag-drop-cursor-ok");
            this.fail = root.Q<VisualElement>("drag-drop-cursor-fail");
        }

        public void SetPosition(Vector2 position)
        {
            this.container.transform.position = this.container.parent.WorldToLocal(position);
        }

        public void Display(bool display, bool ok = true)
        {
            this.container.style.display = display ? DisplayStyle.Flex : DisplayStyle.None;
            Ok(ok);
        }

        public void Ok(bool ok)
        {
            this.ok.style.display = ok ? DisplayStyle.Flex : DisplayStyle.None;
            this.fail.style.display = !ok ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}

