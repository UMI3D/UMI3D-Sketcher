using DigitalTwinMaker.UI.ToolTips;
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
            this.toolTipData = new ToolTipData(this.target, hint);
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
            this.toolTipData = new ToolTipData(this.target, hint);
            this.eventRef = eventRef;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            if (this.eventRef == null)
            {
                this.target.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
                this.target.RegisterCallback<MouseOutEvent>(OnMouseExit);
            }
            else
            {
                this.eventRef.RegisterCallback<MouseEnterEvent>(OnMouseEnter);
                this.eventRef.RegisterCallback<MouseOutEvent>(OnMouseExit);
            }
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            if (this.eventRef == null)
            {
                this.target.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
                this.target.UnregisterCallback<MouseOutEvent>(OnMouseExit);
            }
            else
            {
                this.eventRef.UnregisterCallback<MouseEnterEvent>(OnMouseEnter);
                this.eventRef.UnregisterCallback<MouseOutEvent>(OnMouseExit);
            }
        }

        /// <summary>
        /// When the mouse enter the target
        /// </summary>
        /// <param name="mouseEnterEvent"></param>
        public void OnMouseEnter(MouseEnterEvent mouseEnterEvent)
        {
            this.toolTip?.Open(this.target, this.toolTipData);
        }

        /// <summary>
        /// When the mouseexit the target
        /// </summary>
        /// <param name="mouseOutEvent"></param>
        public void OnMouseExit(MouseOutEvent mouseOutEvent)
        {
            this.toolTip?.Close();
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

    public enum ToolTipPositionningHint { Top, Bottom, Right, Left }
}

