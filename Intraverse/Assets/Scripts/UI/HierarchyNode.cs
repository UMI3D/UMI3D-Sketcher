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
        get => this.foldout;
        set
        {
            this.foldout = value;
            if (value != null)
            {
                this.openCloseButton = value.Q<Button>("exploreToggle");
                this.label = value.Q<Label>("itemName");
                this.hideToggleBtn = value.Q<Button>("hideToggle");
            }
            else
            {
                this.openCloseButton = null;
                this.label = null;
                this.hideToggleBtn = null;
            }
        }
    }

    //UI Style
    public StyleColor normalColor = new(new Color(.56f, .56f, .56f));
    public StyleColor selectedColor = new(new Color(1, 0.66f, .16f));
    public StyleColor hiddenColor = new(new Color(.45f, .45f, .45f));
    public StyleColor previewColor = new(new Color(0.78f, 01, 1));

    #endregion

    #region Methods

    public HierarchyNode(CustomHierarchy hierarchy, string name)
    {
        this.nodeName = name;
        this.children = new List<HierarchyNode>();
        this.hierarchy = hierarchy;
    }

    public virtual void Select()
    {
        if (this.label != null)
            this.label.style.color = this.selectedColor;
        this.isSelected = true;
    }

    public virtual void UnSelect()
    {
        if (this.label != null)
        {
            this.label.style.color = this.normalColor;
        }

        this.isSelected = false;
    }

    public abstract void ToggleHide();

    public virtual void Hide()
    {
        this.isHidden = true;
        if (!IsSelected())
        {
            if (this.label != null)
                this.label.style.color = this.hiddenColor;
        }

        this.hideToggleBtn?.RemoveFromClassList("eyeBck");

        foreach (HierarchyNode child in this.children)
        {
            child.Hide();
        }
    }

    public virtual void Show()
    {
        this.isHidden = false;

        if (!this.isSelected)
        {
            if (this.label != null)
                this.label.style.color = this.normalColor;
        }

        this.hideToggleBtn?.AddToClassList("eyeBck");

        foreach (HierarchyNode child in this.children)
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
            this.isFoldoutOpen = true;
            OpenFoldoutRecursively(this);
            this.hierarchy.Refresh();
        }
        else if (this.children.Count > 0 && this.isFoldoutOpen == false)
        {
            this.isFoldoutOpen = true;
            OpenFoldoutRecursively(this);
            this.hierarchy.Refresh();
        }
    }

    protected void OpenFoldoutRecursively(HierarchyNode panel)
    {
        if (panel.children.Count > 0 && panel.isFoldoutOpen)
        {
            this.hierarchy.AddNodesToHierarchy(false, panel, 0, panel.children.ToArray());
            foreach (HierarchyNode child in panel.children)
            {
                OpenFoldoutRecursively(child);
            }
        }
    }

    public virtual void CloseFolder()
    {
        this.hierarchy.RemoveNodesFromHierarchy(false, this.children.ToArray());
        CloseFolderRecursvely(this);

        this.isFoldoutOpen = false;

        this.hierarchy.Refresh();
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
                this.hierarchy.RemoveNodesFromHierarchy(false, child);
            }
        }
    }

    #region Getter/Setter

    public virtual string GetName()
    {
        return this.nodeName;
    }

    public virtual void SetName(string name)
    {
        if (this.label != null)
            this.label.text = name;
        this.nodeName = name;

        if (this.isNameModifyingByUser)
        {
            this.isNameModifyingByUser = false;
        }
    }

    private bool isNameModifyingByUser = false;

    public virtual void FocusToRename()
    {
        this.label.style.display = DisplayStyle.None;
        TextField itemChangeNameInput = this.foldout.Q<TextField>();
        itemChangeNameInput.value = GetName();
        itemChangeNameInput.style.display = DisplayStyle.Flex;

        UIManager.StartCoroutine(FocusTextField(itemChangeNameInput));
        this.isNameModifyingByUser = true;
    }

    private IEnumerator FocusTextField(TextField field)
    {
        yield return null;
        field[0].Focus();
    }

    public List<HierarchyNode> GetChildren()
    {
        return this.children;
    }

    public void AddChild(HierarchyNode child, bool addChildAtTheEnd = false)
    {
        if (addChildAtTheEnd)
            InsertChild(child, this.children.Count);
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
        if (this.children.Contains(child))
        {
            int previousIndex = this.children.IndexOf(child);
            if (index != previousIndex)
            {
                this.children.Remove(child);
                if (index >= this.children.Count)
                    this.children.Add(child);
                else if (index < previousIndex)
                    this.children.Insert(index, child);
                else
                    this.children.Insert(index - 1, child);
            }
        }
        else
        {
            if (index >= this.children.Count)
                this.children.Add(child);
            else
                this.children.Insert(index, child);
            child.parent?.RemoveChild(child);
            child.parent = this;
        }
    }

    public void RemoveChild(HierarchyNode child)
    {
        if (this.children.Contains(child))
        {
            this.children.Remove(child);

            if (this.children.Count == 0)
                CloseFolder();
        }
        else
        {
            Debug.LogError("Error : can't remove this child because this node does not contains it : " + child.GetName());
        }
    }

    public virtual void Remove()
    {
        this.parent?.children.Remove(this);
        this.hierarchy.RemoveNodesFromHierarchy(false, this);
        CloseFolderRecursvely(this);
        this.hierarchy.Refresh();
    }

    /// <summary>
    /// Get index as child.
    /// Pre condition : parent is not null
    /// </summary>
    public int GetIndexAsChild()
    {
        if (this.parent == null)
        {
            Debug.LogError("Parent is null, impossible to get position as child");
            return -1;
        }

        return this.parent.children.IndexOf(this);
    }

    public HierarchyNode GetParent()
    {
        return this.parent;
    }

    public int GetNumberOfParents()
    {
        int i = 0;
        HierarchyNode currentParent = this.parent;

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
        return this.isSelected;
    }

    #endregion
    #endregion
}
