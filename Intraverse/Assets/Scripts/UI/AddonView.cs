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
        private static inetum.unityUtils.SizeSuffixer Suffixer;
        private const string addonEntryName = "addon-entry";
        private const string addonEntrySelectedName = "addon-entry-selected";
        private const string addonEntryHoverName = "addon-entry-hover";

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

        private readonly AddonMemoryComparer comparer = new AddonMemoryComparer();

        private readonly List<VisualElement> newScenarioTableEntries = new List<VisualElement>();


        public AddonView(VisualElement AddonContainer)
        {
            if (Suffixer == null) Suffixer = new inetum.unityUtils.SizeSuffixer("bytes", "B");
            this.root = AddonContainer;
            SetAddonView();
        }

        private void SetAddonView()
        {
            //addon-table-header-selected
            addonTableEntriesContainer = root.Q<VisualElement>("addon-table-container");

            addonSearch = root.Q<TextField>("addon-search-field");
            addonSearch.value = "";
            addonSearchButton = root.Q<Button>("search-addon");

            addonDeleteSearchButton = root.Q<Button>("delete-addon");

            addonNameEntryLabel = root.Q<Button>("addon-table-header-name");
            addonNameEntryLabelArrowUp = addonNameEntryLabel.Q<VisualElement>("sort-up");
            addonNameEntryLabelArrowDown = addonNameEntryLabel.Q<VisualElement>("sort-down");

            addonSizeEntryLabel = root.Q<Button>("addon-table-header-size");
            addonSizeEntryLabelArrowUp = addonSizeEntryLabel.Q<VisualElement>("sort-up");
            addonSizeEntryLabelArrowDown = addonSizeEntryLabel.Q<VisualElement>("sort-down");

            addonSelectedEntryLabel = root.Q<Button>("addon-table-header-selected");
            addonSelectedEntryLabelArrowUp = addonSelectedEntryLabel.Q<VisualElement>("sort-up");
            addonSelectedEntryLabelArrowDown = addonSelectedEntryLabel.Q<VisualElement>("sort-down");

            mode = AddonMemoryComparer.Mode.Name;

            addonSearchButton.clickable.clicked += () =>
            {
                ReorganizeEntries(addonSearch.value);
            };

            addonDeleteSearchButton.clickable.clicked += () =>
            {
                addonSearch.value = "";
                ReorganizeEntries();
            };

            addonNameEntryLabel.clickable.clicked += () =>
            {
                searchAddonByAntiAlphabetical = mode == AddonMemoryComparer.Mode.Name ? !searchAddonByAntiAlphabetical : false;
                mode = AddonMemoryComparer.Mode.Name;

                SortDisplay(true);
                ReorganizeEntries(addonSearch.value);
            };

            addonSizeEntryLabel.clickable.clicked += () =>
            {
                searchAddonByAntiAlphabetical = mode == AddonMemoryComparer.Mode.Size ? !searchAddonByAntiAlphabetical : false;
                mode = AddonMemoryComparer.Mode.Size;

                SortDisplay(false);
                ReorganizeEntries(addonSearch.value);
            };

            addonSelectedEntryLabel.clickable.clicked += () =>
            {
                selectedSort += 1;

                if (selectedSort > 1)
                    selectedSort = -1;

                addonSelectedEntryLabelArrowDown.style.display = selectedSort == -1 ? DisplayStyle.Flex : DisplayStyle.None;
                addonSelectedEntryLabelArrowUp.style.display = selectedSort == 1 ? DisplayStyle.Flex : DisplayStyle.None;

                ReorganizeEntries(addonSearch.value);
            };

            addonSearch.RegisterValueChangedCallback((s) => { ReorganizeEntries(addonSearch.value); });
            addonSearch.RegisterCallback<FocusOutEvent>((s) => { ReorganizeEntries(addonSearch.value); });
        }

        private void SortDisplay(bool SortByName)
        {
            addonNameEntryLabelArrowUp.style.display = !SortByName || !searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            addonNameEntryLabelArrowDown.style.display = !SortByName || searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            addonSizeEntryLabelArrowUp.style.display = SortByName || !searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
            addonSizeEntryLabelArrowDown.style.display = SortByName || searchAddonByAntiAlphabetical ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void SetDisplay()
        {
            searchAddonByAntiAlphabetical = false;
            mode = AddonMemoryComparer.Mode.Name;

            addonSelectedEntryLabelArrowDown.style.display = DisplayStyle.None;
            addonSelectedEntryLabelArrowUp.style.display = DisplayStyle.None;

            SortDisplay(true);
        }

        public void CleanEntries()
        {
            foreach (VisualElement element in newScenarioTableEntries)
                element.RemoveFromHierarchy();

            newScenarioTableEntries.Clear();
        }

        public void ReorganizeEntries(string filter = null, bool clean = true)
        {
            comparer.mode = mode;
            comparer.inverted = searchAddonByAntiAlphabetical;
            comparer.selectedSort = selectedSort;

            if (clean)
            {
                foreach (VisualElement element in newScenarioTableEntries)
                    element.RemoveFromHierarchy();
            }

            var list = (string.IsNullOrEmpty(filter) ?
                        newScenarioTableEntries :
                        newScenarioTableEntries.Where(a => (a.userData as Addon.AddonMemory).addon.name.ToLower().Contains(filter.ToLower())))
                .OrderBy(a => (a.userData as Addon.AddonMemory), comparer)
                .ToList();

            foreach (VisualElement element in list)
                addonTableEntriesContainer.Add(element);
        }

        public class AddonMemoryComparer : IComparer<Addon.AddonMemory>
        {
            public enum Mode { Name, Size };
            public Mode mode;
            public bool inverted;
            public int selectedSort;

            private int factor => inverted ? -1 : 1;

            public AddonMemoryComparer()
            {
                mode = Mode.Name;
                inverted = false;
                selectedSort = 0;
            }

            public int Compare(Addon.AddonMemory x, Addon.AddonMemory y)
            {
                if (selectedSort == 0)
                    return _Compare(x, y);

                int comp = x.selected.CompareTo(y.selected);

                return (comp == 0) ? _Compare(x, y) : (selectedSort * comp);
            }

            private int _Compare(Addon.AddonMemory x, Addon.AddonMemory y)
            {
                switch (mode)
                {
                    case Mode.Name:
                        return CompareName(x, y, factor);
                    case Mode.Size:
                        return CompareSize(x, y, factor);
                    default:
                        throw new Exception($"Missing case {mode}");
                }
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
            var addons = newScenarioTableEntries.Select(e => e.userData as Addon.AddonMemory).Where(e => e != null && (e.selected || e.locked)).ToList();
            IEnumerable<Addon.AddonMemory> addonsToDl = addons.Where(a => !a.local && !a.alreadyInScene);

            if (addonsToDl.Count() > 0)
            {
                long size = addonsToDl.Select(a => a.version.size).Aggregate((a, b) => a + b);

                UIManager.Instance.AddonDownloadPopup.OpenAddonDownloadPopup(
                    addonsToDl.Count().ToString(),
                    size < 1 ? "NA" : Suffixer.SizeSuffix(size),
                    () => { accepted?.Invoke(addons); },
                    () => { denied?.Invoke(); });
            }
            else
                accepted?.Invoke(addons);
        }

        public void PopulateAddonNTemplateEntries(IEnumerable<Addon.AddonMemory> addons)
        {
            CleanEntries();

            foreach (Addon.AddonMemory addonMemory in addons)
            {
                VisualElement element = UIManager.Instance.factoryAddonEntry.CloneTree();

                element.userData = addonMemory;
                VisualElement child = element.Children().First();

                element.Q<Label>("addon-entry-name").text = addonMemory.addon.name;
                element.Q<Label>("addon-entry-version").text = addonMemory.version.version;
                element.Q<Label>("addon-entry-size").text = addonMemory.version.size == 0 ? "NA" : Suffixer.SizeSuffix(addonMemory.version.size).ToString();
                element.Q<Label>("addon-entry-description").text = addonMemory.version.description;
                element.Q<VisualElement>("lock-icon").style.display = addonMemory.locked ? DisplayStyle.Flex : DisplayStyle.None;
                element.Q<VisualElement>("download-icon").style.display = addonMemory.local ? DisplayStyle.Flex : DisplayStyle.None;

                Toggle toggle = element.Q<Toggle>("addon-select-toggle");
                toggle.style.display = !addonMemory.locked ? DisplayStyle.Flex : DisplayStyle.None;

                var toggleField = new CustomToggleField(toggle, addonMemory.selected);

                if (addonMemory.locked)
                {
                    element.AddToClassList(addonEntrySelectedName);
                    element.RemoveFromClassList(addonEntryName);
                }
                else
                {
                    child.AddToClassList(addonMemory.selected ? addonEntrySelectedName : addonEntryName);
                    child.RemoveFromClassList(!addonMemory.selected ? addonEntrySelectedName : addonEntryName);
                }

                toggle.RegisterValueChangedCallback(e =>
                {
                    changeState(child, e.newValue, addonMemory.selected);

                    addonMemory.selected = e.newValue;
                });

                element.RegisterCallback<MouseDownEvent>((e) =>
                {
                    changeState(child, !addonMemory.selected, addonMemory.selected);

                    addonMemory.selected = !addonMemory.selected;
                    toggle.value = addonMemory.selected;
                });

                //addonTableEntriesContainer.Add(element);
                newScenarioTableEntries.Add(element);
            }

            ReorganizeEntries(addonSearch.value, false);
        }

        private void changeState(VisualElement e, bool selected, bool wasSelected)
        {
            if (selected == wasSelected)
                return;

            string newClass;
            string oldClass;

            newClass = selected ? addonEntrySelectedName : addonEntryName;
            oldClass = wasSelected ? addonEntrySelectedName : addonEntryName;

            e.AddToClassList(newClass);
            e.RemoveFromClassList(oldClass);
        }
    }
}