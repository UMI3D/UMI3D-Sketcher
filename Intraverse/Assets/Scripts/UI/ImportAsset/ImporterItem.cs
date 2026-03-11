using DigitalTwinMaker.Connector;
using DigitalTwinMaker.ImportAsset;
using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class ImporterItem : AbstractFoldoutGraphPanel
{
    public enum AssetFileType { Directory, Asset }

    public static List<string> formats = new List<string>() { "default", "android", "ARandroid" };

    //Data
    public FileInfo fileInfo;
    public string fileName; //PossiblyModified;
    public bool importAsProduct = false;
    public bool importAsMaterial = false;
    public bool convertMaterial = false;
    public bool wantToImport = true;
    public string format = formats[0];

    public bool canBeAMaterial = false;

    public AssetFileType type;
    public ResourceInformation.RESOURCETYPE resourceType;

    public List<ImporterItem> children = new List<ImporterItem>(); // For now, only directory can have children.
    public ImporterItem parent;

    //UI
    private Toggle importAssetToggle;
    private Toggle importAsMaterialToggle;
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
        children.Add(child);
        child.parent = this;
        FoldoutContent.Add(child.Foldout);

        child.Foldout.Q<VisualElement>("foldout").style.marginLeft = 15 * child.GetParentNumber();

        if (child.format != formats[0]) child.SetFormat(child.format);
        else if (format != formats[0] && format != "") child.SetFormat(format, false);


        if (children.Count == 1)
            openCloseBtn.AddToClassList("arrowRightBck");
    }

    public void RemoveChild(ImporterItem child)
    {
        child.parent = null;
        children.Remove(child);
        child.Foldout.RemoveFromHierarchy();
    }

    private int GetParentNumber()
    {
        int nb = 0;
        ImporterItem currentParent = parent;
        while (currentParent != null)
        {
            currentParent = currentParent.parent;
            nb++;
        }
        return nb;
    }

    protected override void BindFoldout()
    {
        Foldout.Q<Label>("itemName").text = fileInfo.Name;

        importAssetToggle = foldout.Q<Toggle>("importAssetToggle");
        importAssetToggle.SetValueWithoutNotify(wantToImport);

        importAssetToggle.RegisterValueChangedCallback(ev =>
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

        importAsProductToggle = foldout.Q<InspectorToggleRoundedField>("importAsProductToggle");
        importAsProductToggle.SetValue(importAsProduct);
        importAsProductToggle.OnValueChanged += (newValue, addUndo) =>
        {
            UpdateImportAsProductRecursively(this, newValue);

            ImportAssetPanel.CheckIfAllFilesAreImportedAsProduct(newValue);
            SetImportAsProduct(newValue);
        };

        importAsMaterialToggle = foldout.Q<Toggle>("importAsMaterial");
        SetImportAsMaterial(importAsMaterial);

        importAsMaterialToggle.RegisterValueChangedCallback(e =>
        {
            UpdateImportAsMaterialRecursively(this, e.newValue);

            if (e.newValue != e.previousValue)
            {
                ImportAssetPanel.CheckIfAllFilesAreImportedAsMaterial(e.newValue);
            }
        });

        formatInput = foldout.Q<InspectorDropdownStringField>("formatInput");
        formatInput.AddOptions(formats.OrderBy(str => str).ToArray());
        formatInput.SetValueWithoutNotify(format);
        formatInput.OnValueChanged += (name, addUndo) =>
        {
            UpdateFormatRecursively(this, name);
        };

        openCloseBtn.clickable.clicked += () =>
        {
            if (isFoldoutOpen)
                CloseFolder();
            else
                OpenFolder();
        };
    }

    public void SetCanBeAMaterial(bool b)
    {
        if (b)
            parent?.SetCanBeAMaterial(b);

        canBeAMaterial = b;
        importAsMaterialToggle.style.display = (b) ? DisplayStyle.Flex : DisplayStyle.None;
    }

    public void SetWantToImport(bool value)
    {
        wantToImport = value;
        importAssetToggle.SetValueWithoutNotify(value);
        if (value)
        {
            importAssetToggle.AddToClassList("commentPriorityActive");
        }
        else
        {
            importAssetToggle.RemoveFromClassList("commentPriorityActive");
        }
    }

    public void SetImportAsProduct(bool value)
    {
        if (wantToImport)
        {
            importAsProduct = value;
            importAsProductToggle.SetValueWithoutNotify(value);
        }
        else
        {
            value = importAsProduct;
            importAsProductToggle.SetValueWithoutNotify(value);
        }

        if (value)
        {
            if (type == AssetFileType.Asset && resourceType != ResourceInformation.RESOURCETYPE.Material)
                resourceType = ResourceInformation.RESOURCETYPE.Product;
            importAsProductToggle.AddToClassList("commentPriorityActive");
        }
        else
        {
            if (type == AssetFileType.Asset && resourceType != ResourceInformation.RESOURCETYPE.Material)
                resourceType = ResourceInformation.RESOURCETYPE.TwinAsset;
            importAsProductToggle.RemoveFromClassList("commentPriorityActive");
        }
    }

    public void SetImportAsMaterial(bool value)
    {
        if (!canBeAMaterial)
            return;

        importAsMaterial = value;
        importAsMaterialToggle.value = value;

        if (value)
        {
            if (type == AssetFileType.Asset)
                resourceType = ResourceInformation.RESOURCETYPE.Material;
            importAsMaterialToggle.AddToClassList("commentPriorityActive");

            if (type != AssetFileType.Directory)
                importAsProductToggle.style.display = DisplayStyle.None;
        }
        else
        {
            if (type == AssetFileType.Asset)
                resourceType = ResourceInformation.RESOURCETYPE.TwinAsset;
            importAsMaterialToggle.RemoveFromClassList("commentPriorityActive");

            if (type != AssetFileType.Directory)
            {
                importAsProductToggle.style.display = DisplayStyle.Flex;
                SetImportAsProduct(importAsProduct);
            }
        }
    }

    public void SetFormat(string format, bool checkParents = true)
    {
        this.format = format;
        formatInput?.SetValue(format);

        if (checkParents && parent != null && parent.format != format)
            parent.UpdateFormatAsParent();
    }

    public void SetFormatNull(bool checkParents = true)
    {
        format = "";
        formatInput?.SetValueUnknown();

        if (checkParents && parent != null && parent.format != format)
            parent.UpdateFormatAsParent();
    }

    public void UpdateFormatAsParent()
    {
        string format = children[0].format;

        for (int i = 1; i < children.Count; i++)
        {
            if (children[i].format != format)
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

    public static void UpdateImportAsMaterialRecursively(ImporterItem parent, bool value)
    {
        parent.SetImportAsMaterial(value);

        foreach (ImporterItem child in parent.children)
        {
            UpdateImportAsMaterialRecursively(child, value);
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
