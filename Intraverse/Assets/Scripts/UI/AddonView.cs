using DigitalTwinMaker.Factory;
using DigitalTwinMaker.Inspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class AddonView
    {
        // Const & Static
        private static inetum.unityUtils.SizeSuffixer suffixer;
        private const string ADDON_ENTRY_CONTAINER_CLASSNAME = "addon-entry-container";
        private const string ADDON_ENTRY_NAME = "addon-entry";
        private const string ADDON_ENTRY_SELECTED_NAME = "addon-entry-selected";
        private const string ADDON_ENTRY_HOVER_NAME = "addon-entry-hover";

        // UI Elements
        private readonly VisualElement root;

        private VisualElement addonTableEntriesContainer;
        private TextField addonSearch;
        private Button addonSearchButton;
        private Button addonDeleteSearchButton;

        private Button addonNameEntryLabel;
        private VisualElement addonNameEntryLabelArrowUp;
        private VisualElement addonNameEntryLabelArrowDown;

        private Button addonSizeEntryLabel;
        private VisualElement addonSizeEntryLabelArrowUp;
        private VisualElement addonSizeEntryLabelArrowDown;

        private Button addonSelectedEntryLabel;
        private VisualElement addonSelectedEntryLabelArrowUp;
        private VisualElement addonSelectedEntryLabelArrowDown;

        // Fields
        private bool searchAddonByAntiAlphabetical = true;
        private AddonMemoryComparer.Mode mode;
        private int selectedSort = 0;

        private readonly AddonMemoryComparer comparer = new();

        private readonly List<VisualElement> newScenarioTableEntries = new();

        public AddonView(VisualElement AddonContainer)
        {
            if (suffixer == null) suffixer = new inetum.unityUtils.SizeSuffixer("bytes", "B");
            this.root = AddonContainer;
            SetAddonView();
        }

        private void SetAddonView()
        {
            //addon-table-header-selected
            this.addonTableEntriesContainer = this.root.Q<VisualElement>("addon-table-container");

            this.addonSearch = this.root.Q<TextField>("addon-search-field");
            this.addonSearch.value = "";
            this.addonSearchButton = this.root.Q<Button>("search-addon");

            this.addonDeleteSearchButton = this.root.Q<Button>("delete-addon");

            this.addonNameEntryLabel = this.root.Q<Button>("addon-table-header-name");
            this.addonNameEntryLabelArrowUp = this.addonNameEntryLabel.Q<VisualElement>("sort-up");
            this.addonNameEntryLabelArrowDown = this.addonNameEntryLabel.Q<VisualElement>("sort-down");

            this.addonSizeEntryLabel = this.root.Q<Button>("addon-table-header-size");
            this.addonSizeEntryLabelArrowUp = this.addonSizeEntryLabel.Q<VisualElement>("sort-up");
            this.addonSizeEntryLabelArrowDown = this.addonSizeEntryLabel.Q<VisualElement>("sort-down");

            this.addonSelectedEntryLabel = this.root.Q<Button>("addon-table-header-selected");
            this.addonSelectedEntryLabelArrowUp = this.addonSelectedEntryLabel.Q<VisualElement>("sort-up");
            this.addonSelectedEntryLabelArrowDown = this.addonSelectedEntryLabel.Q<VisualElement>("sort-down");

            this.mode = AddonMemoryComparer.Mode.Name;

            this.addonSearchButton.clickable.clicked += () =>
            {
                ReorganizeEntries(this.addonSearch.value);
            };

            this.addonDeleteSearchButton.clickable.clicked += () =>
            {
                this.addonSearch.value = "";
                ReorganizeEntries();
            };

            this.addonNameEntryLabel.clickable.clicked += () =>
            {
                this.searchAddonByAntiAlphabetical = this.mode == AddonMemoryComparer.Mode.Name && !this.searchAddonByAntiAlphabetical;
                this.mode = AddonMemoryComparer.Mode.Name;

                SortDisplay(true);
                ReorganizeEntries(this.addonSearch.value);
            };

            this.addonSizeEntryLabel.clickable.clicked += () =>
            {
                this.searchAddonByAntiAlphabetical = this.mode == AddonMemoryComparer.Mode.Size && !this.searchAddonByAntiAlphabetical;
                this.mode = AddonMemoryComparer.Mode.Size;

                SortDisplay(false);
                ReorganizeEntries(this.addonSearch.value);
            };

            this.addonSelectedEntryLabel.clickable.clicked += () =>
            {
                this.selectedSort += 1;

                if (this.selectedSort > 1)
                    this.selectedSort = -1;

                this.addonSelectedEntryLabelArrowDown.style.display = this.selectedSort == -1 ? DisplayStyle.Flex : DisplayStyle.None;
                this.addonSelectedEntryLabelArrowUp.style.display = this.selectedSort == 1 ? DisplayStyle.Flex : DisplayStyle.None;

                ReorganizeEntries(this.addonSearch.value);
            };

            this.addonSearch.RegisterValueChangedCallback((s) => { ReorganizeEntries(this.addonSearch.value); });
            this.addonSearch.RegisterCallback<FocusOutEvent>((s) => { ReorganizeEntries(this.addonSearch.value); });
        }

        private void SortDisplay(bool SortByName)
        {
            this.addonNameEntryLabelArrowUp.style.display = !SortByName || !this.searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            this.addonNameEntryLabelArrowDown.style.display = !SortByName || this.searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            this.addonSizeEntryLabelArrowUp.style.display = SortByName || !this.searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            this.addonSizeEntryLabelArrowDown.style.display = SortByName || this.searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void SetDisplay()
        {
            this.searchAddonByAntiAlphabetical = false;
            this.mode = AddonMemoryComparer.Mode.Name;

            this.addonSelectedEntryLabelArrowDown.style.display = DisplayStyle.None;
            this.addonSelectedEntryLabelArrowUp.style.display = DisplayStyle.None;

            SortDisplay(true);
        }

        public void CleanEntries()
        {
            foreach (VisualElement element in this.newScenarioTableEntries)
                element.RemoveFromHierarchy();

            this.newScenarioTableEntries.Clear();
        }

        public void ReorganizeEntries(string filter = null, bool clean = true)
        {
            this.comparer.mode = this.mode;
            this.comparer.inverted = this.searchAddonByAntiAlphabetical;
            this.comparer.selectedSort = this.selectedSort;

            if (clean)
            {
                foreach (VisualElement element in this.newScenarioTableEntries)
                    element.RemoveFromHierarchy();
            }

            var list = (string.IsNullOrEmpty(filter) ?
                        this.newScenarioTableEntries :
                        this.newScenarioTableEntries.Where(a => (a.userData as Addon.AddonMemory).addon.name.ToLower().Contains(filter.ToLower())))
                .OrderBy(a => (a.userData as Addon.AddonMemory), this.comparer)
                .ToList();

            foreach (VisualElement element in list)
                this.addonTableEntriesContainer.Add(element);
        }

        public class AddonMemoryComparer : IComparer<Addon.AddonMemory>
        {
            public enum Mode { Name, Size };
            public Mode mode;
            public bool inverted;
            public int selectedSort;

            private int Factor => this.inverted ? -1 : 1;

            public AddonMemoryComparer()
            {
                this.mode = Mode.Name;
                this.inverted = false;
                this.selectedSort = 0;
            }

            public int Compare(Addon.AddonMemory x, Addon.AddonMemory y)
            {
                if (this.selectedSort == 0)
                    return CompareByMode(x, y);

                int comp = x.selected.CompareTo(y.selected);

                return (comp == 0) ? CompareByMode(x, y) : (this.selectedSort * comp);
            }

            private int CompareByMode(Addon.AddonMemory x, Addon.AddonMemory y)
            {
                return this.mode switch
                {
                    Mode.Name => CompareName(x, y, this.Factor),
                    Mode.Size => CompareSize(x, y, this.Factor),
                    _ => throw new Exception($"Missing case {this.mode}"),
                };
            }

            private int CompareName(Addon.AddonMemory x, Addon.AddonMemory y, int factor)
            {
                int comp = x.addon.name.CompareTo(y.addon.name);

                return (comp == 0) ? x.version.version.CompareTo(y.version.version) : (factor * comp);
            }

            private int CompareSize(Addon.AddonMemory x, Addon.AddonMemory y, int factor)
            {
                int comp = x.version.size.CompareTo(y.version.size);

                return (comp == 0) ? CompareName(x, y, 1) : (factor * comp);
            }
        }

        public void ValidateAddonList(Action<List<Addon.AddonMemory>> accepted, Action denied)
        {
            var addons = this.newScenarioTableEntries.Select(e => e.userData as Addon.AddonMemory).Where(e => e != null && (e.selected || e.locked)).ToList();
            IEnumerable<Addon.AddonMemory> addonsToDl = addons.Where(a => !a.local && !a.alreadyInScene);

            if (addonsToDl.Count() > 0)
            {
                long size = addonsToDl.Select(a => a.version.size).Aggregate((a, b) => a + b);

                UIManager.Instance.AddonDownloadPopup.OpenAddonDownloadPopup(
                    addonsToDl.Count().ToString(),
                    size < 1 ? "NA" : suffixer.SizeSuffix(size),
                    () => { accepted?.Invoke(addons); },
                    () => { denied?.Invoke(); });
            }
            else
                accepted?.Invoke(addons);
        }

        public void PopulateAddonNTemplateEntries(IEnumerable<Addon.AddonMemory> addons)
        {
            CleanEntries();

            Dictionary<string, int> addonsById = new();
            Dictionary<string, Foldout> addonContainersById = new();

            // 1. Create a foldout ith there are multiple versions of the same addon.
            foreach (Addon.AddonMemory addonMemory in addons)
            {
                string id = addonMemory.addon.addonId;
                if (addonsById.ContainsKey(id))
                    addonsById[id]++;
                else
                    addonsById.Add(id, 1);
            }

            foreach ((string addonId, int count) in addonsById)
            {
                if (count <= 1)
                    continue;

                Foldout container = new() { value = false };
                container.AddToClassList(ADDON_ENTRY_CONTAINER_CLASSNAME);
                this.newScenarioTableEntries.Add(container);
                addonContainersById[addonId] = container;
            }

            // 2. Display addons
            foreach (Addon.AddonMemory addonMemory in addons)
            {
                VisualElement element = UIManager.Instance.factoryAddonEntry.CloneTree();

                element.userData = addonMemory;
                VisualElement child = element.Children().First();

                element.Q<Label>("addon-entry-name").text = addonMemory.addon.name;
                element.Q<Label>("addon-entry-version").text = addonMemory.version.version;
                element.Q<Label>("addon-entry-size").text = addonMemory.version.size == 0 ? "NA" : suffixer.SizeSuffix(addonMemory.version.size).ToString();
                element.Q<Label>("addon-entry-description").text = addonMemory.version.description;
                element.Q<VisualElement>("lock-icon").style.display = addonMemory.locked ? DisplayStyle.Flex : DisplayStyle.None;
                element.Q<VisualElement>("download-icon").style.display = addonMemory.local ? DisplayStyle.Flex : DisplayStyle.None;

                Toggle toggle = element.Q<Toggle>("addon-select-toggle");
                toggle.style.display = !addonMemory.locked ? DisplayStyle.Flex : DisplayStyle.None;

                var toggleField = new CustomToggleField(toggle, addonMemory.selected);

                if (addonMemory.locked)
                {
                    element.AddToClassList(ADDON_ENTRY_SELECTED_NAME);
                    element.RemoveFromClassList(ADDON_ENTRY_NAME);
                }
                else
                {
                    child.AddToClassList(addonMemory.selected ? ADDON_ENTRY_SELECTED_NAME : ADDON_ENTRY_NAME);
                    child.RemoveFromClassList(!addonMemory.selected ? ADDON_ENTRY_SELECTED_NAME : ADDON_ENTRY_NAME);
                }

                toggle.RegisterValueChangedCallback(e =>
                {
                    ChangeState(child, e.newValue, addonMemory.selected);

                    addonMemory.selected = e.newValue;
                });

                element.RegisterCallback<MouseDownEvent>((e) =>
                {
                    ChangeState(child, !addonMemory.selected, addonMemory.selected);

                    addonMemory.selected = !addonMemory.selected;
                    toggle.value = addonMemory.selected;
                });

                if (addonContainersById.TryGetValue(addonMemory.addon.addonId, out Foldout container))
                {
                    container.text = addonMemory.addon.name;
                    container.userData = addonMemory;

                    container.Add(element);

                    if (addonMemory.selected)
                        container.value = true;
                }
                else
                {
                    this.newScenarioTableEntries.Add(element);
                }
            }

            ReorganizeEntries(this.addonSearch.value, false);
        }

        private void ChangeState(VisualElement e, bool selected, bool wasSelected)
        {
            if (selected == wasSelected)
                return;

            string newClass;
            string oldClass;

            newClass = selected ? ADDON_ENTRY_SELECTED_NAME : ADDON_ENTRY_NAME;
            oldClass = wasSelected ? ADDON_ENTRY_SELECTED_NAME : ADDON_ENTRY_NAME;

            e.AddToClassList(newClass);
            e.RemoveFromClassList(oldClass);
        }
    }
}