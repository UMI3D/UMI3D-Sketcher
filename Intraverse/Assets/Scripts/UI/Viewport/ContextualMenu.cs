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

    private AssetGraphPanel currentPanel;

    #endregion

    public ContextualMenu() : base() { }

    public ContextualMenu(VisualElement element) : this()
    {

        menu = element;
        menuContainer = menu.Q<VisualElement>("contextualMenuContainer");
        menu.RegisterCallback<GeometryChangedEvent>(RectifyMenuPosition);

        renameElement = element.Q<VisualElement>("renameButtonContainer");
        renameBtn = element.Q<Button>("renameBtn");
        renameBtn.clickable.clicked += () =>
        {
            if (!isRenamingAllowed)
            {
                CloseMenu();

                return;
            }

            if (isViewportMenu)
            {
                if (SketchAPI.CurrentItemsSelected.Count == 1 && UIManager.Instance.inspectorPanel.IsElementVisible(SketchAPI.CurrentItemsSelected[0]))
                    SketchAPI.CurrentItemsSelected[0].FocusToRename();
            }
            else if (isAssetLibraryMenu)
            {
                if (SketchAPI.AssetsLibraryItemsSelected.Count == 1 && SketchAPI.AssetsLibraryItemsSelected[0].canModify)
                    SketchAPI.AssetsLibraryItemsSelected[0].FocusToModifyName();
            }
            else
            {
                if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0].canModify)
                    SketchAPI.AssetsExplorerItemsSelected[0].FocusToRenameInExplorer();
            }

            renameCallback?.Invoke();

            CloseMenu();
        };

        selectChildrenElement = element.Q<VisualElement>("selectChildrenButtonContainer");
        element.Q<Button>("selectChildrenBtn").clickable.clicked += () =>
        {
            if (currentPanel != null)
            {
                UIManager.Instance.inspectorPanel.AddAllChildrenToSelection(currentPanel);
            }
            else
            {
                if (SketchAPI.CurrentItemsSelected.Count > 0)
                    UIManager.Instance.inspectorPanel.AddAllChildrenToSelection(SketchAPI.CurrentItemsSelected[SketchAPI.CurrentItemsSelected.Count - 1]);
            }

            CloseMenu();
        };

        isolateElement = element.Q<VisualElement>("isolateButtonContainer");
        element.Q<Button>("isolateBtn").clickable.clicked += () =>
        {
            if (currentPanel != null)
                currentPanel.Select();

            SketchAPI.ToogleIsolate();
            CloseMenu();
        };

        newElement = element.Q<VisualElement>("newButtonContainer");
        element.Q<Button>("newBtn").clickable.clicked += () =>
        {
            if (currentPanel != null)
                currentPanel.Select();

            SketchAPI.CreateNewAsset();
            CloseMenu();
        };

        copyElement = element.Q<VisualElement>("copyButtonContainer");
        copyElement.style.display = DisplayStyle.None;
        element.Q<Button>("copyBtn").clickable.clicked += () =>
        {

        };

        cutElement = element.Q<VisualElement>("cutButtonContainer");
        cutElement.style.display = DisplayStyle.None;
        element.Q<Button>("cutBtn").clickable.clicked += () =>
        {

        };

        pasteElement = element.Q<VisualElement>("pastButtonContainer");
        pasteElement.style.display = DisplayStyle.None;
        element.Q<Button>("pastBtn").clickable.clicked += () =>
        {

        };

        duplicateElement = element.Q<VisualElement>("duplicateButtonContainer");

        element.Q<Button>("duplicateBtn").clickable.clicked += () =>
        {
            if (isDuplicatingAllowed && SketchAPI.CurrentItemsSelected.Count > 0)
            {
                SketchAPI.DuplicateAssets();
            }
        };

        deleteElement = element.Q<VisualElement>("delButtonContainer");
        deleteBtn = element.Q<Button>("delBtn");
        deleteBtn.clickable.clicked += () =>
        {
            if (isDeletingAllowed && deleteCallback == null)
            {
                if (currentPanel != null)
                    currentPanel.Select();

                UIManager.Instance.OpenDeleteObjectsPopUp();
            }
            else if (isDeletingAllowed && deleteCallback != null)
                deleteCallback.Invoke();

            CloseMenu();
        };

        customButtonsContainer = element.Q<VisualElement>("customButtonsContainer");

        updateDownloadedProductElement = element.Q<VisualElement>("updateDownloadedButtonContainer");
        element.Q<Button>("updateDownloadedBtn").clickable.clicked += () =>
        {
            foreach (AbstractAssetItem asset in SketchAPI.AssetsExplorerItemsSelected)
                if (asset is DownloadableProductItem downloadable)
                    downloadable.Update();

            CloseMenu();
        };

        deleteDownloadedProductElement = element.Q<VisualElement>("deleteDownloadedButtonContainer");
        element.Q<Button>("deleteDownloadedBtn").clickable.clicked += () =>
        {
            foreach (AbstractAssetItem asset in SketchAPI.AssetsExplorerItemsSelected)
                if (asset is DownloadableProductItem downloadable)
                    downloadable.Delete();

            CloseMenu();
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
        currentPanel = panel;

        isMenuOpened = true;
        isViewportMenu = true;
        isAssetLibraryMenu = false;
        wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        menu.style.top = (Screen.height - Input.mousePosition.y) * ScreenScaler.WindowScale;

        customButtonsContainer.Clear();

        deleteElement.style.display = DisplayStyle.None;
        deleteDownloadedProductElement.style.display = DisplayStyle.None;
        updateDownloadedProductElement.style.display = DisplayStyle.None;
        isolateElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;
        renameElement.style.display = DisplayStyle.None;

        if (enableRenaming)
        {
            renameElement.style.display = DisplayStyle.Flex;
            Button button = renameElement.Q<Button>();
            //To rename a GraphPanel
            if (SketchAPI.CurrentItemsSelected.Count == 1 && UIManager.Instance.inspectorPanel.IsElementVisible(SketchAPI.CurrentItemsSelected[0]))
            {
                isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);
        }

        isDuplicatingAllowed = false;
        foreach (AssetGraphPanel dupPanel in SketchAPI.CurrentItemsSelected)
        {
            if (!(dupPanel.GetData() is DigitalTwinMaker.Scene.GenericPart))
            {
                isDuplicatingAllowed = true;
            }
        }
        duplicateElement.style.display = DisplayStyle.Flex;
        ChangeButtonColor(duplicateElement.Q<Button>(), isDuplicatingAllowed);

        if (SketchAPI.isIsolateModeOn)
            menu.Q<Button>("isolateBtn").text = "Unisolate";
        else
            menu.Q<Button>("isolateBtn").text = "Isolate";

        if (SketchAPI.CurrentItemsSelected.Count > 0 || currentPanel != null)
        {
            isDeletingAllowed = true;
            deleteElement.style.display = DisplayStyle.Flex;
            isolateElement.style.display = DisplayStyle.Flex;
            newElement.style.display = DisplayStyle.Flex;
            selectChildrenElement.style.display = DisplayStyle.Flex;
        }
        else
        {
            newElement.style.display = DisplayStyle.Flex;

            if (SketchAPI.isIsolateModeOn)
                isolateElement.style.display = DisplayStyle.Flex;
        }

        menu.MarkDirtyRepaint();
    }

    /// <summary>
    /// Opens the menu for the AssetExplorer.
    /// </summary>
    public void OpenAssetExplorerMenu()
    {
        isMenuOpened = true;
        isViewportMenu = false;
        isAssetLibraryMenu = false;
        wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        customButtonsContainer.Clear();

        isolateElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;
        renameElement.style.display = DisplayStyle.Flex;
        deleteElement.style.display = DisplayStyle.Flex;
        deleteDownloadedProductElement.style.display = DisplayStyle.None;
        updateDownloadedProductElement.style.display = DisplayStyle.None;
        duplicateElement.style.display = DisplayStyle.None;

        Button button = renameElement.Q<Button>();
        if (SketchAPI.AssetsExplorerItemsSelected.Count == 1)
        {
            AbstractAssetItem asset = SketchAPI.AssetsExplorerItemsSelected[0];

            if (asset.canModify && AssetsPanel.Instance.AssetWhoseContentDisplayedInExplorer.GetChildren().Contains(asset))
            {
                isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);

            if (asset is DownloadableProductItem downloadable && downloadable.state == DownloadableProductItem.DownloadableState.Downloaded)
            {
                deleteDownloadedProductElement.style.display = DisplayStyle.Flex;
                updateDownloadedProductElement.style.display = DisplayStyle.Flex;
            }
        }
        else
        {
            ChangeButtonColor(button, false);

            if (SketchAPI.AssetsExplorerItemsSelected.Count > 1 && SketchAPI.AssetsExplorerItemsSelected.All(a => a is DownloadableProductItem d && d.state == DownloadableProductItem.DownloadableState.Downloaded))
            {
                deleteDownloadedProductElement.style.display = DisplayStyle.Flex;
                updateDownloadedProductElement.style.display = DisplayStyle.Flex;
            }
        }

        Button delBtn = deleteElement.Q<Button>();

        if (SketchAPI.AssetsExplorerItemsSelected.Count(a => a.CanInitDelete()) > 0)
        {
            isDeletingAllowed = true;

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
        isMenuOpened = true;
        isViewportMenu = false;
        isAssetLibraryMenu = true;
        wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        customButtonsContainer.Clear();

        isolateElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;

        renameElement.style.display = DisplayStyle.Flex;
        deleteElement.style.display = DisplayStyle.Flex;

        deleteDownloadedProductElement.style.display = DisplayStyle.None;
        updateDownloadedProductElement.style.display = DisplayStyle.None;

        Button button = renameElement.Q<Button>();
        if (SketchAPI.AssetsLibraryItemsSelected.Count == 1)
        {
            AssetsLibraryItem asset = SketchAPI.AssetsLibraryItemsSelected[0];
            if (asset.canModify)
            {
                isRenamingAllowed = true;

                ChangeButtonColor(button, true);
            }
            else
                ChangeButtonColor(button, false);

        }
        else
            ChangeButtonColor(button, false);

        Button delBtn = deleteElement.Q<Button>();

        if (SketchAPI.AssetsLibraryItemsSelected.Count(a => a.CanInitDelete()) > 0)
        {
            isDeletingAllowed = true;

            ChangeButtonColor(delBtn, true);
        }
        else
            ChangeButtonColor(delBtn, false);
    }

    public void OpenToolBoxesMakerHierarchy(System.Action renameCallback, System.Action deleteCallback)
    {
        this.renameCallback = renameCallback;
        this.deleteCallback = deleteCallback;

        isMenuOpened = true;
        isViewportMenu = false;
        isAssetLibraryMenu = true;
        wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        customButtonsContainer.Clear();

        isDeletingAllowed = true;
        isRenamingAllowed = true;

        deleteElement.style.display = DisplayStyle.Flex;
        renameElement.style.display = DisplayStyle.Flex;
        ChangeButtonColor(renameBtn, true);
        ChangeButtonColor(deleteBtn, true);

        isolateElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;
        pasteElement.style.display = DisplayStyle.None;
        copyElement.style.display = DisplayStyle.None;
        cutElement.style.display = DisplayStyle.None;
        duplicateElement.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Opens an empty menu. After this methode ContextualMenu.AddCustomButton() can be called to fill it.
    /// </summary>
    public void OpenEmptyContextualMenu()
    {
        isMenuOpened = true;
        isViewportMenu = false;
        isAssetLibraryMenu = true;
        wasOpenedThisFrame = true;
        UIManager.StartCoroutine(ResetWasOpenedThisFrame());

        menu.style.left = Input.mousePosition.x * ScreenScaler.WindowScale;
        menu.style.top = ((Screen.height - Input.mousePosition.y) - 6 * 29) * ScreenScaler.WindowScale;

        customButtonsContainer.Clear();

        renameElement.style.display = DisplayStyle.None;
        newElement.style.display = DisplayStyle.None;
        selectChildrenElement.style.display = DisplayStyle.None;
        isolateElement.style.display = DisplayStyle.None;
        copyElement.style.display = DisplayStyle.None;
        cutElement.style.display = DisplayStyle.None;
        pasteElement.style.display = DisplayStyle.None;
        duplicateElement.style.display = DisplayStyle.None;
        deleteElement.style.display = DisplayStyle.None;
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

        customButtonsContainer.Add(button);
    }

    public void CloseMenu()
    {
        UIManager.StartCoroutine(ResetIsMenuOpened());
        menu.style.left = -4000;

        if (currentPanel != null)
        {
            currentPanel.UnPreviewHighlight();
            currentPanel = null;
        }

        isRenamingAllowed = false;
        isDeletingAllowed = false;

        renameCallback = null;
        deleteCallback = null;
    }

    private IEnumerator ResetWasOpenedThisFrame()
    {
        yield return null;

        wasOpenedThisFrame = false;
    }

    private IEnumerator ResetIsMenuOpened()
    {
        yield return null;

        isMenuOpened = false;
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
        float availableRightSpace = Screen.width - menu.worldBound.x;

        if (availableRightSpace < menuContainer.worldBound.width)
            menu.style.left = menu.resolvedStyle.left - menuContainer.worldBound.width;

        //2. Along y axis
        float availableBottomSpace = Screen.height - menu.worldBound.y;

        if (availableBottomSpace < menuContainer.worldBound.height)
            menu.style.top = menu.resolvedStyle.top - menuContainer.worldBound.height;
    }
}
