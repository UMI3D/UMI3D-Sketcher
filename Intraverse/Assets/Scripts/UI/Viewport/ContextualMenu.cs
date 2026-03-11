using DigitalTwinMaker.Assets;
using DigitalTwinMaker.UI;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class ContextualMenu : inetum.unityUtils.Singleton<ContextualMenu>
{
    #region Fields

    public VisualElement menu;
    public VisualElement menuContainer;

    private System.Action renameCallback;
    private System.Action deleteCallback;

    public bool isMenuOpened = false;
    public bool wasOpenedThisFrame = false;

    private bool isViewportMenu;
    private bool isAssetLibraryMenu;
    private bool isRenamingAllowed = false;
    private bool isDeletingAllowed = false;
    private bool isDuplicatingAllowed = false;

    private readonly VisualElement renameElement;
    private readonly VisualElement newElement;
    private readonly VisualElement selectChildrenElement;
    private readonly VisualElement isolateElement;
    private readonly VisualElement copyElement;
    private readonly VisualElement cutElement;
    private readonly VisualElement pasteElement;
    private readonly VisualElement duplicateElement;
    private readonly VisualElement deleteElement;
    private readonly VisualElement customButtonsContainer;

    private readonly VisualElement updateDownloadedProductElement;
    private readonly VisualElement deleteDownloadedProductElement;
    private readonly Button renameBtn;
    private readonly Button deleteBtn;

    private readonly VisualElement updateAssetElement;

    private AssetGraphPanel currentPanel;

    #endregion

    public ContextualMenu() : base() { }

    public ContextualMenu(VisualElement element) : this()
    {

        this.menu = element;
        this.menuContainer = this.menu.Q<VisualElement>("contextualMenuContainer");
        this.menu.RegisterCallback<GeometryChangedEvent>(RectifyMenuPosition);

        this.renameElement = element.Q<VisualElement>("renameButtonContainer");
        this.renameBtn = element.Q<Button>("renameBtn");
        this.renameBtn.clickable.clicked += () =>
        {
            if (!this.isRenamingAllowed)
            {
                CloseMenu();

                return;
            }

            if (this.isViewportMenu)
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1 && UIManager.Instance.inspectorPanel.IsElementVisible(SketchAPI.CurrentItemsSelected[0]))
                    SketchAPI.CurrentItemsSelected[0].FocusToRename();
            }
            else if (this.isAssetLibraryMenu)
            {
                if (SketchAPI.AssetsLibraryItemsSelected.Count == 1 && SketchAPI.AssetsLibraryItemsSelected[0].canModify)
                    SketchAPI.AssetsLibraryItemsSelected[0].FocusToModifyName();
            }
            else
            {
                if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0].canModify)
                    SketchAPI.AssetsExplorerItemsSelected[0].FocusToRenameInExplorer();
            }

            this.renameCallback?.Invoke();

            CloseMenu();
        };

        this.selectChildrenElement = element.Q<VisualElement>("selectChildrenButtonContainer");
        element.Q<Button>("selectChildrenBtn").clickable.clicked += () =>
        {
            if (this.currentPanel != null)
            {
                UIManager.Instance.inspectorPanel.AddAllChildrenToSelection(this.currentPanel);
            }
            else
            {
                if (SketchAPI.CurrentItemsSelected.Count > 0)
                    UIManager.Instance.inspectorPanel.AddAllChildrenToSelection(SketchAPI.CurrentItemsSelected[^1]);
            }

            CloseMenu();
        };

        this.isolateElement = element.Q<VisualElement>("isolateButtonContainer");
        element.Q<Button>("isolateBtn").clickable.clicked += () =>
        {
            this.currentPanel?.Select();

            SketchAPI.ToogleIsolate();
            CloseMenu();
        };

        this.newElement = element.Q<VisualElement>("newButtonContainer");
        element.Q<Button>("newBtn").clickable.clicked += () =>
        {
            this.currentPanel?.Select();

            SketchAPI.CreateNewAsset();
            CloseMenu();
        };

        this.copyElement = element.Q<VisualElement>("copyButtonContainer");
        this.copyElement.style.display = DisplayStyle.None;
        element.Q<Button>("copyBtn").clickable.clicked += () =>
        {

        };

        this.cutElement = element.Q<VisualElement>("cutButtonContainer");
        this.cutElement.style.display = DisplayStyle.None;
        element.Q<Button>("cutBtn").clickable.clicked += () =>
        {

        };

        this.pasteElement = element.Q<VisualElement>("pastButtonContainer");
        this.pasteElement.style.display = DisplayStyle.None;
        element.Q<Button>("pastBtn").clickable.clicked += () =>
        {

        };

        this.duplicateElement = element.Q<VisualElement>("duplicateButtonContainer");

        element.Q<Button>("duplicateBtn").clickable.clicked += () =>
        {
            if (this.isDuplicatingAllowed && SketchAPI.CurrentItemsSelected.Count > 0)
            {
                SketchAPI.DuplicateAssets();
            }
        };

        this.deleteElement = element.Q<VisualElement>("delButtonContainer");
        this.deleteBtn = element.Q<Button>("delBtn");
        this.deleteBtn.clickable.clicked += () =>
        {
            if (this.isDeletingAllowed && this.deleteCallback == null)
            {
                this.currentPanel?.Select();

                UIManager.Instance.OpenDeleteObjectsPopUp();
            }
            else if (this.isDeletingAllowed && this.deleteCallback != null)
                this.deleteCallback.Invoke();

            CloseMenu();
        };

        this.customButtonsContainer = element.Q<VisualElement>("customButtonsContainer");

        this.updateDownloadedProductElement = element.Q<VisualElement>("updateDownloadedButtonContainer");
        element.Q<Button>("updateDownloadedBtn").clickable.clicked += () =>
        {
            foreach (AbstractAssetItem asset in SketchAPI.AssetsExplorerItemsSelected)
                if (asset is DownloadableProductItem downloadable)
                    downloadable.Update();

            CloseMenu();
        };

        this.deleteDownloadedProductElement = element.Q<VisualElement>("deleteDownloadedButtonContainer");
        element.Q<Button>("deleteDownloadedBtn").clickable.clicked += () =>
        {
            foreach (AbstractAssetItem asset in SketchAPI.AssetsExplorerItemsSelected)
                if (asset is DownloadableProductItem downloadable)
                    downloadable.Delete();

            CloseMenu();
        };

        updateAssetElement = element.Q<VisualElement>("updateAssetButtonContainer");
        updateAssetElement.Q<Button>("updateAssetdBtn").clickable.clicked += () =>
        {
            UIManager.Instance.OpenUpdateObjectsPopUp(SketchAPI.AssetsExplorerItemsSelected.Where(a => a is ResourceItem));
        };

        menu.style.left = -4000;
    }

    /// <summary>
    /// Opens the contextual menu (contextual menu for the hierarchy or viewport).
    /// </summary>
    /// <param name="enableRenaming"></param>
    /// <param name="panel"></param>
    public void OpenMenu(bool enableRenaming, AssetGraphPanel panel = null)
    {
        this.currentPanel = panel;

        this.isMenuOpened = true;
        this.isViewportMenu = true;
        this.isAssetLibraryMenu = false;
        this.wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        this.menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        this.menu.style.top = (Screen.height - Input.mousePosition.y) * ScreenScaler.WindowScale;

        this.customButtonsContainer.Clear();

        this.deleteElement.style.display = DisplayStyle.None;
        this.deleteDownloadedProductElement.style.display = DisplayStyle.None;
        this.updateDownloadedProductElement.style.display = DisplayStyle.None;
        this.isolateElement.style.display = DisplayStyle.None;
        this.newElement.style.display = DisplayStyle.None;
        this.selectChildrenElement.style.display = DisplayStyle.None;
        this.renameElement.style.display = DisplayStyle.None;

        updateAssetElement.style.display = DisplayStyle.None;

                if (enableRenaming)
        {
            this.renameElement.style.display = DisplayStyle.Flex;
            Button button = this.renameElement.Q<Button>();
            //To rename a GraphPanel
            if (SketchAPI.CurrentItemsSelected.Count == 1 && UIManager.Instance.inspectorPanel.IsElementVisible(SketchAPI.CurrentItemsSelected[0]))
            {
                this.isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);
        }

        this.isDuplicatingAllowed = false;
        foreach (AssetGraphPanel dupPanel in SketchAPI.CurrentItemsSelected)
        {
            if (dupPanel.GetData() is not DigitalTwinMaker.Scene.GenericPart)
            {
                this.isDuplicatingAllowed = true;
            }
        }

        this.duplicateElement.style.display = DisplayStyle.Flex;
        ChangeButtonColor(this.duplicateElement.Q<Button>(), this.isDuplicatingAllowed);

        if (SketchAPI.isIsolateModeOn)
            this.menu.Q<Button>("isolateBtn").text = "Unisolate";
        else
            this.menu.Q<Button>("isolateBtn").text = "Isolate";

        if (SketchAPI.CurrentItemsSelected.Count > 0 || this.currentPanel != null)
        {
            this.isDeletingAllowed = true;
            this.deleteElement.style.display = DisplayStyle.Flex;
            this.isolateElement.style.display = DisplayStyle.Flex;
            this.newElement.style.display = DisplayStyle.Flex;
            this.selectChildrenElement.style.display = DisplayStyle.Flex;
        }
        else
        {
            this.newElement.style.display = DisplayStyle.Flex;

            if (SketchAPI.isIsolateModeOn)
                this.isolateElement.style.display = DisplayStyle.Flex;
        }

        this.menu.MarkDirtyRepaint();
    }

    /// <summary>
    /// Opens the menu for the AssetExplorer.
    /// </summary>
    public void OpenAssetExplorerMenu()
    {
        this.isMenuOpened = true;
        this.isViewportMenu = false;
        this.isAssetLibraryMenu = false;
        this.wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        this.menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        this.menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        this.customButtonsContainer.Clear();

        this.isolateElement.style.display = DisplayStyle.None;
        this.newElement.style.display = DisplayStyle.None;
        this.selectChildrenElement.style.display = DisplayStyle.None;
        this.renameElement.style.display = DisplayStyle.Flex;
        this.deleteElement.style.display = DisplayStyle.Flex;
        this.deleteDownloadedProductElement.style.display = DisplayStyle.None;
        this.updateDownloadedProductElement.style.display = DisplayStyle.None;
        this.duplicateElement.style.display = DisplayStyle.None;

        updateAssetElement.style.display = DisplayStyle.None;

        foreach (AbstractAssetItem asset in SketchAPI.AssetsExplorerItemsSelected)
            if (asset is ResourceItem assetItem)
                updateAssetElement.style.display = DisplayStyle.Flex;

        Button button = renameElement.Q<Button>();
        if (SketchAPI.AssetsExplorerItemsSelected.Count == 1)
        {
            AbstractAssetItem asset = SketchAPI.AssetsExplorerItemsSelected[0];

            if (asset.canModify && AssetsPanel.Instance.AssetWhoseContentDisplayedInExplorer.GetChildren().Contains(asset))
            {
                this.isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);

            if (asset is DownloadableProductItem downloadable && downloadable.state == DownloadableProductItem.DownloadableState.Downloaded)
            {
                this.deleteDownloadedProductElement.style.display = DisplayStyle.Flex;
                this.updateDownloadedProductElement.style.display = DisplayStyle.Flex;
            }
        }
        else
        {
            ChangeButtonColor(button, false);

            if (SketchAPI.AssetsExplorerItemsSelected.Count > 1 && SketchAPI.AssetsExplorerItemsSelected.All(a => a is DownloadableProductItem d && d.state == DownloadableProductItem.DownloadableState.Downloaded))
            {
                this.deleteDownloadedProductElement.style.display = DisplayStyle.Flex;
                this.updateDownloadedProductElement.style.display = DisplayStyle.Flex;
            }
        }

        Button delBtn = this.deleteElement.Q<Button>();

        if (SketchAPI.AssetsExplorerItemsSelected.Count(a => a.CanInitDelete()) > 0)
        {
            this.isDeletingAllowed = true;

            ChangeButtonColor(delBtn, true);
        }
        else
            ChangeButtonColor(delBtn, false);
    }

    /// <summary>
    /// Opens the menu for the Asset Library.
    /// </summary>
    public void OpenAssetLibraryMenu()
    {
        this.isMenuOpened = true;
        this.isViewportMenu = false;
        this.isAssetLibraryMenu = true;
        this.wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        this.menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        this.menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        this.customButtonsContainer.Clear();

        this.isolateElement.style.display = DisplayStyle.None;
        this.newElement.style.display = DisplayStyle.None;
        this.selectChildrenElement.style.display = DisplayStyle.None;

        this.renameElement.style.display = DisplayStyle.Flex;
        this.deleteElement.style.display = DisplayStyle.Flex;

        this.deleteDownloadedProductElement.style.display = DisplayStyle.None;
        this.updateDownloadedProductElement.style.display = DisplayStyle.None;

        updateAssetElement.style.display = DisplayStyle.None;

        Button button = renameElement.Q<Button>();
        if (SketchAPI.AssetsLibraryItemsSelected.Count == 1)
        {
            AssetsLibraryItem asset = SketchAPI.AssetsLibraryItemsSelected[0];
            if (asset.canModify)
            {
                this.isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);

        }
        else
            ChangeButtonColor(button, false);

        Button delBtn = this.deleteElement.Q<Button>();

        if (SketchAPI.AssetsLibraryItemsSelected.Count(a => a.CanInitDelete()) > 0)
        {
            this.isDeletingAllowed = true;

            ChangeButtonColor(delBtn, true);
        }
        else
            ChangeButtonColor(delBtn, false);
    }

    public void OpenToolBoxesMakerHierarchy(System.Action renameCallback, System.Action deleteCallback)
    {
        this.renameCallback = renameCallback;
        this.deleteCallback = deleteCallback;

        this.isMenuOpened = true;
        this.isViewportMenu = false;
        this.isAssetLibraryMenu = true;
        this.wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        this.menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        this.menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        this.customButtonsContainer.Clear();

        this.isDeletingAllowed = true;
        this.isRenamingAllowed = true;

        this.deleteElement.style.display = DisplayStyle.Flex;
        this.renameElement.style.display = DisplayStyle.Flex;
        ChangeButtonColor(this.renameBtn, true);
        ChangeButtonColor(this.deleteBtn, true);

        isolateElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;
        pasteElement.style.display = DisplayStyle.None;
        copyElement.style.display = DisplayStyle.None;
        cutElement.style.display = DisplayStyle.None;
        duplicateElement.style.display = DisplayStyle.None;

        updateAssetElement.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Opens an empty menu. After this methode ContextualMenu.AddCustomButton() can be called to fill it.
    /// </summary>
    public void OpenEmptyContextualMenu()
    {
        this.isMenuOpened = true;
        this.isViewportMenu = false;
        this.isAssetLibraryMenu = true;
        this.wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        this.menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        this.menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        this.customButtonsContainer.Clear();

        this.renameElement.style.display = DisplayStyle.None;
        this.newElement.style.display = DisplayStyle.None;
        this.selectChildrenElement.style.display = DisplayStyle.None;
        this.isolateElement.style.display = DisplayStyle.None;
        this.copyElement.style.display = DisplayStyle.None;
        this.cutElement.style.display = DisplayStyle.None;
        this.pasteElement.style.display = DisplayStyle.None;
        this.duplicateElement.style.display = DisplayStyle.None;
        this.deleteElement.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Adds a custom button to the contextual menu.
    /// Warning sould be called after an Open-- fonction because they all call OpenMenu() which clears these custom buttons.
    /// </summary>
    /// <param name="buttonName"></param>
    public void AddCustomButton(string buttonName, System.Action callback)
    {
        var button = new Button { text = buttonName };
        button.AddToClassList("contexualMenu-button");

        button.clickable.clicked += () =>
        {
            callback?.Invoke();

            CloseMenu();
        };

        this.customButtonsContainer.Add(button);
    }

    public void CloseMenu()
    {
        UIManager.StartCoroutine(ResetIsMenuOpened());
        this.menu.style.left = -4000;

        if (this.currentPanel != null)
        {
            this.currentPanel.UnPreviewHighlight();
            this.currentPanel = null;
        }

        this.isRenamingAllowed = false;
        this.isDeletingAllowed = false;

        this.renameCallback = null;
        this.deleteCallback = null;
    }

    private IEnumerator ResetWasOpenedThisFrame()
    {
        yield return null;

        this.wasOpenedThisFrame = false;
    }

    private IEnumerator ResetIsMenuOpened()
    {
        yield return null;

        this.isMenuOpened = false;
    }

    private void ChangeButtonColor(Button button, bool isEnabled)
    {
        if (isEnabled)
        {
            button.RemoveFromClassList("contextualMenu-inactiveBtn");
            button.AddToClassList("contexualMenu-button");

        }
        else
        {
            button.AddToClassList("contextualMenu-inactiveBtn");
            button.RemoveFromClassList("contexualMenu-button");
        }
    }

    /// <summary>
    /// After a menu opening, checks if every options is in the window. If not, changes the menu position
    /// </summary>
    private void RectifyMenuPosition(GeometryChangedEvent e)
    {
        //1. Along x axis
        float availableRightSpace = Screen.width - this.menu.worldBound.x;

        if (availableRightSpace < this.menuContainer.worldBound.width)
            this.menu.style.left = this.menu.resolvedStyle.left - this.menuContainer.worldBound.width;

        //2. Along y axis
        float availableBottomSpace = Screen.height - this.menu.worldBound.y;

        if (availableBottomSpace < this.menuContainer.worldBound.height)
            this.menu.style.top = this.menu.resolvedStyle.top - this.menuContainer.worldBound.height;
    }
}
