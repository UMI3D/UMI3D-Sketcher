using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.Scene;
using DigitalTwinMaker.ToolInspector;
using DigitalTwinMaker.UI;
using Dreamtime.inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp.ToolBoxesMaker
{
    /// <summary>
    /// This class is used to display the ToolBoxes Maker popup. This pop up enables users to create toolboxes and tools and configure them.
    /// </summary>
    public class ToolboxesMakerPopUp : AbstractPopUp
    {
        #region Fields

        #region UI

        private Toggle showOnlyToolsInBrowser;
        private ScrollView toolBoxesInspector;
        private ListView toolsCategoriesListView;
        private Label toolsLibraryExplorerHeader;
        private ScrollView toolsLibraryExplorerScrollView;
        private VisualElement toolIcon;
        private Label toolName;
        private Label toolDescription;
        private ConfirmationPopUp confirmationPopUp;

        #endregion

        #region Data

        public CustomHierarchy toolboxesHierarchy;

        /// <summary>
        /// Stores current selected nodes of the hierarchy selected for the pop up.
        /// </summary>
        private readonly List<HierarchyNode> currentSelectedNodes = new();
        private ToolCategoryItem currentCategorySelected;
        private readonly List<ToolCategoryItem> toolCategories = new();
        private AbstractComponent component;
        private ToolHierarchyNode defaultTool = null;

        #endregion

        #endregion

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="popUp"></param>
        public ToolboxesMakerPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
            ClosePopUp();

            DragAndDropRuntime.OnDragSuccessEvent += (dropZone, droppedObject, type) =>
            {
                switch (type)
                {
                    case DragType.ToolboxesMakerHierarchyReoganization:
                        ReorganizeHierarchy(dropZone, droppedObject);
                        break;
                    case DragType.ToolboxesMakerAddTool:
                        AddToolToHierarchy(dropZone, droppedObject);
                        break;
                    case DragType.ToolboxesMakerSetTool:
                        SetTool(droppedObject);
                        break;
                    default:
                        break;
                }
            };
        }

        /// <summary>
        /// UI Binding.
        /// </summary>
        private void BindUI()
        {
            //Hierarchy
            this.showOnlyToolsInBrowser = this.popUp.Q<Toggle>("showOnlyToolsInBrowser");
            this.showOnlyToolsInBrowser.labelElement.style.color = Color.white;
            this.showOnlyToolsInBrowser.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                {
                    this.showOnlyToolsInBrowser.RemoveFromClassList("toggle-off");
                    this.showOnlyToolsInBrowser.AddToClassList("toggle-on");
                }
                else
                {
                    this.showOnlyToolsInBrowser.RemoveFromClassList("toggle-on");
                    this.showOnlyToolsInBrowser.AddToClassList("toggle-off");
                }
            });
            this.showOnlyToolsInBrowser.AddToClassList("disabledForMultiSelection");

            this.showOnlyToolsInBrowser.pickingMode = PickingMode.Ignore;

            foreach (VisualElement v in this.showOnlyToolsInBrowser.Children())
            {
                v.pickingMode = PickingMode.Ignore;
            }

            ListView hierarchyUXML = this.popUp.Q<ListView>("toolBoxesToolHierarchy");
            this.toolboxesHierarchy = new CustomHierarchy(hierarchyUXML)
            {
                makeItem = MakeHierarchyItem,
                bindItem = BindHierarchyItem
            };
            this.toolboxesHierarchy.Refresh();
            hierarchyUXML.userData = this.toolboxesHierarchy.root;
            hierarchyUXML.AddManipulator(new DropManipulator(DragType.ToolboxesMakerHierarchyReoganization, DragType.ToolboxesMakerAddTool));
            hierarchyUXML.RegisterCallback<MouseDownEvent>(e =>
            {
                if ((e.button == 0) && (e.clickCount == 1))
                    ClearSelection();
            });
            hierarchyUXML.RegisterCallback<MouseUpEvent>(e =>
            {
                if ((e.button == 1) && (e.clickCount == 1))
                {
                    e.StopPropagation();
                    ContextualMenu.Instance.OpenEmptyContextualMenu();
                    ContextualMenu.Instance.AddCustomButton("New Tool", () => AddItemToHierarchy(true));
                    ContextualMenu.Instance.AddCustomButton("New Toolbox", () => AddItemToHierarchy(false));
                }
            });

            //Hierarchy customization button
            Button addToolboxToHierarchy = this.popUp.Q<Button>("addToolboxToHierarchy");
            addToolboxToHierarchy.clickable.clicked += () => AddItemToHierarchy(false);
            Button addToolToHierarchy = this.popUp.Q<Button>("addToolToHierarchy");
            addToolToHierarchy.clickable.clicked += () => AddItemToHierarchy(true);
            Button removeItemFromHierarchy = this.popUp.Q<Button>("removeItemFromHierarchy");
            removeItemFromHierarchy.clickable.clicked += () => RemoveItemFromHierarchy();

            //Inspector
            this.toolBoxesInspector = this.popUp.Q<ScrollView>("toolBoxesInspector");
            this.toolBoxesInspector.AddManipulator(new DropManipulator(DragType.ToolboxesMakerSetTool));

            //Tool categories
            this.toolsCategoriesListView = this.popUp.Q<ListView>("toolsCategoriesListView");
            this.toolsCategoriesListView.makeItem = MakeToolCategoryItem;
            this.toolsCategoriesListView.bindItem = BindToolCategoryItem;
            this.toolsCategoriesListView.itemsSource = this.toolCategories;
            this.toolsCategoriesListView.Rebuild();

            //Tool explorer
            this.toolsLibraryExplorerHeader = this.popUp.Q<VisualElement>("toolsLibraryExplorerHeader").Q<Label>();
            this.toolsLibraryExplorerScrollView = this.popUp.Q<ScrollView>("toolsLibraryExplorerScrollView");
            this.toolsLibraryExplorerScrollView.Q<VisualElement>("unity-content-container").style.flexDirection = FlexDirection.Row;
            this.toolsLibraryExplorerScrollView.Q<VisualElement>("unity-content-container").style.overflow = Overflow.Hidden;
            this.toolsLibraryExplorerScrollView.Q<VisualElement>("unity-content-container").style.flexWrap = Wrap.Wrap;

            //Tool information
            this.toolIcon = this.popUp.Q<VisualElement>("toolIcon");
            this.toolName = this.popUp.Q<Label>("toolName");
            this.toolDescription = this.popUp.Q<Label>("toolDescription");

            //Close popup
            this.popUp.Q<Button>("closeToolboxexMakerPopUp").clickable.clicked += () => ClosePopUp();
            this.popUp.Q<Button>("cancelToolboxesMaker").clickable.clicked += () => ClosePopUp();
            this.popUp.Q<Button>("validateToolboxesMaker").clickable.clicked += () => ValidatePopUp();

            //Confirmation pop up
            VisualElement confirmationToolboxesMakerPopUp = UIManager.Instance.document.rootVisualElement.Q<VisualElement>("confirmationToolboxexMakerPopUp")[0];
            this.confirmationPopUp = new ConfirmationPopUp(confirmationToolboxesMakerPopUp);
        }

        #region Toolboxes Hierarchy

        /// <summary>
        /// Makes a VisualElement for a new entry in the toolboxes hierarchy.
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeHierarchyItem()
        {
            VisualElement elt = UIManager.Instance.toolboxesMakerHierarchyItem.CloneTree();
            elt.AddToClassList("grey-bck-hover");
            Label itemLabel = elt.Q<Label>("itemName");

            VisualElement hierarchyToolitem = elt.Q<VisualElement>("hierarchy-tool-item");
            hierarchyToolitem.AddManipulator(new DragManipulator(DragType.ToolboxesMakerHierarchyReoganization));

            VisualElement reorganizationBorder = elt.Q<VisualElement>("reorganizationBorder");
            reorganizationBorder.AddManipulator(new DropManipulator(DragType.ToolboxesMakerHierarchyReoganization, DragType.ToolboxesMakerAddTool));

            Action renameCallback = () =>
            {
                var item = hierarchyToolitem.userData as ToolboxesHierarchyNode;
                item.FocusToRename();
            };

            itemLabel.RegisterCallback<MouseDownEvent>(e =>
            {
                if ((e.button == 0) && (e.clickCount == 2))
                {
                    renameCallback();
                }
            });

            itemLabel.RegisterCallback<MouseUpEvent>(e =>
            {
                if (e.clickCount != 1)
                    return;

                var item = hierarchyToolitem.userData as ToolboxesHierarchyNode;
                if (e.button == 0)
                {
                    AddNodeToSelection(item, !InputManager.Instance.GetControl());
                }
                else if (e.button == 1)
                {
                    e.StopPropagation();
                    AddNodeToSelection(item);
                    ContextualMenu.Instance.OpenToolBoxesMakerHierarchy(renameCallback, () => RemoveItemFromHierarchy());
                    ContextualMenu.Instance.AddCustomButton("New Tool", () => AddItemToHierarchy(true));
                    if (item is ToolboxHierarchyNode)
                        ContextualMenu.Instance.AddCustomButton("New Toolbox", () => AddItemToHierarchy(false));
                }
            });

            TextField renameTxtField = elt.Q<TextField>();
            renameTxtField.RegisterCallback<FocusOutEvent>(e =>
            {
                renameTxtField.style.display = DisplayStyle.None;
                itemLabel.style.display = DisplayStyle.Flex;

                var item = hierarchyToolitem.userData as ToolboxesHierarchyNode;

                var node = (hierarchyToolitem.userData as HierarchyNode);
                node.SetName(GetUniqueName(renameTxtField.value, item));

                AddNodeToSelection(node, true);
                UpdateInspectorContent();
            });

            //Open close button
            Button openCloseBtn = elt.Q<Button>("exploreToggle");
            openCloseBtn.clickable.clicked += () =>
            {
                var item = hierarchyToolitem.userData as HierarchyNode;
                if (item.GetChildren().Count != 0)
                {
                    if (item.isFoldoutOpen)
                        item.CloseFolder();
                    else
                        item.OpenFolder();
                }
            };

            return elt;
        }

        /// <summary>
        /// Binds a VisualElement and a ToolboxesHierarchyNode for the toolboxes hierarchy.
        /// </summary>
        /// <param name="elt"></param>
        /// <param name="node"></param>
        private void BindHierarchyItem(VisualElement elt, HierarchyNode node)
        {
            var item = node as ToolboxesHierarchyNode;

            Label itemLabel = elt.Q<Label>("itemName");
            itemLabel.text = item.GetName();
            if (item is ToolHierarchyNode toolNode)
                if (toolNode.GetInformation().isDefault)
                    itemLabel.text += " (default)";

            VisualElement hierarchyToolIcon = elt.Q<VisualElement>("hierarchy-tool-icon");
            if (item is ToolHierarchyNode)
            {
                hierarchyToolIcon.RemoveFromClassList("toolbox-icon");
                hierarchyToolIcon.AddToClassList("tool-icon");
            }
            else
            {
                hierarchyToolIcon.RemoveFromClassList("tool-icon");
                hierarchyToolIcon.AddToClassList("toolbox-icon");
            }

            elt.style.paddingLeft = Mathf.Clamp((node.GetNumberOfParents() - 2), 0, Mathf.Infinity) * 38;

            if (node.IsSelected())
                itemLabel.style.color = new StyleColor(new Color(1, 0.66f, .16f));
            else
                itemLabel.style.color = new StyleColor(new Color(.56f, .56f, .56f));

            Button openCloseBtn = elt.Q<Button>("exploreToggle");
            openCloseBtn.ClearClassList();
            if (node.GetChildren().Count > 0)
            {
                if (node.isFoldoutOpen)
                {
                    openCloseBtn.AddToClassList("arrowDownBck");
                }
                else
                {
                    openCloseBtn.AddToClassList("arrowRightBck");
                }
            }

            VisualElement hierarchyToolitem = elt.Q<VisualElement>("hierarchy-tool-item");
            var previousItem = (hierarchyToolitem.userData as ToolboxesHierarchyNode);
            if (previousItem != null && previousItem != node)
            {
                previousItem.Foldout = null;
            }

            node.Foldout = hierarchyToolitem;
            hierarchyToolitem.userData = node;
            elt.Q<VisualElement>("reorganizationBorder").userData = node;

            if (item is ToolHierarchyNode)
                hierarchyToolitem.RemoveManipulator(item.dropManipulator);// tool can't have children
            else
                hierarchyToolitem.AddManipulator(item.dropManipulator);

            #region display hierarchy dots correctly

            HierarchyNode parent = node.GetParent();
            if (parent == this.toolboxesHierarchy.root)
            {
                elt.Q<VisualElement>("hierarchy-horizontal-dot").style.display = DisplayStyle.None;
                elt.Q<VisualElement>("hierarchy-vertical-dot").style.display = DisplayStyle.None;
                elt.Q<VisualElement>("hierarchy-vertical-dot-bis").style.display = DisplayStyle.None;
            }
            else
            {
                HierarchyNode firstParent = node;
                while (true)
                {
                    if (firstParent.GetParent() != null && firstParent.GetParent() != this.toolboxesHierarchy.root)
                    {
                        firstParent = firstParent.GetParent();
                    }
                    else
                    {
                        break;
                    }
                }

                VisualElement hierarchyVerticalDotsBis = elt.Q<VisualElement>("hierarchy-vertical-dot-bis");
                if (this.toolboxesHierarchy.root.GetChildren().IndexOf(firstParent) != this.toolboxesHierarchy.root.GetChildren().Count - 1)
                {
                    hierarchyVerticalDotsBis.style.display = DisplayStyle.Flex;
                    hierarchyVerticalDotsBis.style.left = -Mathf.Clamp((node.GetNumberOfParents() - 2), 0, Mathf.Infinity) * 38 + 10;
                }
                else
                {
                    hierarchyVerticalDotsBis.style.display = DisplayStyle.None;
                }
            }

            if (parent != null && parent.GetChildren().IndexOf(node) < parent.GetChildren().Count - 1)
            {
                elt.Q<VisualElement>("hierarchy-vertical-dot-down").style.display = DisplayStyle.Flex;
            }
            else
            {
                elt.Q<VisualElement>("hierarchy-vertical-dot-down").style.display = DisplayStyle.None;
            }

            #endregion
        }

        /// <summary>
        /// Adds (if allowed) a new tool or toolbox to the hierarchy.
        /// </summary>
        /// <param name="isTool"></param>
        /// <returns>theode created</returns>
        private ToolboxesHierarchyNode AddItemToHierarchy(bool isTool)
        {
            string nameBase = isTool ? "Tool" : "Toolbox";
            ToolboxesHierarchyNode newNode;
            if (isTool)
                newNode = new ToolHierarchyNode(this.toolboxesHierarchy, nameBase);
            else
                newNode = new ToolboxHierarchyNode(this.toolboxesHierarchy, nameBase);

            HierarchyNode parent = (this.currentSelectedNodes.Count == 0) ? this.toolboxesHierarchy.root : this.currentSelectedNodes.Last();

            bool openFirstParent = false;

            if (!isTool)
            {
                int index = 0;
                if (parent.GetNumberOfParents() == 1)
                    index = parent.GetIndexAsChild() + 1;
                parent = this.toolboxesHierarchy.root;
                parent.InsertChild(newNode, index);
            }
            else
            {
                if (parent.GetNumberOfParents() == 1)
                    parent.AddChild(newNode);
                else if (parent.GetNumberOfParents() == 2)
                {
                    parent.GetParent().InsertChild(newNode, parent.GetIndexAsChild() + 1);
                    parent = parent.GetParent();
                }
                else
                {
                    var toolBox = new ToolboxHierarchyNode(this.toolboxesHierarchy, "ToolBox");
                    parent.AddChild(toolBox);
                    toolBox.SetName(GetUniqueName("Toolbox", toolBox));
                    toolBox.AddChild(newNode);
                    openFirstParent = true;
                }
            }

            string uniqueName = GetUniqueName(nameBase, newNode);
            newNode.SetName(uniqueName);
            AddNodeToSelection(newNode, true);

            parent.OpenFolder(true);

            if (openFirstParent)
                parent.GetChildren()[0].OpenFolder();

            return newNode;
        }

        /// <summary>
        /// Adds a new ToolHierarchyNode in the toolboxes hierarchy.
        /// 
        /// Precondition : dropNode.userData is a ToolboxesHierarchyNode and tool.userData is a ToolItem.
        /// </summary>
        /// <param name="dropZoneElt"></param>
        /// <param name="droppedElt"></param>
        private void AddToolToHierarchy(VisualElement dropZoneElt, object droppedElt)
        {
            var dropNode = dropZoneElt.userData as ToolboxesHierarchyNode;
            var tool = droppedElt as ToolItem;

            if (droppedElt == null)
                throw new VisualElementWithNoRequiredUserDataException("Elements from drag and drop do not store a ToolItem");

            //Specific case if users drag and drop a tool type in the hierarchy.
            if (dropNode == null && dropZoneElt.userData == this.toolboxesHierarchy.root)
            {
                ClearSelection();
                ToolboxesHierarchyNode newTool = AddItemToHierarchy(true);
                (newTool as ToolHierarchyNode).SetTool(tool.type);
                AddNodeToSelection(newTool, true);
                return;
            }

            var toolNode = new ToolHierarchyNode(this.toolboxesHierarchy, tool.name, tool.type);
            HierarchyNode parent = dropNode;

            if (dropZoneElt.name == "reorganizationBorder" && dropNode is ToolHierarchyNode)
            {
                dropNode.GetParent().InsertChild(toolNode, dropNode.GetIndexAsChild() + 1);
                parent = dropNode.GetParent();
            }
            else if (dropNode is not ToolHierarchyNode)
            {
                dropNode.AddChild(toolNode);
            }

            toolNode.SetName(GetUniqueName(toolNode.GetName(), toolNode));
            AddNodeToSelection(toolNode, true);

            parent.OpenFolder(true);
        }

        /// <summary>
        /// Asks users they want to remove the toolboxes and tools selected.
        /// </summary>
        private void RemoveItemFromHierarchy()
        {
            if (this.currentSelectedNodes.Count <= 0)
                return;

            this.confirmationPopUp.OpenAndSetPopUp((b) =>
            {
                if (b)
                {
                    this.currentSelectedNodes.ForEach(n => n.Remove());
                    ClearSelection();
                }
            }, "Delete selection from the hierarchy ?", "Yes", "No");
        }

        /// <summary>
        /// After a drag and drop performed, check if the reorganization is allowed. If yes, performs it.
        /// 
        /// Precondition : dropZone.userData stores a HierarchyNode and droppedElt.userData stores a HierarchyNode.
        /// </summary>
        /// <param name="dropZone"></param>
        /// <param name="droppedElt"></param>
        private void ReorganizeHierarchy(VisualElement dropZone, object droppedElt)
        {
            if (dropZone.userData is not HierarchyNode dropNode || droppedElt is not HierarchyNode droppedNode)
                throw new VisualElementWithNoRequiredUserDataException("Elements from drag and drop do not contain a HierarchyNode for each one");

            //1. Check if the reorganization is allowed.

            //1.1 Check if they are not the same
            if (dropNode == droppedNode)
                return;

            //1.2 Check if the dropZone node is not a child of the dropped node.
            bool isDropZoneChildOfDroppedElt = false;
            HierarchyNode parent = dropNode.GetParent();
            while (parent != null)
            {
                if (parent == droppedNode)
                {
                    isDropZoneChildOfDroppedElt = true;
                    break;
                }

                parent = parent.GetParent();
            }

            if (isDropZoneChildOfDroppedElt)
                return;

            //1.3 Specific rules
            if (droppedNode is not ToolHierarchyNode && dropNode != this.toolboxesHierarchy.root)
                return;
            if ((droppedNode is ToolHierarchyNode) && dropNode == this.toolboxesHierarchy.root)
                return;

            //2.Select Item
            AddNodeToSelection(droppedNode, true);

            //3.Performs reoganization
            if (dropZone.name == "reorganizationBorder" && dropNode.GetParent() != null)
            {
                parent = dropNode.GetParent();
                if (parent != null)
                {
                    parent.InsertChild(droppedNode, dropNode.GetIndexAsChild() + 1);
                    parent.OpenFolder(true);
                }
            }
            else
            {
                dropNode.AddChild(droppedNode);
                dropNode.OpenFolder(true);
            }

            //4. Make sure there are no other nodes with the same name in the new parent.
            droppedNode.SetName(GetUniqueName(droppedNode.GetName(), droppedNode));
        }

        /// <summary>
        /// Selects a node for the toolboxes hierarchy and the pop up.
        /// </summary>
        /// <param name="node">node to select</param>
        /// <param name="clearPreviousSelection">if true, unselect the previous selected nodes</param>
        private void AddNodeToSelection(HierarchyNode node, bool clearPreviousSelection = false)
        {
            if (clearPreviousSelection)
                ClearSelection();

            node.Select();
            if (!this.currentSelectedNodes.Contains(node))
                this.currentSelectedNodes.Add(node);

            UpdateInspectorContent();
        }

        /// <summary>
        /// Unselects all the current nodes selected.
        /// </summary>
        private void ClearSelection()
        {
            this.currentSelectedNodes.ForEach(n => n.UnSelect());
            this.currentSelectedNodes.Clear();
            UpdateInspectorContent();
        }

        #endregion

        #region ToolBoxes Inspector

        /// <summary>
        /// Updates the content of teh inspector according to the current selected nodes.
        /// </summary>
        private void UpdateInspectorContent()
        {
            this.toolBoxesInspector.Clear();

            if (!(this.currentSelectedNodes.Count == 1 && this.currentSelectedNodes[0] is ToolHierarchyNode))
                return;

            var tool = this.currentSelectedNodes[0] as ToolHierarchyNode;

            string toolType = tool.GetInformation().type;
            AbstractToolInspector inspector = null;
            if (string.IsNullOrEmpty(toolType)) //It means this is an empty tool
            {
                inspector = new EmptyToolInspector(tool);
            }
            else
            {
                try
                {
                    inspector = (AbstractToolInspector)Activator.CreateInstance(GetInspectorType(toolType), tool);
                }
                catch
                {
                    Debug.LogError("No inspector found for this tool : " + tool.GetName());
                }
            }

            inspector?.Display(this.toolBoxesInspector);

            var defaultToolToggle = new Toggle { text = "Default tool" };
            defaultToolToggle.RegisterValueChangedCallback(e =>
            {
                if (e.newValue)
                {
                    defaultToolToggle.RemoveFromClassList("toggle-off");
                    defaultToolToggle.AddToClassList("toggle-on");
                    if (this.defaultTool != null)
                        this.defaultTool.GetInformation().isDefault = false;
                }
                else
                {
                    defaultToolToggle.RemoveFromClassList("toggle-on");
                    defaultToolToggle.AddToClassList("toggle-off");
                }

                tool.GetInformation().isDefault = e.newValue;
                this.toolboxesHierarchy.Refresh();
            });

            bool isDefault = tool.GetInformation().isDefault;
            defaultToolToggle.value = isDefault;
            defaultToolToggle.AddToClassList(isDefault ? "toggle-on" : "toggle-off");

            var container = new VisualElement();
            container.Add(defaultToolToggle);
            inspector.inspectorUI.Q<Foldout>().Insert(0, container);
        }

        public static Type GetInspectorType(string toolType)
        {
            string toolTypeName = toolType.Split('.').Last(); //To remove a possible namespace
            string toolInspectorTypeName = "DigitalTwinMaker.ToolInspector." + toolTypeName + "Inspector";
            return Type.GetType(toolInspectorTypeName);
        }

        /// <summary>
        /// Called when a user wen to define a tool by drag and dropping a tool from the Tool Explorer to the Inspector.
        /// 
        /// Precondition : - toolElement.userData stores a ToolItem.
        ///                - one node is selected and it is a ToolHierarchyNode
        /// </summary>
        /// <param name="toolElement"></param>
        private void SetTool(object toolElement)
        {
            if (toolElement is not ToolItem tool)
                throw new VisualElementWithNoRequiredUserDataException("Element from drag and drop does not store a ToolItem");

            if (this.currentSelectedNodes.Last() is not ToolHierarchyNode toolItem || this.currentSelectedNodes.Count != 1)
                throw new InvalidOperationException("One and only one node must be selected and it must be a ToolHierarchyNode");

            toolItem.SetTool(tool.type, true);
        }

        #endregion

        #region Tool Library/Explorer

        /// <summary>
        /// Creates a VisualElement for the tool category list.
        /// </summary>
        /// <returns></returns>
        private VisualElement MakeToolCategoryItem()
        {
            var item = new Button();
            item.AddToClassList("list-item");
            item.AddToClassList("grey-bck-hover");

            item.clickable.clicked += () =>
            {
                var categoryItem = item.userData as ToolCategoryItem;
                SelectCategoryItem(categoryItem);
            };

            return item;
        }

        /// <summary>
        /// Binds a ToolCategory with associated VisualElement in the tool category list.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="index"></param>
        private void BindToolCategoryItem(VisualElement item, int index)
        {
            ToolCategoryItem categoryItem = this.toolCategories[index];
            item.userData = categoryItem;

            (item as Button).text = categoryItem.name;

            if (categoryItem.isSelected)
            {
                item.RemoveFromClassList("grey-txt");
                item.AddToClassList("selected-txt");

            }
            else
            {
                item.AddToClassList("grey-txt");
                item.RemoveFromClassList("selected-txt");
            }
        }

        /// <summary>
        /// Updates the content of the tools explorer.
        /// </summary>
        /// <param name="category"></param>
        private void UpdateToolExplorer(ToolCategoryItem category)
        {
            this.toolsLibraryExplorerHeader.text = category.name;
            this.toolsLibraryExplorerScrollView.Clear();

            foreach (ToolItem tool in category.tools)
            {
                TemplateContainer toolItem = UIManager.Instance.toolAssetItem.CloneTree();
                VisualElement toolItemIcon = toolItem.Q<VisualElement>("itemLeft");
                // TODO : set-icon
                Label toolItemLabel = toolItem.Q<Label>("itemLabel");
                toolItemLabel.text = tool.name;

                toolItem.AddManipulator(new DragManipulator(DragType.ToolboxesMakerAddTool, DragType.ToolboxesMakerSetTool));
                toolItem.userData = tool;

                toolItem.RegisterCallback<MouseUpEvent>(e =>
                {
                    if (e.button == 0 && e.clickCount == 1)
                        UpdateToolInfo(tool);
                });

                this.toolsLibraryExplorerScrollView.Add(toolItem);
            }
        }

        /// <summary>
        /// Updates the content of the tool information.
        /// </summary>
        /// <param name="tool"></param>
        private void UpdateToolInfo(ToolItem tool)
        {
            // TODO : set Icon
            this.toolIcon.style.backgroundImage = null;
            this.toolName.text = tool.name;
            this.toolDescription.text = tool.descritpion;
        }

        /// <summary>
        /// Selects a tool category to update the content of the tool explorer.
        /// </summary>
        /// <param name="categoryItem"></param>
        private void SelectCategoryItem(ToolCategoryItem categoryItem)
        {
            categoryItem.isSelected = true;
            if (this.currentCategorySelected != null) this.currentCategorySelected.isSelected = false;
            this.currentCategorySelected = categoryItem;
            UpdateToolExplorer(categoryItem);
            this.toolsCategoriesListView.Rebuild();
        }

        #endregion

        #region AbstractPopup methods

        /// <summary>
        /// Closes the pop up and sends the modifications to the PlayAPI.
        /// </summary>
        public override void ValidatePopUp()
        {
            var toolboxes = new List<InformationEditionToolbox>();

            foreach (ToolboxHierarchyNode toolbox in this.toolboxesHierarchy.root.GetChildren())
            {
                toolboxes.Add(toolbox.GetInformation());
            }

            var message = new SetToolboxToolBoxMessage { toolboxes = toolboxes, isFlat = this.showOnlyToolsInBrowser.value };
            SketchAPI.SendMessageToComponent(message, this.component, true);

            ClosePopUp();
        }

        /// <summary>
        /// Opens the pop up and displays the current toolbox/tool hierarchy stored by the component.
        /// </summary>
        /// <param name="component"></param>
        public void OpenAndSetUpPopUp(AbstractComponent component)
        {
            //1.Recreate the hierarchy
            this.component = component;
            var info = component.GetInformation() as InformationToolBoxMessage;
            List<InformationEditionToolbox> toolboxes = info.toolboxes;

            this.toolboxesHierarchy.Clear();
            foreach (InformationEditionToolbox toolbox in toolboxes)
            {
                var toolboxNode = new ToolboxHierarchyNode(this.toolboxesHierarchy, toolbox.label, toolbox.id);
                foreach (InformationEditionTool tool in toolbox.tools)
                {
                    var toolNode = new ToolHierarchyNode(this.toolboxesHierarchy, tool);
                    toolboxNode.AddChild(toolNode, true);

                    if (tool.isDefault)
                        this.defaultTool = toolNode;
                }

                this.toolboxesHierarchy.root.AddChild(toolboxNode, true);
            }

            this.toolboxesHierarchy.root.OpenFolder(true);

            //2. Load tool which can be added
            var defaultCategory = new ToolCategoryItem { name = "Standart Tools" };

            foreach (PlayAPI.ToolInformation tool in SketchAPI.GetTools())
            {
                defaultCategory.tools.Add(new ToolItem { name = tool.label, type = tool.type, descritpion = "" });
            }

            this.toolCategories.Clear();
            this.toolCategories.Add(defaultCategory);
            this.toolsCategoriesListView.Rebuild();
            SelectCategoryItem(defaultCategory);

            //3. Pull extra data
            this.showOnlyToolsInBrowser.value = info.isFlat;

            //4.Open pop up
            this.toolName.text = string.Empty;
            this.toolDescription.text = string.Empty;
            this.toolIcon.style.display = DisplayStyle.None;
            base.OpenPopUp();
        }

        #endregion

        #region Helper methods

        /// <summary>
        /// Returns a unique name from node based on the first argument.
        /// Pre condition : node has a parent
        /// </summary>
        /// <param name="name"></param>
        /// <param name="node"></param>
        /// <returns></returns>
        private string GetUniqueName(string name, HierarchyNode node)
        {
            if (node.GetParent() == null)
            {
                throw new ArgumentException(node.GetName() + " must have a parent");
            }

            string uniqueName = name;
            int i = 0;
            while (node.GetParent().GetChildren().Count(child => ((child.GetName() == uniqueName) && (child != node))) != 0)
            {
                i++;
                uniqueName = name + "(" + i.ToString() + ")";
            }

            return uniqueName;
        }

        #endregion
    }

    internal class ToolCategoryItem
    {
        public string name;
        public bool isSelected = false;
        public List<ToolItem> tools = new();
    }

    internal class ToolItem
    {
        public string name;
        public string type;
        public string descritpion;
        public Type toolType;
    }
}