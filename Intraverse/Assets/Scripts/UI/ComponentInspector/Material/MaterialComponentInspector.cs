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
        private readonly List<LocalOverriderData> items = new List<LocalOverriderData>();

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
                overrider = data.overrider;
                asset = AssetsPanel.Instance.FindAssetItem(data.materialId) as MaterialAssetItem;
            }

            public OverriderData Data()
            {
                return new OverriderData(overrider, asset?.Id);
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
                    data.typeDisplayer.text = asset?.ComponentInformation?.label;
                }
            }

            public override string ToString()
            {
                return overrider + " : " + asset?.Id;
            }
        }

        private ListView OverridersList;

        public MaterialComponentInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {

        }

        public override void BindUI()
        {
            MaterialListItemTemplate = UnityEngine.Resources.Load<VisualTreeAsset>("componentMaterialItem");
            //            "OverridersList""addOverrider""removeOverrider"

            overriderContainer = inspectorUi.Q<VisualElement>("overriders");
            notOverridableLabel = inspectorUi.Q<Label>("notOverridableLabel");
            notOverridableLabel.visible = false;
            overriderContainer.visible = true;

            Button AddButton = inspectorUi.Q<Button>("addOverrider");
            Button removeButton = inspectorUi.Q<Button>("removeOverrider");
            OverridersList = inspectorUi.Q<ListView>("OverridersList");

            UnityEngine.Debug.Assert(MaterialListItemTemplate != null);
            UnityEngine.Debug.Assert(AddButton != null);
            UnityEngine.Debug.Assert(removeButton != null);
            UnityEngine.Debug.Assert(OverridersList != null);

            AddButton.clicked += AddButton_clicked;
            removeButton.clicked += RemoveButton_clicked;


            OverridersList.makeItem = () => GetNewItem();
            OverridersList.bindItem = (e, i) =>
            {
                if (i < items.Count)
                    items[i].Bind(e, choices);

            };
            OverridersList.itemHeight = 100;
            OverridersList.itemsSource = items;

            RefreshList();

            inspectorUi.Q<Button>("remove").clickable.clicked += () =>
            {
                UIManager.Instance.OpenDeleteComponentPopUp(Components[0], label);
            };
        }

        private VisualElement GetNewItem()
        {
            TemplateContainer item = MaterialListItemTemplate.CloneTree();
            item.AddToClassList("materialListItem");
            BindItemUI(item);
            return item;
        }

        private void RemoveButton_clicked()
        {
            IEnumerable<object> selectedItems = OverridersList.selectedItems;
            if (selectedItems != null && selectedItems.Count() > 0)
            {
                var datas = new List<OverriderData>();
                foreach (object item in selectedItems)
                    if (item is LocalOverriderData overrider)
                    {
                        datas.Add(overrider.Data());
                        items.Remove(overrider);
                    }
                if (datas.Count > 0)
                {
                    var message = new MaterialComponentMessageRemoveOverriders() { datas = datas };
                    SketchAPI.SendMessageToComponents(message, Components, true);
                    RefreshList();
                }
            }
        }

        private void AddButton_clicked()
        {
            var item = new LocalOverriderData();
            items.Add(item);

            RefreshList();

            var message = new MaterialComponentMessageAddOverrider() { data = item.Data() };
            SketchAPI.SendMessageToComponents(message, Components, true);
        }

        private void RefreshList()
        {
            if (choices == null || choices.Length == 0)
            {
                if (!notOverridableLabel.visible)
                {
                    notOverridableLabel.visible = true;
                    overriderContainer.visible = false;
                }
            }
            else
            {
                if (notOverridableLabel.visible)
                {
                    notOverridableLabel.visible = false;
                    overriderContainer.visible = true;
                }
                OverridersList.Rebuild();
                OverridersList.style.height = UnityEngine.Mathf.Min(items.Count * OverridersList.itemHeight, 300);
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
                var message = new MaterialComponentMessageUpdateOverrider() { data = overrider.data.Data(), position = items.IndexOf(overrider.data) };
                SketchAPI.SendMessageToComponents(message, Components, true);
            }
        }

        private void Model_OnValueChanged(VisualElement item, IDragForAssetInput val)
        {
            if ((val is MaterialAssetItem || val is null) && item.userData is ItemBindingContainer overrider && overrider.data != null)
            {
                overrider.data.asset = (val as MaterialAssetItem);
                overrider.typeDisplayer.text = overrider.data.asset?.ComponentInformation?.label;
                var message = new MaterialComponentMessageUpdateOverrider() { data = overrider.data.Data(), position = items.IndexOf(overrider.data) };
                SketchAPI.SendMessageToComponents(message, Components, true);
            }
        }

        private void EditButton_clicked(VisualElement item)
        {
            if (item.userData is ItemBindingContainer overrider && overrider.data?.asset != null && SketchAPI.CanEditMaterial(overrider.data.asset))
                UIManager.Instance.OpenMaterialEditorPopUp(overrider.data.asset);
        }

        public override void UpdateUI()
        {
            foreach (AbstractComponent component in Components)
                if (component.GetInformation() is AbstractMaterialComponentMessage message)

                    switch (message)
                    {
                        case MaterialComponentMessage materialComponentMessage:
                            items.Clear();
                            items.AddRange(materialComponentMessage.datas.Select(o => new LocalOverriderData(o)));
                            choices = materialComponentMessage.choices;

                            RefreshList();
                            break;

                        case MaterialComponentMessageAddOverrider add:
                            items.Add(new LocalOverriderData(add.data));
                            RefreshList();
                            break;

                        case MaterialComponentMessageRemoveOverriders rem:
                            if (rem.datas != null)
                            {
                                rem.datas.ForEach(
                                    o =>
                                    {
                                        int index = items.FindIndex(i => i.overrider == o.overrider && i.asset?.Id == o.materialId);
                                        if (index >= 0)
                                            items.RemoveAt(index);
                                    });
                                RefreshList();
                            }
                            break;

                        case MaterialComponentMessageUpdateOverrider update:
                            if (items.Count > update.position && update.position <= 0)
                            {
                                items[update.position].Update(update.data);
                                RefreshList();
                            }
                            break;

                        case MaterialComponentMessageSwapOverriders swap:
                            if ((swap.positionA != swap.positionB)
                                && (items.Count > swap.positionB && swap.positionB <= 0)
                                && (items.Count > swap.positionA && swap.positionA <= 0))
                            {
                                LocalOverriderData a = items[swap.positionA];
                                items[swap.positionA] = items[swap.positionB];
                                items[swap.positionB] = a;
                                RefreshList();
                            }
                            break;
                    }
        }

        private bool CheckIfMaterialAllowed(IDragForAssetInput item)
        {
            var resource = item as MaterialAssetItem;
            if (resource == null)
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
            return overrider + " : " + materialId;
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