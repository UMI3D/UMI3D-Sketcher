using DigitalTwinMaker.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class HierarchyNode
{

    #region Fields

    //Data
    private HierarchyNode parent;
    private readonly List<HierarchyNode> children;
    public bool IsRoot { get; private set; } = false;
    private string nodeName;

    private readonly CustomHierarchy hierarchy;

    //Status
    private bool isSelected;
    protected bool isHidden;
    public bool isFoldoutOpen;

    //Hierarchy foldout
    private Button hideToggleBtn;
    private Label label;
    private Button openCloseButton;

    //UI Elements
    private VisualElement foldout;
    public VisualElement Foldout
    {
        get => foldout;
        set
        {
            foldout = value;
            if (value != null)
            {
                openCloseButton = value.Q<Button>("exploreToggle");
                label = value.Q<Label>("itemName");
                hideToggleBtn = value.Q<Button>("hideToggle");
            }
            else
            {
                openCloseButton = null;
                label = null;
                hideToggleBtn = null;
            }
        }
    }

    //UI Style
    public StyleColor normalColor = new StyleColor(new Color(.56f, .56f, .56f));
    public StyleColor selectedColor = new StyleColor(new Color(1, 0.66f, .16f));
    public StyleColor hiddenColor = new StyleColor(new Color(.45f, .45f, .45f));
    public StyleColor previewColor = new StyleColor(new Color(0.78f, 01, 1));

    #endregion

    #region Methods

    public HierarchyNode(CustomHierarchy hierarchy, string name)
    {
        nodeName = name;
        children = new List<HierarchyNode>();
        this.hierarchy = hierarchy;
    }

    public virtual void Select()
    {
        if (label != null)
            label.style.color = selectedColor;
        isSelected = true;
    }

    public virtual void UnSelect()
    {
        if (label != null)
        {
            label.style.color = normalColor;
        }
        isSelected = false;
    }

    public abstract void ToggleHide();

    public virtual void Hide()
    {
        isHidden = true;
        if (!IsSelected())
        {
            if (label != null)
                label.style.color = hiddenColor;
        }

        hideToggleBtn?.RemoveFromClassList("eyeBck");

        foreach (HierarchyNode child in children)
        {
            child.Hide();
        }
    }

    public virtual void Show()
    {
        isHidden = false;

        if (!isSelected)
        {
            if (label != null)
                label.style.color = normalColor;
        }

        hideToggleBtn?.AddToClassList("eyeBck");

        foreach (HierarchyNode child in children)
        {
            child.Show();
        }
    }

    /// <summary>
    /// Opens the foldout. Generates the children foldouts if they were not generated before.
    /// </summary>
    public virtual void OpenFolder(bool force = false)
    {
        if (force)
        {
            CloseFolder();
            isFoldoutOpen = true;
            OpenFoldoutRecursively(this);
            hierarchy.Refresh();
        }
        else if (children.Count > 0 && isFoldoutOpen == false)
        {
            isFoldoutOpen = true;
            OpenFoldoutRecursively(this);
            hierarchy.Refresh();
        }
    }

    protected void OpenFoldoutRecursively(HierarchyNode panel)
    {
        if (panel.children.Count > 0 && panel.isFoldoutOpen)
        {
            hierarchy.AddNodesToHierarchy(false, panel, 0, panel.children.ToArray());
            foreach (HierarchyNode child in panel.children)
            {
                OpenFoldoutRecursively(child);
            }
        }
    }

    public virtual void CloseFolder()
    {
        hierarchy.RemoveNodesFromHierarchy(false, children.ToArray());
        CloseFolderRecursvely(this);

        isFoldoutOpen = false;

        hierarchy.Refresh();
    }

    /// <summary>
    /// When a folder is closed, all the children must also be removed from the hierarchy but theur status isFOldoutOpen is not set to false 
    /// to be able to reopen them later when their parents will be opened again.
    /// </summary>
    /// <param name="panel"></param>
    private void CloseFolderRecursvely(HierarchyNode node)
    {
        if (node.children.Count > 0 && node.isFoldoutOpen)
        {
            foreach (HierarchyNode child in node.children)
            {
                CloseFolderRecursvely(child);
                hierarchy.RemoveNodesFromHierarchy(false, child);
            }
        }
    }

    #region Getter/Setter

    public virtual string GetName()
    {
        return nodeName;
    }

    public virtual void SetName(string name)
    {
        if (label != null)
            label.text = name;
        nodeName = name;

        if (isNameModifyingByUser)
        {
            isNameModifyingByUser = false;
        }
    }

    private bool isNameModifyingByUser = false;

    public virtual void FocusToRename()
    {
        label.style.display = DisplayStyle.None;
        TextField itemChangeNameInput = foldout.Q<TextField>();
        itemChangeNameInput.value = GetName();
        itemChangeNameInput.style.display = DisplayStyle.Flex;

        UIManager.StartCoroutine(FocusTextField(itemChangeNameInput));
        isNameModifyingByUser = true;
    }

    private IEnumerator FocusTextField(TextField field)
    {
        yield return null;
        field[0].Focus();
    }

    public List<HierarchyNode> GetChildren()
    {
        return children;
    }

    public void AddChild(HierarchyNode child, bool addChildAtTheEnd = false)
    {
        if (addChildAtTheEnd)
            InsertChild(child, children.Count);
        else
            InsertChild(child, 0);
    }

    /// <summary>
    /// Inserts a child.
    /// If index >= children.Count, child is added at the end of children.
    /// If children already contains child, gives the index before considering the change of position of child.
    /// </summary>
    /// <param name="child"></param>
    /// <param name="index"></param>
    public void InsertChild(HierarchyNode child, int index)
    {
        if (children.Contains(child))
        {
            int previousIndex = children.IndexOf(child);
            if (index != previousIndex)
            {
                children.Remove(child);
                if (index >= children.Count)
                    children.Add(child);
                else if (index < previousIndex)
                    children.Insert(index, child);
                else
                    children.Insert(index - 1, child);
            }

        }
        else
        {
            if (index >= children.Count)
                children.Add(child);
            else
                children.Insert(index, child);
            child.parent?.RemoveChild(child);
            child.parent = this;
        }
    }

    public void RemoveChild(HierarchyNode child)
    {
        if (children.Contains(child))
        {
            children.Remove(child);

            if (children.Count == 0)
                CloseFolder();
        }
        else
        {
            Debug.LogError("Error : can't remove this child because this node does not contains it : " + child.GetName());
        }
    }

    public virtual void Remove()
    {
        if (parent != null)
        {
            parent.children.Remove(this);
        }
        hierarchy.RemoveNodesFromHierarchy(false, this);
        CloseFolderRecursvely(this);
        hierarchy.Refresh();
    }

    /// <summary>
    /// Get index as child.
    /// Pre condition : parent is not null
    /// </summary>
    public int GetIndexAsChild()
    {
        if (parent == null)
        {
            Debug.LogError("Parent is null, impossible to get position as child");
            return -1;
        }
        return parent.children.IndexOf(this);
    }

    public HierarchyNode GetParent()
    {
        return parent;
    }

    public int GetNumberOfParents()
    {
        int i = 0;
        HierarchyNode currentParent = parent;

        while (currentParent != null)
        {
            i++;
            currentParent = currentParent.parent;
        }

        return i;
    }

    public abstract bool IsHidden();

    public virtual bool IsSelected()
    {
        return isSelected;
    }

    #endregion
    #endregion
}
