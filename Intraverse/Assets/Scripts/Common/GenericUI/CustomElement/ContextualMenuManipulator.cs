#if UNITY_REFERENCES
using System;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement
{
    public class ContextualMenuManipulator : MouseManipulator
    {
        private Action<ContextualMenuContainer> fillMenu;

        private Func<bool> canOpenMenu;

        private bool displayHeader = false;

        private string header = "";

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fillMenu">Action to fill the given menu</param>
        /// <param name="canOpen">Add a filter to check if the menu can be opened or not</param>
        /// <param name="displayHeader">Display a header with a search field ?</param>
        /// <param name="header">Header title if displayHeader is true</param>
        public ContextualMenuManipulator(Action<ContextualMenuContainer> fillMenu, Func<bool> canOpen = null, bool displayHeader = false, string header = "") : base()
        {
            this.activators.Clear();
            this.activators.Add(new() { button = MouseButton.RightMouse });

            this.fillMenu = fillMenu;
            this.canOpenMenu = canOpen;
            this.displayHeader = displayHeader;
            this.header = header;
        }

        protected override void RegisterCallbacksOnTarget() => this.target.RegisterCallback<MouseDownEvent>(MouseDown);

        protected override void UnregisterCallbacksFromTarget() => this.target.UnregisterCallback<MouseDownEvent>(MouseDown);

        private void MouseDown(MouseDownEvent ev)
        {
            if (!CanStartManipulation(ev))
                return;

            if (this.canOpenMenu is not null && !this.canOpenMenu())
                return;

            ContextualMenuContainer menu = new();

            this.fillMenu?.Invoke(menu);

            ContextualMenuElement.Instance.Display(menu, this.target.LocalToWorld(ev.localMousePosition), this.displayHeader, this.header);
        }
    }
}
#endif