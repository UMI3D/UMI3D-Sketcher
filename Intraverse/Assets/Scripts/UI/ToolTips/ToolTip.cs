using DigitalTwinMaker.UI.Manipulators;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI.ToolTips
{
    public class ToolTip : VisualElement
    {
        [UnityEngine.Scripting.Preserve]
        public new class UxmlFactory : UxmlFactory<ToolTip, UxmlTraits> { }

        private Label label;

        /// <summary>
        /// Standard constructor for the tooltip visual element
        /// </summary>
        public ToolTip()
        {
            this.pickingMode = PickingMode.Ignore;

            this.label = new Label { pickingMode = PickingMode.Ignore };
            if (UIManager.Instance is not null)
                this.label.styleSheets.Add(UIManager.Instance.toolTipStyle);
            this.label.AddToClassList("tooltip_std");
            Add(this.label);

            this.style.position = Position.Absolute;
            this.style.visibility = Visibility.Hidden;
            this.style.opacity = 0f;
        }

        /// <summary>
        /// Delay for the tool tip to appear in ms
        /// </summary>
        int Delay = 300;
        /// <summary>
        /// Fade update timer when fading in and out
        /// </summary>
        int FadeTime = 15;
        /// <summary>
        /// Interface for the fading schedules and delays
        /// </summary>
        IVisualElementScheduledItem task;

        /// <summary>
        /// Shows the tooltip
        /// </summary>
        /// <param name="target">the targetted visual element</param>
        /// <param name="toolTipData">The text and the wanted position of the tooltip</param>
        public void Open(VisualElement target, ToolTipData toolTipData)
        {
            FadeIn();
            SetPosition(target, toolTipData);
            this.label.text = target.tooltip;
        }

        private void FadeIn()
        {
            this.task?.Pause();
            this.style.visibility = Visibility.Visible;
            this.style.opacity = 0f;
            this.task = this.schedule
                .Execute(() => this.style.opacity = Mathf.Clamp01(this.resolvedStyle.opacity + 0.1f))
                .Every(this.FadeTime) // ms	
                .Until(() => this.resolvedStyle.opacity >= 1.0f)
                .StartingIn(this.Delay);
        }

        private void SetPosition(VisualElement target, ToolTipData toolTipData)
        {
            float top = 0f, left = 0f;
            switch (toolTipData.hint)
            {
                case ToolTipPositionningHint.Left:
                    left = target.worldBound.xMin - this.worldBound.width - 5;
                    top = target.worldBound.center.y - (this.worldBound.height * 0.5f);
                    break;
                case ToolTipPositionningHint.Right:
                    left = target.worldBound.xMax + 5;
                    top = target.worldBound.center.y - (this.worldBound.height * 0.5f);
                    break;
                case ToolTipPositionningHint.Top:
                    left = target.worldBound.center.x - (this.worldBound.width * 0.5f);
                    top = target.worldBound.yMin - this.worldBound.height - 5;
                    break;
                case ToolTipPositionningHint.Bottom:
                    left = target.worldBound.center.x - (this.worldBound.width * 0.5f);
                    top = target.worldBound.yMax + 5;
                    break;
            }

            if (left < this.parent.worldBound.xMin) left = this.parent.worldBound.xMin;
            if (left + this.worldBound.width > this.parent.worldBound.xMax) left = this.parent.worldBound.xMax - this.worldBound.width;
            if (top < this.parent.worldBound.yMin) top = this.parent.worldBound.yMin;
            if (top + this.worldBound.height > this.parent.worldBound.yMax) top = this.parent.worldBound.yMax - this.worldBound.height;

            this.style.left = left;
            this.style.top = top;
        }

        public void Close()
        {
            FadeOut();
        }

        private void FadeOut()
        {
            this.task?.Pause();
            this.task = this.schedule
                .Execute(() =>
                {
                    float o = Mathf.Clamp01(this.resolvedStyle.opacity - 0.1f);
                    this.style.opacity = o;
                    if (o <= 0.0f) this.style.visibility = Visibility.Hidden;
                })
                .Every(this.FadeTime) // ms						
                .Until(() => this.resolvedStyle.opacity <= 0.0f);
        }
    }
}
