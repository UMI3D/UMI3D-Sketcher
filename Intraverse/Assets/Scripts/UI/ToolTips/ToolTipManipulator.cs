using DigitalTwinMaker.UI.ToolTips;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI.Manipulators
{
    public class ToolTipManipulator : Manipulator
    {
        ToolTip toolTip = null;
        ToolTipData toolTipData = null;
        VisualElement eventRef = null;

        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="tooltip">a tooltip object already instantiated</param>
        /// <param name="hint">tell where its suppose to show</param>
        public ToolTipManipulator(ToolTip tooltip, ToolTipPositionningHint hint)
        {
            this.toolTip = tooltip;
            toolTipData = new ToolTipData(target, hint);
        }

        /// <summary>
        /// Constructor when unity is not cooperative [flex box issue for container on the sides]
        /// </summary>
        /// <param name="tooltip">a tooltip object already instantiated</param>
        /// <param name="hint">tell where its suppose to show</param>
        /// <param name="eventRef">the visual elements you want to consider to show the wanted object tooltip</param>
        public ToolTipManipulator(ToolTip tooltip, ToolTipPositionningHint hint, VisualElement eventRef)
        {
            this.toolTip = tooltip;
            toolTipData = new ToolTipData(target, hint);
            this.eventRef = eventRef;
        }


        protected override void RegisterCallbacksOnTarget()
        {
            if (eventRef == null)
            {
                target.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
                target.RegisterCallback<MouseOutEvent>(OnMouseExit);
            }
            else
            {
                eventRef.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
                eventRef.RegisterCallback<MouseOutEvent>(OnMouseExit);
            }
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            if (eventRef == null)
            {
                target.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
                target.UnregisterCallback<MouseOutEvent>(OnMouseExit);
            }
            else
            {
                eventRef.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
                eventRef.UnregisterCallback<MouseOutEvent>(OnMouseExit);
            }
        }

        /// <summary>
        /// When the mouse enter the target
        /// </summary>
        /// <param name="mouseEnterEvent"></param>
        public void OnMouseEnter(MouseEnterEvent mouseEnterEvent)
        {
            toolTip?.Open(target, toolTipData);
        }

        /// <summary>
        /// When the mouseexit the target
        /// </summary>
        /// <param name="mouseOutEvent"></param>
        public void OnMouseExit(MouseOutEvent mouseOutEvent)
        {
            toolTip?.Close();
        }
    }

    public class ToolTipData
    {
        public ToolTipData(VisualElement target, ToolTipPositionningHint hint)
        {
            this.target = target;
            this.hint = hint;
        }

        public VisualElement target;
        public ToolTipPositionningHint hint;
    }

    public enum ToolTipPositionningHint { Top, Bottom, Right, Left}
}

