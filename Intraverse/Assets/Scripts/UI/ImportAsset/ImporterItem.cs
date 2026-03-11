using DigitalTwinMaker.Connector;
using DigitalTwinMaker.ImportAsset;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.UIElements;

public class ImporterItem : AbstractFoldoutGraphPanel
{
    public enum AssetFileType { Directory, Asset }

    public static List<string> formats = new() { "default", "android", "ARandroid" };

    //Data
    public FileInfo fileInfo;
    public string fileName; //PossiblyModified;
    public bool importAsProduct = false;
    public bool importAsMaterial = false;
    public bool convertMaterial = false;
    public bool wantToImport = true;
    public string format = formats[0];

    public AssetFileType type;
    public ResourceInformation.RESOURCETYPE resourceType;

    public List<ImporterItem> children = new(); // For now, only directory can have children.
    public ImporterItem parent;

    //UI
    private Toggle importAssetToggle;
    private InspectorToggleRoundedField importAsProductToggle;
    private InspectorDropdownStringField formatInput;

    public ImporterItem(AssetFileType type, FileInfo fileInfo)
    {
        this.type = type;
        this.fileInfo = fileInfo;
        this.fileName = fileInfo.Name;
    }

    public void AddChild(ImporterItem child)
    {
        this.children.Add(child);
        child.parent = this;
        this.FoldoutContent.Add(child.Foldout);

        child.Foldout.Q<VisualElement>("foldout").style.marginLeft = 15 * child.GetParentNumber();

        if (child.format != formats[0]) child.SetFormat(child.format);
        else if (this.format != formats[0] && this.format != "") child.SetFormat(this.format, false);

        if (this.children.Count == 1)
            this.openCloseBtn.AddToClassList("arrowRightBck");
    }

    public void RemoveChild(ImporterItem child)
    {
        child.parent = null;
        this.children.Remove(child);
        child.Foldout.RemoveFromHierarchy();
    }

    private int GetParentNumber()
    {
        int nb = 0;
        ImporterItem currentParent = this.parent;
        while (currentParent != null)
        {
            currentParent = currentParent.parent;
            nb++;
        }

        return nb;
    }

    protected override void BindFoldout()
    {
        this.Foldout.Q<Label>("itemName").text = this.fileInfo.Name;

        this.importAssetToggle = this.foldout.Q<Toggle>("importAssetToggle");
        this.importAssetToggle.SetValueWithoutNotify(this.wantToImport);

        this.importAssetToggle.RegisterValueChangedCallback(ev =>
        {
            UpdateWantToImportRecursively(this, ev.newValue);
            if (!ev.newValue)
            {
                ImportAssetPanel.importAllAssetsToggle.SetValueWithoutNotify(false);
                ImportAssetPanel.importAllAssetsToggle.RemoveFromClassList("darkToggleActive");
            }

            if (ev.newValue != ev.previousValue)
                ImportAssetPanel.CheckIfAllFilesAreImported(ev.newValue);
        });

        this.importAsProductToggle = this.foldout.Q<InspectorToggleRoundedField>("importAsProductToggle");
        this.importAsProductToggle.SetValue(this.importAsProduct);
        this.importAsProductToggle.OnValueChanged += (newValue, addUndo) =>
        {
            UpdateImportAsProductRecursively(this, newValue);

            ImportAssetPanel.CheckIfAllFilesAreImportedAsProduct(newValue);
            SetImportAsProduct(newValue);
        };

        this.formatInput = this.foldout.Q<InspectorDropdownStringField>("formatInput");
        this.formatInput.AddOptions(formats.OrderBy(str => str).ToArray());
        this.formatInput.SetValueWithoutNotify(this.format);
        this.formatInput.OnValueChanged += (name, addUndo) =>
        {
            UpdateFormatRecursively(this, name);
        };

        this.openCloseBtn.clickable.clicked += () =>
        {
            if (this.isFoldoutOpen)
                CloseFolder();
            else
                OpenFolder();
        };
    }

    public void SetWantToImport(bool value)
    {
        this.wantToImport = value;
        this.importAssetToggle.SetValueWithoutNotify(value);

        if (value)
        {
            this.importAssetToggle.AddToClassList("commentPriorityActive");
        }
        else
        {
            this.importAssetToggle.RemoveFromClassList("commentPriorityActive");
        }
    }

    public void SetImportAsProduct(bool value)
    {
        if (this.wantToImport)
        {
            this.importAsProduct = value;
            this.importAsProductToggle.SetValueWithoutNotify(value);
        }
        else
        {
            value = this.importAsProduct;
            this.importAsProductToggle.SetValueWithoutNotify(value);
        }

        if (value)
        {
            if (this.type == AssetFileType.Asset && this.resourceType != ResourceInformation.RESOURCETYPE.Material)
                this.resourceType = ResourceInformation.RESOURCETYPE.Product;
            this.importAsProductToggle.AddToClassList("commentPriorityActive");
        }
        else
        {
            if (this.type == AssetFileType.Asset && this.resourceType != ResourceInformation.RESOURCETYPE.Material)
                this.resourceType = ResourceInformation.RESOURCETYPE.TwinAsset;
            this.importAsProductToggle.RemoveFromClassList("commentPriorityActive");
        }
    }

    public void SetFormat(string format, bool checkParents = true)
    {
        this.format = format;
        this.formatInput?.SetValue(format);

        if (checkParents && this.parent != null && this.parent.format != format)
            this.parent.UpdateFormatAsParent();
    }

    public void SetFormatNull(bool checkParents = true)
    {
        this.format = "";
        this.formatInput?.SetValueUnknown();

        if (checkParents && this.parent != null && this.parent.format != this.format)
            this.parent.UpdateFormatAsParent();
    }

    public void UpdateFormatAsParent()
    {
        string format = this.children[0].format;

        for (int i = 1; i < this.children.Count; i++)
        {
            if (this.children[i].format != format)
            {
                format = "";
                break;
            }
        }

        if (format == "")
            SetFormatNull();
        else
            SetFormat(format);
    }

    public static void UpdateWantToImportRecursively(ImporterItem parent, bool value)
    {
        parent.SetWantToImport(value);

        foreach (ImporterItem child in parent.children)
        {
            UpdateWantToImportRecursively(child, value);
        }
    }

    public static void UpdateImportAsProductRecursively(ImporterItem parent, bool value)
    {
        parent.SetImportAsProduct(value);

        foreach (ImporterItem child in parent.children)
        {
            UpdateImportAsProductRecursively(child, value);
        }
    }

    public static void UpdateFormatRecursively(ImporterItem parent, string format, bool checkParents = true)
    {
        parent.SetFormat(format, checkParents);

        foreach (ImporterItem child in parent.children)
        {
            UpdateFormatRecursively(child, format, false);
        }
    }
}
