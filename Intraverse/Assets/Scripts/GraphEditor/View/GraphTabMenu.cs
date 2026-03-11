using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.View.Manipulator;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    public abstract class GraphTabMenu<T, C> where T : GraphTabMenuTab where C : GraphTabMenuTabContent
    {
        #region Const
        private const string HEADER_BAR_NAME = "inspector-side-header";
        private const string TAB_HEADER_CLASS = "tab-header-vertical";
        private const string TAB_HEADER_CLASS_SELECTED = "tab-header-vertical--selected";

        private const string TAB_HEADER_RIGHT = "tab-header-right";
        private const string TAB_HEADER_LEFT = "tab-header-left";

        private const string CONTENT_HEADER_NAME = "tab-content-header";
        private const string CONTENT_CONTAINER_NAME = "tab-content-container";
        private const int TAB_HEADER_LABEL_LENGTH_FACTOR = 6;
        private const int TAB_HEADER_LABEL_LENGTH_BASE = 6;
        #endregion Const

        protected VisualElement header;
        protected ScrollView contentContainer;
        protected List<T> tabs;
        protected T current;
        protected C tabContent;
        protected GraphWindow window;

        protected bool IsRight { get; private set; }

        IManipulator currentHeaderManipulator;

        public GraphTabMenu(GraphWindow window, VisualElement inspector, bool isRight)
        {
            this.IsRight = isRight;

            PreInit(window, inspector);

            this.window = window;
            Debug.Assert(inspector != null);

            this.contentContainer = inspector.Q<ScrollView>(CONTENT_CONTAINER_NAME);
            Debug.Assert(this.contentContainer != null);

            InitTabs();

            this.tabContent = CreateTabContent(inspector.Q<VisualElement>(CONTENT_HEADER_NAME));
            Debug.Assert(this.tabContent != null);

            BindHeader(inspector);

            window.OnGraphDisplayed += OnGraphDisplayed;
        }

        protected virtual void PreInit(GraphWindow window, VisualElement inspector)
        { }

        protected virtual void InitTabs()
        {
            this.tabs = new();
        }

        protected virtual C CreateTabContent(VisualElement v)
        {
            return new GraphTabMenuTabContent(v) as C;
        }

        #region Binding

        /// <summary>
        /// Bind the vertical tab header and create tabs button.
        /// The first tab is selected.
        /// </summary>
        /// <param name="inspector"></param>
        private void BindHeader(VisualElement inspector)
        {
            this.header = inspector.Q<VisualElement>(HEADER_BAR_NAME);

            if (this.tabs.Count > 1)
                foreach (T tab in this.tabs)
                    CreateTabHeaderButton(tab);
            else
                this.header.style.display = DisplayStyle.None;

            if (this.tabs.Count > 0)
                Select(this.tabs.First());
        }

        /// <summary>
        /// Create header button for a given tab.
        /// </summary>
        /// <param name="tab"></param>
        protected virtual void CreateTabHeaderButton(T tab)
        {
            void ClickAction() { Select(tab); }

            tab.header = new(ClickAction);
            tab.header.AddToClassList(TAB_HEADER_CLASS);
            tab.header.AddToClassList(this.IsRight ? TAB_HEADER_RIGHT : TAB_HEADER_LEFT);

            Label label = new(tab.name);
            label.style.height = tab.name.Length * TAB_HEADER_LABEL_LENGTH_FACTOR + TAB_HEADER_LABEL_LENGTH_BASE;
            if (!string.IsNullOrEmpty(tab.tooltip))
                label.AddManipulator(new TooltipManipulator(this.window.WindowElement) { Tooltip = tab.tooltip });
            tab.header.Add(label);
            this.header.Add(tab.header);
        }

        /// <summary>
        /// Select a tab
        /// </summary>
        /// <param name="tab"></param>
        protected virtual void Select(T tab)
        {
            if (tab == null || tab == this.current)
                return;

            this.current?.header.RemoveFromClassList(TAB_HEADER_CLASS_SELECTED);
            this.current = tab;
            tab.header?.AddToClassList(TAB_HEADER_CLASS_SELECTED);
            this.tabContent.header.text = tab.name;

            if (this.currentHeaderManipulator != null)
            {
                this.current.header.RemoveManipulator(this.currentHeaderManipulator);
                this.currentHeaderManipulator = null;
            }

            if (!string.IsNullOrEmpty(tab.tooltip))
            {
                this.currentHeaderManipulator = new TooltipManipulator(this.window.WindowElement) { Tooltip = tab.tooltip };
                this.tabContent.header.AddManipulator(this.currentHeaderManipulator);
            }

            this.contentContainer.Clear();
        }

        #endregion

        protected virtual void OnGraphDisplayed(Graph graph) { }
    }
}
