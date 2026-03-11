using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    public class TooltipManipulator : UnityEngine.UIElements.Manipulator
    {
        public string Tooltip { get; set; }

        private static Label tooltipLabel;

        private VisualElement root;

        public TooltipManipulator(VisualElement root)
        {
            this.root = root;

            if (tooltipLabel is null)
            {
                tooltipLabel = new Label { name = "graph-tooltip" };
                tooltipLabel.AddToClassList("graph-tooltip");
                tooltipLabel.style.position = Position.Absolute;
                this.root.Add(tooltipLabel);
                // we don't hide the element to be able to use MeasureTextSize without waiting a frame for its display
                tooltipLabel.transform.position = Vector3.one * 10000;
            }
        }

        protected override void RegisterCallbacksOnTarget()
        {
            this.target.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
            this.target.RegisterCallback<MouseLeaveEvent>(OnMouseLeave);
            this.target.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanelEvent);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            this.target.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
            this.target.UnregisterCallback<MouseLeaveEvent>(OnMouseLeave);
            this.target.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanelEvent);
        }

        private void OnMouseEnter(MouseEnterEvent e)
        {
            if (string.IsNullOrEmpty(this.Tooltip))
                return;

            tooltipLabel.text = this.Tooltip;

            int lineNumber = this.Tooltip.Split("\n").Length;
            tooltipLabel.transform.position = this.root.WorldToLocal(this.target.worldBound.position) - (lineNumber + 1) * 16 * Vector2.up;

            Vector2 size = tooltipLabel.MeasureTextSize(this.Tooltip, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined);

            if (Screen.width - tooltipLabel.worldBound.position.x < size.x)
                tooltipLabel.transform.position -= Vector3.right * (size.x - this.target.layout.width);
        }

        private void OnMouseLeave(MouseLeaveEvent e) => tooltipLabel.transform.position = Vector3.one * 10000;

        private void OnDetachFromPanelEvent(DetachFromPanelEvent e) => tooltipLabel.transform.position = Vector3.one * 10000;
    }
}