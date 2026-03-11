using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    internal class ContextualMenuElement : VisualElement
    {
        #region Fields
        private static readonly Regex sWhitespace = new(@"\s+");

        public static ContextualMenuElement Instance { get; set; }

        internal const int CONTEXTUAL_MENU_HEIGHT = 22;
        internal const int CONTEXTUAL_MENU_WIDTH = 200;

        /// <summary>
        /// List of action container by menu depth.
        /// </summary>
        private List<VisualElement> containerByDepth = new();

        /// <summary>
        /// Associated to first element of <see cref="containerByDepth"/>.
        /// </summary>
        private VisualElement firstButtonContainer;

        /// <summary>
        /// Position (world) where the menu is opened.
        /// </summary>
        public Vector2 OpeningPosition { get; private set; } = Vector2.zero;

        /// <summary>
        /// Was the menu opened on the right side.
        /// </summary>
        private bool openLeft = true;

        /// <summary>
        /// Display header with a search field.
        /// </summary>
        private bool displayHeader = false;

        #region Search Field

        private VisualElement searchContainer;

        private Label headerLabel;

        /// <summary>
        /// View to show all search result.
        /// </summary>
        private ListView searchResultView = null;

        /// <summary>
        /// List of possible actions when the menu opens.
        /// </summary>
        private HashSet<ContextualMenuAction> currentPossibleActions = new();

        /// <summary>
        /// Result of user search.
        /// </summary>
        private List<ContextualMenuAction> searchResults = new();

        private TextField searchField = null;

        #endregion

        #endregion

        internal ContextualMenuElement()
        {
            Instance = this;

            this.name = "contextual-menu";
            this.style.position = Position.Absolute;
            this.style.flexGrow = 1;
            this.style.height = new StyleLength(new Length(100, LengthUnit.Percent));
            this.style.width = new StyleLength(new Length(100, LengthUnit.Percent));

            this.AddToClassList("contextual-menu");

            this.RegisterCallback<MouseDownEvent>(ev =>
            {
                this.CloseMenu();
            });

            this.CloseMenu();

            this.searchContainer = CreateSearchField();
        }

        /// <summary>
        /// Closes contextual menu.
        /// </summary>
        internal void CloseMenu() => this.style.display = DisplayStyle.None;

        /// <summary>
        /// Opens and display menu.
        /// </summary>
        /// <param name="menuContainer"></param>
        /// <param name="position"></param>
        public void Display(ContextualMenuContainer menuContainer, Vector2 position, bool displayHeader, string headerTitle)
        {
            this.searchField.SetValueWithoutNotify(string.Empty);

            this.style.display = DisplayStyle.Flex;

            this.OpeningPosition = position;
            this.displayHeader = displayHeader;
            this.headerLabel.text = headerTitle;

            this.openLeft = Screen.width - position.x < CONTEXTUAL_MENU_WIDTH;

            Task.Run(() =>
            {
                this.currentPossibleActions.Clear();
                SearchForPossibleAction(menuContainer);
                this.currentPossibleActions = this.currentPossibleActions.OrderBy(a => a.label).ToHashSet();
            });

            this.DisplayMenu(menuContainer, 0);
        }

        /// <summary>
        /// Lists of possible possible actions.
        /// </summary>
        /// <param name="container"></param>
        private void SearchForPossibleAction(ContextualMenuContainer container)
        {
            foreach (AbstractContextualMenuItem item in container.actions)
            {
                if (item is ContextualMenuAction action)
                    this.currentPossibleActions.Add(action);
                else if (item is ContextualMenuContainer c)
                    SearchForPossibleAction(c);
            }
        }

        private void DisplayMenu(ContextualMenuContainer menuContainer, int depth)
        {
            VisualElement container = GenerateContainerByDepth(depth);
            float x;

            // 1. Set its position
            if (depth > 0)
            {
                VisualElement parent = this.containerByDepth[depth - 1];

                if (this.openLeft)
                {
                    bool canOpenLeft = parent.worldBound.position.x > CONTEXTUAL_MENU_WIDTH;
                    x = parent.worldBound.position.x + (canOpenLeft ? -1 : 1) * CONTEXTUAL_MENU_WIDTH;
                }
                else
                {
                    bool canOpenRight = Screen.width - parent.worldBound.position.x > 2 * CONTEXTUAL_MENU_WIDTH;
                    x = parent.worldBound.position.x + (canOpenRight ? 1 : -1) * CONTEXTUAL_MENU_WIDTH;
                }
            }
            else
            {
                if (this.openLeft)
                    x = this.OpeningPosition.x - CONTEXTUAL_MENU_WIDTH;
                else
                    x = this.OpeningPosition.x;
            }

            float y = (menuContainer.btn != null) ? menuContainer.btn.worldBound.y : this.OpeningPosition.y;
            container.transform.position = new Vector2(x, y);

            // 2. Compute menu height
            float height = 0;

            var buttonContainer = new VisualElement();
            container.Add(buttonContainer);

            if (depth == 0)
            {
                this.firstButtonContainer = buttonContainer;

                if (this.displayHeader)
                    height += 45;
            }
            else
            {
                height -= CONTEXTUAL_MENU_HEIGHT;
            }

            foreach (AbstractContextualMenuItem item in menuContainer.actions.OrderBy(a => a.label))
            {
                buttonContainer.Add(GenerateElementForAction(item, depth));
                height += CONTEXTUAL_MENU_HEIGHT;
            }

            float availableBottomHeight = Screen.height - container.transform.position.y;
            float availableTopHeight = Screen.height - availableBottomHeight;

            // 3. If menu is open in 30% bottom part of the screen.
            if ((container.transform.position.y / Screen.height) > .7f)
            {
                container.transform.position -= Vector3.up * System.Math.Min(height, (availableTopHeight - 10));
                container.style.maxHeight = availableTopHeight - 10;
            }
            else
            {
                container.style.maxHeight = availableBottomHeight - 10;
            }

            if (depth == 0)
            {
                this.searchField?.Focus();
            }
        }

        /// <summary>
        /// Returns a VisualElement to display a menu.
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        private VisualElement GenerateContainerByDepth(int depth)
        {
            VisualElement container;

            if (this.containerByDepth.Count < depth + 1)
            {
                container = new ScrollView { name = "contextual-menu-container-depth-" + depth };
                container.style.width = CONTEXTUAL_MENU_WIDTH;
                container.style.position = Position.Absolute;
                container.AddToClassList("contextual-menu-container");
                this.Add(container);
                this.containerByDepth.Add(container);
            }
            else
            {
                container = this.containerByDepth[depth];
                container.Clear();

                int n = this.containerByDepth.Count;
                for (int i = depth + 1; i < n; i++)
                {
                    this.containerByDepth.Last().RemoveFromHierarchy();
                    this.containerByDepth.Remove(this.containerByDepth.Last());
                }
            }

            if (depth == 0 && this.displayHeader)
                container.Add(this.searchContainer);

            return container;
        }

        /// <summary>
        /// Returns a VisualElement to display a menu entry.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="depth"></param>
        /// <returns></returns>
        private VisualElement GenerateElementForAction(AbstractContextualMenuItem item, int depth)
        {
            var btn = new Button { text = item.label };
            btn.AddToClassList("contextual-menu-item");

            if (item is ContextualMenuContainer)
            {
                var label = new Label(">");
                btn.Add(label);
            }

            btn.RegisterCallback<MouseEnterEvent>(ev =>
            {
                if (item is ContextualMenuContainer c)
                {
                    c.btn = btn;
                    this.DisplayMenu(c, depth + 1);
                }
                else
                {
                    int n = this.containerByDepth.Count;
                    for (int i = depth + 1; i < n; i++)
                    {
                        this.containerByDepth.Last().RemoveFromHierarchy();
                        this.containerByDepth.Remove(this.containerByDepth.Last());
                    }
                }
            });

            if (item is ContextualMenuAction actionItem)
            {
                btn.clickable.clicked += () =>
                {
                    actionItem.action?.Invoke();
                    this.CloseMenu();
                };
            }

            return btn;
        }

        /// <summary>
        /// Creates a VisualElement to enable user to search.
        /// </summary>
        /// <returns></returns>
        private VisualElement CreateSearchField()
        {
            var searchContainer = new VisualElement { name = "contextual-menu-container__search" };
            searchContainer.AddToClassList(searchContainer.name);

            this.headerLabel = new Label("Create node") { name = "contextual-menu-container__search__label" };
            this.headerLabel.AddToClassList(this.headerLabel.name);
            searchContainer.Add(this.headerLabel);

            this.searchField = new TextField
            {
                name = "contextual-menu-container__search__input",
                selectAllOnFocus = true
            };
            this.searchField.AddToClassList(this.searchField.name);
            searchContainer.Add(this.searchField);

            this.searchField.RegisterCallback<MouseDownEvent>(e => e.StopPropagation());
            this.searchField.RegisterValueChangedCallback(e => Search(e));
            this.searchField.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Return && this.searchResults.Count > 0)
                {
                    this.searchResults[0].action?.Invoke();
                    CloseMenu();
                }
            });

            this.searchResultView = new ListView
            {
                itemsSource = this.searchResults,
                focusable = false
            };

            this.searchResultView.makeItem += () =>
            {
                var btn = new Button();
                btn.AddToClassList("contextual-menu-item");
                btn.clickable.clicked += () =>
                {
                    (btn.userData as ContextualMenuAction)?.action?.Invoke();
                    this.CloseMenu();
                };

                return btn;
            };

            this.searchResultView.bindItem += (element, index) =>
            {
                if (element is Button btn)
                {
                    string category = string.Empty;

                    if (this.searchResults[index].parent is not null && !string.IsNullOrEmpty(this.searchResults[index].parent.label))
                        category = $" <i>({this.searchResults[index].parent.label})</i>";

                    btn.text = this.searchResults[index].label + category;
                    btn.userData = this.searchResults[index];
                }
            };

            return searchContainer;
        }

        /// <summary>
        /// Handles user search.
        /// </summary>
        /// <param name="e"></param>
        private void Search(ChangeEvent<string> e)
        {
            if (string.IsNullOrEmpty(e.previousValue) && !string.IsNullOrEmpty(e.newValue))
            {
                this.containerByDepth[0].Add(this.searchResultView);
                this.firstButtonContainer.RemoveFromHierarchy();

                for (int i = 1; i < this.containerByDepth.Count; i++)
                {
                    this.containerByDepth.Last().RemoveFromHierarchy();
                    this.containerByDepth.Remove(this.containerByDepth.Last());
                }
            }
            else if (!string.IsNullOrEmpty(e.previousValue) && string.IsNullOrEmpty(e.newValue))
            {
                this.searchResultView.RemoveFromHierarchy();
                this.containerByDepth[0].Add(this.firstButtonContainer);
            }

            this.searchResults.Clear();

            if (!string.IsNullOrEmpty(e.newValue))
            {
                string full = e.newValue.ToLower();
                string fullNoSpace = sWhitespace.Replace(full, "");

                HashSet<ContextualMenuAction> res = new();

                bool Predicate(ContextualMenuAction action)
                {
                    string label = action.label.ToLower();
                    string labelNoSpace = sWhitespace.Replace(label, "");

                    return labelNoSpace.Contains(fullNoSpace);
                }

                foreach (ContextualMenuAction item in this.currentPossibleActions.Where(Predicate))
                {
                    res.Add(item);
                }

                this.searchResults.AddRange(res);
            }

            this.searchResultView.Rebuild();
        }
    }

    /// <summary>
    /// Base class for a <see cref="ContextualMenuElement"/>
    /// </summary>
    public abstract class AbstractContextualMenuItem
    {
        public ContextualMenuContainer parent = null;

        public string label;
    }

    /// <summary>
    /// <see cref="ContextualMenuElement"/> folder entry.
    /// </summary>
    public class ContextualMenuContainer : AbstractContextualMenuItem
    {
        public IReadOnlyCollection<AbstractContextualMenuItem> actions = new List<AbstractContextualMenuItem>();

        public VisualElement btn;

        public void AddAction(AbstractContextualMenuItem action)
        {
            action.parent = this;
            (this.actions as List<AbstractContextualMenuItem>).Add(action);
        }

        public AbstractContextualMenuItem Find(Predicate<AbstractContextualMenuItem> predicate) => (this.actions as List<AbstractContextualMenuItem>).Find(predicate);
    }

    /// <summary>
    /// <see cref="ContextualMenuElement"/> action entry.
    /// </summary>
    public class ContextualMenuAction : AbstractContextualMenuItem
    {
        public System.Action action;
    }
}