using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.process.view.manipulator
{
    public class DisplayShortcutProcessEditorHelperManipulator : MouseManipulator
    {
        private readonly Label label;

        public DisplayShortcutProcessEditorHelperManipulator(string message)
        {
            float grey = 140 / 255f;

            label = new Label { text = message, style = { marginRight = 10, marginLeft = 10, color = new Color(grey, grey, grey) } };
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<MouseEnterEvent>(DisplayHelper);
            target.RegisterCallback<MouseLeaveEvent>(HideHelper);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<MouseEnterEvent>(DisplayHelper);
            target.UnregisterCallback<MouseLeaveEvent>(HideHelper);
        }

        private void DisplayHelper(MouseEnterEvent e)
        {
            ProcessEditorWindow.Instance.DisplayShortcutHelper(label);
        }

        private void HideHelper(MouseLeaveEvent e)
        {
            label.RemoveFromHierarchy();
        }
    }
}