using DigitalTwinMaker.Scene;
using Dreamtime.inputs;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class CustomHierarchy
    {
        private readonly ListView listView;
        private readonly List<HierarchyNode> nodesDisplayed = new List<HierarchyNode>();
        private bool isItemInHierarchyClicked;

        public HierarchyNode root;

        public Func<VisualElement> makeItem;

        public Action<VisualElement, HierarchyNode> bindItem;

        // Multi Select
        private HierarchyNode lastAssetClicked = null;

        public CustomHierarchy(ListView listView)
        {
            this.listView = listView;
            this.listView.makeItem = MakeItem;
            this.listView.bindItem = BindItem;
            this.listView.itemsSource = nodesDisplayed;
            this.listView.selectionType = SelectionType.None;

            root = new CustomHierarchyNode(this, "CustomHierarchyRoot");

            SketchAPI.NothingIsSelected += UnSelectAll;
        }

        private VisualElement MakeItem()
        {
            if (makeItem != null)
            {
                return makeItem.Invoke();
            }
            else
            {
                TemplateContainer newItem = UIManager.Instance.hierarchySceneItem.CloneTree();

                VisualElement foldout = newItem.Q<VisualElement>("foldout");
                Label assetNameLabel = newItem.Q<Label>("itemName");


                assetNameLabel.RegisterCallback<MouseDownEvent>((e) =>
                {
                    if (isItemInHierarchyClicked || PopUpManager.Instance.IsPopUpOpen)
                        return;
                    else
                        isItemInHierarchyClicked = true;

                    var currentAsset = foldout.userData as HierarchyNode;

                    if (e.button == 0)
                    {
                        e.StopPropagation();

                        if (InputManager.Instance.GetControl())
                        {
                            if (currentAsset.IsSelected())
                                currentAsset.UnSelect();
                            else
                                currentAsset.Select();

                            lastAssetClicked = currentAsset;
                        }
                        else if (InputManager.Instance.GetShift())
                        {
                            e.StopPropagation();
                            SketchAPI.UnSelectAll();
                            SelectMultiplePanelsHierarchy(currentAsset);
                        }
                        else
                        {
                            SketchAPI.UnSelectAll();
                            currentAsset.Select();
                            lastAssetClicked = currentAsset;
                        }
                    }
                    else if (e.button == 1)
                    {
                        e.StopPropagation();

                        if (!currentAsset.IsSelected())
                        {
                            SketchAPI.UnSelectAll();
                            currentAsset.Select();
                        }
                        if (currentAsset is AssetHierarchyNode asset)
                            ContextualMenu.Instance.OpenMenu(false, asset.assetPanel);
                    }
                });

                assetNameLabel.RegisterCallback<MouseUpEvent>(e => isItemInHierarchyClicked = false);

                // -------- Bind buttons --------


                //Open close button
                Button openCloseBtn = newItem.Q<Button>("exploreToggle");
                openCloseBtn.clickable.clicked += () =>
                {
                    var asset = foldout.userData as HierarchyNode;
                    if (asset.GetChildren().Count != 0)
                    {
                        if (asset.isFoldoutOpen)
                            asset.CloseFolder();
                        else
                            asset.OpenFolder();
                    }
                };


                //Hide Toggle
                Button hideToggle = newItem.Q<Button>("hideToggle");

                hideToggle.clickable.clicked += () =>
                {
                    var currentNode = hideToggle.userData as HierarchyNode;
                    currentNode.ToggleHide();
                };


                return newItem;
            }
        }

        /// <summary>
        /// Called when users want to select every panel between their previousSelection and the new pane selected. 
        /// </summary>
        private void SelectMultiplePanelsHierarchy(HierarchyNode nodeWhichWasClickedOn)
        {
            if (SceneGraphPanel.Instance.isSelected)
                return;

            SketchAPI.StartMultiSelection();

            int newItemId = -1;
            int lastObjectSelectedId = -1;

            for (int i = 0; i < nodesDisplayed.Count; i++)
            {
                if (nodesDisplayed[i] == nodeWhichWasClickedOn)
                    newItemId = i;

                if (nodesDisplayed[i] == lastAssetClicked)
                    lastObjectSelectedId = i;

                if (newItemId != -1 && lastObjectSelectedId != -1)
                    break;
            }

            if (lastObjectSelectedId == -1)
                lastObjectSelectedId = 0;

            if (newItemId > lastObjectSelectedId)
            {
                for (int i = lastObjectSelectedId; i <= newItemId; i++)
                    nodesDisplayed[i].Select();
            }
            else
            {
                for (int i = newItemId; i <= lastObjectSelectedId; i++)
                    nodesDisplayed[i].Select();
            }

            SketchAPI.StopMultiSelection();
        }

        private void BindItem(VisualElement element, int index)
        {
            if (bindItem != null)
            {
                bindItem(element, nodesDisplayed[index]);
                return;
            }

            HierarchyNode node = nodesDisplayed[index];

            element.name = "sceneItem";
            Label assetNameLabel = element.Q<Label>("itemName");
            assetNameLabel.text = node.GetName();

            element.style.paddingLeft = (node.GetNumberOfParents() - 1) * 10;

            if (node.IsSelected())
                assetNameLabel.style.color = new StyleColor(new Color(1, 0.66f, .16f));
            else if (node.IsHidden())
                assetNameLabel.style.color = new StyleColor(new Color(.45f, .45f, .45f));
            else
                assetNameLabel.style.color = new StyleColor(new Color(.56f, .56f, .56f));


            VisualElement foldout = element.Q<VisualElement>("foldout");
            var previousPanel = (foldout.userData as HierarchyNode);
            if (previousPanel != null && previousPanel != node)
            {
                previousPanel.Foldout = null;
            }
            foldout.userData = node;

            //Add data
            Button hideToggle = element.Q<Button>("hideToggle");
            hideToggle.userData = node;

            if (node.IsHidden())
                hideToggle.RemoveFromClassList("eyeBck");
            else
                hideToggle.AddToClassList("eyeBck");



            Button openCloseBtn = element.Q<Button>("exploreToggle");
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

            node.Foldout = element;
        }

        public void Clear()
        {
            nodesDisplayed.Clear();
            listView.Rebuild();
            root.GetChildren().Clear();
        }

        /// <summary>
        /// Display nodes in the hierarchy
        /// </summary>
        /// <param name="refresh"></param>
        /// <param name="parent"></param>
        /// <param name="offset"></param>
        /// <param name="nodes"></param>
        public void AddNodesToHierarchy(bool refresh, HierarchyNode parent, int offset, params HierarchyNode[] nodes)
        {
            int index = 0;
            if (!parent.IsRoot)
            {
                index = nodesDisplayed.IndexOf(parent);

                if (index + offset + 1 < nodesDisplayed.Count && offset >= 0)
                {
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        nodesDisplayed.Insert(index + i + 1 + offset, nodes[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        nodesDisplayed.Add(nodes[i]);
                    }
                }
            }
            else
            {
                if (index + offset < nodesDisplayed.Count && offset >= 0)
                {
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        nodesDisplayed.Insert(index + i + offset, nodes[i]);
                    }
                }
                else
                {
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        nodesDisplayed.Add(nodes[i]);
                    }
                }
            }

            if (refresh)
            {
                listView.Rebuild();
            }
        }

        /// <summary>
        /// Hides nodes in the hierarchy
        /// </summary>
        /// <param name="refresh"></param>
        /// <param name="nodes"></param>
        public void RemoveNodesFromHierarchy(bool refresh, params HierarchyNode[] nodes)
        {
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodesDisplayed.Contains(nodes[i]))
                {
                    nodesDisplayed.Remove(nodes[i]);
                }

                nodes[i].Foldout = null;
            }
            if (refresh)
            {
                listView.Rebuild();
            }
        }

        public void Refresh()
        {
            listView.Rebuild();

            UIManager.StartCoroutine(RefreshCoroutine());
        }

        private IEnumerator RefreshCoroutine()
        {
            yield return null;

            listView.Rebuild();
        }

        public bool IsVisible()
        {
            return listView.style.display == DisplayStyle.Flex;
        }

        public void SetVisibility(bool val)
        {
            if (val)
                listView.style.display = DisplayStyle.Flex;
            else
                listView.style.display = DisplayStyle.None;
        }

        private void UnSelectAll()
        {
            foreach (HierarchyNode node in nodesDisplayed)
            {
                node.UnSelect();
            }
        }

        /// <summary>
        /// Only return a resut if the item is currently displayed.
        /// </summary>
        /// <param name="panel"></param>
        /// <returns></returns>
        public AssetHierarchyNode GetAssetItem(AssetGraphPanel panel)
        {
            HierarchyNode res = nodesDisplayed.Find(n =>
            {
                if (n is AssetHierarchyNode a)
                {
                    if (a.assetPanel == panel)
                        return true;
                    else return false;
                }

                else
                    return false;
            });

            return res as AssetHierarchyNode;
        }

    }

}

