using B83.Win32;
using DigitalTwinMaker.UI.Manipulators;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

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
            pickingMode = PickingMode.Ignore;

            label = new Label { pickingMode = PickingMode.Ignore };
            if (UIManager.Instance is not null)
                label.styleSheets.Add(UIManager.Instance.toolTipStyle);
            label.AddToClassList("tooltip_std");
            Add(label);

            style.position = Position.Absolute;
            style.visibility = Visibility.Hidden;
            style.opacity = 0f;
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
            label.text = target.tooltip;
        }

        private void FadeIn()
        {
            task?.Pause();
            style.visibility = Visibility.Visible;
            style.opacity = 0f;
            task = schedule
                .Execute(() => style.opacity = Mathf.Clamp01(resolvedStyle.opacity + 0.1f))
                .Every(FadeTime) // ms	
                .Until(() => resolvedStyle.opacity >= 1.0f)
                .StartingIn(Delay);         
        }

        private void SetPosition(VisualElement target, ToolTipData toolTipData)
        {
            float top = 0f, left = 0f;
            switch (toolTipData.hint)
            {
                case ToolTipPositionningHint.Left: 
                    left = target.worldBound.xMin - worldBound.width - 5;
                    top = target.worldBound.center.y - (worldBound.height * 0.5f);
                    break;
                case ToolTipPositionningHint.Right:
                    left = target.worldBound.xMax + 5;
                    top = target.worldBound.center.y - (worldBound.height * 0.5f);
                    break;
                case ToolTipPositionningHint.Top: 
                    left = target.worldBound.center.x - (worldBound.width * 0.5f);
                    top = target.worldBound.yMin - worldBound.height - 5;
                    break;
                case ToolTipPositionningHint.Bottom: 
                    left = target.worldBound.center.x - (worldBound.width * 0.5f);
                    top = target.worldBound.yMax + 5;
                    break;
            }

            if (left < parent.worldBound.xMin) left = parent.worldBound.xMin;
            if (left + worldBound.width > parent.worldBound.xMax) left = parent.worldBound.xMax - worldBound.width;
            if (top < parent.worldBound.yMin) top = parent.worldBound.yMin;
            if (top + worldBound.height > parent.worldBound.yMax) top = parent.worldBound.yMax - worldBound.height;

            style.left = left;
            style.top = top;
        }

        public void Close()
        {
            FadeOut();       
        }

        private void FadeOut()
        {
            task?.Pause();
            task = schedule
                .Execute(() =>
                {
                    var o = Mathf.Clamp01(resolvedStyle.opacity - 0.1f);
                    style.opacity = o;
                    if (o <= 0.0f) style.visibility = Visibility.Hidden;
                })
                .Every(FadeTime) // ms						
                .Until(() => resolvedStyle.opacity <= 0.0f);
        }
    }
}
