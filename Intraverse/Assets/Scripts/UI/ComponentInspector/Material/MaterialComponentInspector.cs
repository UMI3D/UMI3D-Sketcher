using DigitalTwinMaker.Assets;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using Gfi.Utils.Json;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class MaterialComponentInspector : AbstractModifierInspector
    {
        private string[] choices;
        private VisualTreeAsset MaterialListItemTemplate;
        private VisualElement overriderContainer;
        private Label notOverridableLabel;
        private readonly List<LocalOverriderData> items = new();

        private class LocalOverriderData
        {
            public List<string> overrider = null;
            public MaterialAssetItem asset = null;

            public LocalOverriderData()
            { }

            public LocalOverriderData(OverriderData data)
            {
                Update(data);
            }

            public void Update(OverriderData data)
            {
                this.overrider = data.overrider;
                this.asset = AssetsPanel.Instance.FindAssetItem(data.materialId) as MaterialAssetItem;
            }

            public OverriderData Data()
            {
                return new OverriderData(this.overrider, this.asset?.Id);
            }

            public void Bind(VisualElement item, string[] Choices)
            {
                if (item.userData is ItemBindingContainer data)
                {
                    data.Update(this);

                    data.materialInput.SetValueWithoutNotify(this.asset);

                    data.dropdownMenu.ClearChoices();
                    if (Choices != null)
                    {
                        data.dropdownMenu.AddChoices(Choices);
                        data.dropdownMenu.SetValue(this.overrider);
                    }

                    data.typeDisplayer.text = this.asset?.ComponentInformation?.label;
                }
            }

            public override string ToString()
            {
                return this.overrider + " : " + this.asset?.Id;
            }
        }

        private ListView OverridersList;

        public MaterialComponentInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            this.MaterialListItemTemplate = UnityEngine.Resources.Load<VisualTreeAsset>("componentMaterialItem");
            //            "OverridersList""addOverrider""removeOverrider"

            this.overriderContainer = this.inspectorUi.Q<VisualElement>("overriders");
            this.notOverridableLabel = this.inspectorUi.Q<Label>("notOverridableLabel");
            this.notOverridableLabel.visible = false;
            this.overriderContainer.visible = true;

            Button AddButton = this.inspectorUi.Q<Button>("addOverrider");
            Button removeButton = this.inspectorUi.Q<Button>("removeOverrider");
            this.OverridersList = this.inspectorUi.Q<ListView>("OverridersList");

            UnityEngine.Debug.Assert(this.MaterialListItemTemplate != null);
            UnityEngine.Debug.Assert(AddButton != null);
            UnityEngine.Debug.Assert(removeButton != null);
            UnityEngine.Debug.Assert(this.OverridersList != null);

            AddButton.clicked += AddButton_clicked;
            removeButton.clicked += RemoveButton_clicked;

            this.OverridersList.makeItem = () => GetNewItem();
            this.OverridersList.bindItem = (e, i) =>
            {
                if (i < this.items.Count)
                    this.items[i].Bind(e, this.choices);

            };
            this.OverridersList.itemHeight = 100;
            this.OverridersList.itemsSource = this.items;

            RefreshList();

            this.inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(this.Components[0], this.label);
            };
        }

        private VisualElement GetNewItem()
        {
            TemplateContainer item = this.MaterialListItemTemplate.CloneTree();
            item.AddToClassList("materialListItem");
            BindItemUI(item);
            return item;
        }

        private void RemoveButton_clicked()
        {
            IEnumerable<object> selectedItems = this.OverridersList.selectedItems;
            if (selectedItems != null && selectedItems.Count() > 0)
            {
                var datas = new List<OverriderData>();
                foreach (object item in selectedItems)
                    if (item is LocalOverriderData overrider)
                    {
                        datas.Add(overrider.Data());
                        this.items.Remove(overrider);
                    }

                if (datas.Count > 0)
                {
                    var message = new MaterialComponentMessageRemoveOverriders() { datas = datas };
                    SketchAPI.SendMessageToComponents(message, this.Components, true);
                    RefreshList();
                }
            }
        }

        private void AddButton_clicked()
        {
            var item = new LocalOverriderData();
            this.items.Add(item);

            RefreshList();

            var message = new MaterialComponentMessageAddOverrider() { data = item.Data() };
            SketchAPI.SendMessageToComponents(message, this.Components, true);
        }

        private void RefreshList()
        {
            if (this.choices == null || this.choices.Length == 0)
            {
                if (!this.notOverridableLabel.visible)
                {
                    this.notOverridableLabel.visible = true;
                    this.overriderContainer.visible = false;
                }
            }
            else
            {
                if (this.notOverridableLabel.visible)
                {
                    this.notOverridableLabel.visible = false;
                    this.overriderContainer.visible = true;
                }

                this.OverridersList.Rebuild();
                this.OverridersList.style.height = UnityEngine.Mathf.Min(this.items.Count * this.OverridersList.itemHeight, 300);
            }
        }

        private class ItemBindingContainer
        {
            public CustomMultiDropdownMenu<string> dropdownMenu;
            public CustomAssetInput materialInput;
            public Label typeDisplayer;
            public LocalOverriderData data;

            public ItemBindingContainer(CustomMultiDropdownMenu<string> dropdownMenu, CustomAssetInput materialInput, Label typeDisplayer)
            {
                this.dropdownMenu = dropdownMenu;
                this.materialInput = materialInput;
                this.typeDisplayer = typeDisplayer;
                this.data = null;
            }

            public void Update(LocalOverriderData data)
            {
                this.data = data;
            }
        }

        private void BindItemUI(VisualElement item)
        {
            var TypeToOverride = new CustomMultiDropdownMenu<string>("", item.Q<VisualElement>("dropdownMenuNoLabel"));
            Button EditButton = item.Q<Button>("editBtn");
            CustomAssetInput materialInput = item.Q<CustomAssetInput>();
            Label typeDisplayer = item.Q<Label>("assetTypeLabel");

            EditButton.clicked += () => EditButton_clicked(item);

            materialInput.SetUp("", CheckIfMaterialAllowed, "Material");
            materialInput.OnValueChanged += (v) => Model_OnValueChanged(item, v);

            TypeToOverride.OnValueChanged += (v) => Dropdown_OnValueChanged(item, v);

            item.userData = new ItemBindingContainer(TypeToOverride, materialInput, typeDisplayer);
        }

        private void Dropdown_OnValueChanged(VisualElement item, List<string> value)
        {
            if (item.userData is ItemBindingContainer overrider && overrider.data != null)
            {
                overrider.data.overrider = value;
                var message = new MaterialComponentMessageUpdateOverrider() { data = overrider.data.Data(), position = this.items.IndexOf(overrider.data) };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            }
        }

        private void Model_OnValueChanged(VisualElement item, IDragForAssetInput val)
        {
            if ((val is MaterialAssetItem || val is null) && item.userData is ItemBindingContainer overrider && overrider.data != null)
            {
                overrider.data.asset = (val as MaterialAssetItem);
                overrider.typeDisplayer.text = overrider.data.asset?.ComponentInformation?.label;
                var message = new MaterialComponentMessageUpdateOverrider() { data = overrider.data.Data(), position = this.items.IndexOf(overrider.data) };
                SketchAPI.SendMessageToComponents(message, this.Components, true);
            }
        }

        private void EditButton_clicked(VisualElement item)
        {
            if (item.userData is ItemBindingContainer overrider && overrider.data?.asset != null && SketchAPI.CanEditMaterial(overrider.data.asset))
                UIManager.Instance.OpenMaterialEditorPopUp(overrider.data.asset);
        }

        public override void UpdateUI()
        {
            foreach (AbstractComponent component in this.Components)
                if (component.GetInformation() is AbstractMaterialComponentMessage message)

                    switch (message)
                    {
                        case MaterialComponentMessage materialComponentMessage:
                            this.items.Clear();
                            this.items.AddRange(materialComponentMessage.datas.Select(o => new LocalOverriderData(o)));
                            this.choices = materialComponentMessage.choices;

                            RefreshList();
                            break;

                        case MaterialComponentMessageAddOverrider add:
                            this.items.Add(new LocalOverriderData(add.data));
                            RefreshList();
                            break;

                        case MaterialComponentMessageRemoveOverriders rem:
                            if (rem.datas != null)
                            {
                                rem.datas.ForEach(
                                    o =>
                                    {
                                        int index = this.items.FindIndex(i => i.overrider == o.overrider && i.asset?.Id == o.materialId);
                                        if (index >= 0)
                                            this.items.RemoveAt(index);
                                    });
                                RefreshList();
                            }

                            break;

                        case MaterialComponentMessageUpdateOverrider update:
                            if (this.items.Count > update.position && update.position <= 0)
                            {
                                this.items[update.position].Update(update.data);
                                RefreshList();
                            }

                            break;

                        case MaterialComponentMessageSwapOverriders swap:
                            if ((swap.positionA != swap.positionB)
                                && this.items.Count > swap.positionB && swap.positionB <= 0
                                && this.items.Count > swap.positionA && swap.positionA <= 0)
                            {
                                (this.items[swap.positionB], this.items[swap.positionA]) = (this.items[swap.positionA], this.items[swap.positionB]);
                                RefreshList();
                            }

                            break;
                    }
        }

        private bool CheckIfMaterialAllowed(IDragForAssetInput item)
        {
            if (item is not MaterialAssetItem resource)
                return false;
            return resource.Type == AssetType.Material;
        }
    }

    public class OverriderData : JsonEntity
    {
        public List<string> overrider;
        public string materialId;

        public OverriderData()
        {
        }

        public OverriderData(List<string> overrider, string materialId)
        {
            this.overrider = overrider;
            this.materialId = materialId;
        }

        public override string ToString()
        {
            return this.overrider + " : " + this.materialId;
        }
    }

    public class AbstractMaterialComponentMessage : AbstractComponentMessage
    {
    }

    public class MaterialComponentMessage : AbstractMaterialComponentMessage
    {
        public List<OverriderData> datas;
        public string[] choices;
    }

    public class MaterialComponentMessageAddOverrider : AbstractMaterialComponentMessage
    {
        public OverriderData data;
    }

    public class MaterialComponentMessageRemoveOverriders : AbstractMaterialComponentMessage
    {
        public List<OverriderData> datas;
    }

    public class MaterialComponentMessageUpdateOverrider : AbstractMaterialComponentMessage
    {
        public int position;
        public OverriderData data;
    }

    public class MaterialComponentMessageSwapOverriders : AbstractMaterialComponentMessage
    {
        public int positionA;
        public int positionB;
    }
}