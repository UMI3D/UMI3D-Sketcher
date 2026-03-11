using Dreamtime.inputs;
using Intraverse.Front.Sketcher.Windows;
using Intraverse.UI;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace DigitalTwinMaker.UI
{
    /// <summary>
    /// This class handles the shortcuts except the ones used for the camera.
    /// </summary>
    public class ShortcutInputManager : MonoBehaviour
    {
        private IWindowManager windowManager;

        private bool init = false;

        private async void Start()
        {
            await Task.Yield();

            this.windowManager = UIManager.Instance.ServiceProvider.GetRequiredService<IWindowManager>();
            Debug.Assert(this.windowManager != null);
            this.init = true;
        }

        private void Update()
        {
            if (!this.init)
                return;

            if (UIManager.Instance.IsLoadingScreenDisplayed())
            {
                if (UIManager.Instance.CanCancelLoading && InputManager.Instance.GetEscapeDown())
                    SketchAPI.CancelLoading();

                return;
            }

            // Pop up

            PopupShortcuts();

            this.windowManager.CheckShortcuts(InputManager.Instance);

            // FROM HERE, ONLY WHEN EDITOR IS OPENED

            if (!UIManager.Instance.IsEditorOpen)
                return;

            if (!UIManager.Instance.IsInputBeingModified)
            {
                if (!UIManager.Instance.IsPopUpOrMenuOpen)
                {
                    ImportShortcuts();

                    SelectionShortcuts();

                    FileMenuShortcuts();

                    ToolPanelShortcuts();

                    MultiPanelShortcuts();

                    ModificationShortcuts();
                }

                UndoRedoShortcuts();
            }
        }

        private void SelectionShortcuts()
        {
            if (UIManager.Instance.IsMouseHoveringHierarchyOrViewport() && UIManager.Instance.IsSceneEditorDisplayed)
            {
                if (InputManager.Instance.GetSelectAllInputDown())
                {
                    UIManager.Instance.inspectorPanel.SelectAll();
                }
                else if (InputManager.Instance.GetEscape())
                {
                    SketchAPI.UnSelectAll();
                }
            }
        }

        private void ToolPanelShortcuts()
        {
            if (InputManager.Instance.GetTransformInputDown())
                UIManager.Instance.SetCurrentCursorMode(ModeCursor.Move);
            else if (InputManager.Instance.GetCursorToolInputDown())
                UIManager.Instance.SetCurrentCursorMode(ModeCursor.Select);
        }

        private void FileMenuShortcuts()
        {
            if (InputManager.Instance.GetSaveInputDown())
            {
                UIManager.Instance.Save();
            }
            else if (InputManager.Instance.GetSaveAsInputDown())
            {
                UIManager.Instance.Save(true);
            }
            else if (InputManager.Instance.GetExportToFactoryInputDown())
            {
                UIManager.Instance.ExportToFactory();
            }
            else if (InputManager.Instance.GetSaveLocalInputDown())
            {
                UIManager.Instance.SaveLocal();
            }
            else if (InputManager.Instance.GetStartStopServerInputDown())
            {
                if (SketchAPI.areServerSettingsSaved)
                {
                    if (SketchAPI.isUMI3DServerLaunched)
                        SketchAPI.StopUMI3D();
                    else
                        SketchAPI.LaunchUMI3D();
                }
                else if (!UIManager.Instance.serverSettingsPopUp.IsDisplayed())
                {
                    UIManager.Instance.serverSettingsPopUp.OpenPopUp();
                }
            }
            else if (InputManager.Instance.GetCloseProjectInputDown())
            {
                if (PlayAPI.HasUnsavedChanges())
                {
                    UIManager.Instance.closeProjectConfirmationPopUp.OpenPopUp(() =>
                    {
                        SketchAPI.CloseProject();
                        UIManager.Instance.CloseEditor();
                    });
                }
                else
                {
                    SketchAPI.CloseProject();
                    UIManager.Instance.CloseEditor();
                }
            }
        }

        private void MultiPanelShortcuts()
        {
            if (InputManager.Instance.GetDeleteInputDown())
            {
                UIManager.Instance.OpenDeleteObjectsPopUp();
            }

            if (InputManager.Instance.GetDuplicateInputDown() && this.windowManager.Windows.All(w => !w.IsOpen))
            {
                SketchAPI.DuplicateAssets();
            }

            if (InputManager.Instance.GetRenameInputDown())
            {
                if (UIManager.Instance.FocusViewport)
                {
                    if (SketchAPI.CurrentItemsSelected.Count == 1 && UIManager.Instance.inspectorPanel.IsElementVisible(SketchAPI.CurrentItemsSelected[0]))
                        SketchAPI.CurrentItemsSelected[0].FocusToRename();
                }
                else if (UIManager.Instance.FocusAssetsLibraries)
                {
                    if (SketchAPI.AssetsLibraryItemsSelected.Count == 1 && SketchAPI.AssetsLibraryItemsSelected[0].canModify)
                        SketchAPI.AssetsLibraryItemsSelected[0].FocusToModifyName();
                }
                else if (UIManager.Instance.FocusAssetsExplorer)
                {
                    if (SketchAPI.AssetsExplorerItemsSelected.Count == 1 && SketchAPI.AssetsExplorerItemsSelected[0].canModify)
                        SketchAPI.AssetsExplorerItemsSelected[0].FocusToRenameInExplorer();
                }
            }
        }

        private void PopupShortcuts()
        {
            if (UIManager.Instance.IsInputBeingModified)
                return;

            if (InputManager.Instance.GetEscapeDown())
            {
                PopUpManager.Instance.CloseCurrentPopUp();
            }
            else if (InputManager.Instance.GetEnterDown())
            {
                PopUpManager.Instance.ValidateCurrentPopUp();
            }
        }

        private void ModificationShortcuts()
        {
            if (InputManager.Instance.GetIsolateInputDown())
                SketchAPI.ToogleIsolate();

            if (InputManager.Instance.GetNothingInput())
                UIManager.Instance.nothingHerePopUp.OpenPopUp();
        }

        private void ImportShortcuts()
        {
            if (InputManager.Instance.GetImportLocalResourcesInputDown())
            {
                FileExplorer.OpenFileAsync("Import New Resource", FileExplorer.RESOURCE_FOLDER_KEY, true, (string[] paths) =>
                {
                    if (paths.Length >= 1 && !string.IsNullOrEmpty(paths[0]))
                    {
                        UIManager.Instance.importAssetPanel.ImportFiles(paths.ToList());
                    }
                });
            }
        }

        private void UndoRedoShortcuts()
        {
            if (InputManager.Instance.GetUndoInputDown())
            {
                SketchAPI.Undo();
            }
            else if (InputManager.Instance.GetRedoInputDown())
            {
                SketchAPI.Redo();
            }
        }
    }
}

