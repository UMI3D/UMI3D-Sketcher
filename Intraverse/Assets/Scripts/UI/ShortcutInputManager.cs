using Dreamtime.inputs;
using dtm.process.view;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Implementation.View;
using Intraverse.UI;
using System.Linq;
using UnityEngine;

namespace DigitalTwinMaker.UI
{
    /// <summary>
    /// This class handles the shortcuts except the ones used for the camera.
    /// </summary>
    public class ShortcutInputManager : MonoBehaviour
    {
        private void Update()
        {
            if (UIManager.Instance.IsLoadingScreenDisplayed())
            {
                if (UIManager.Instance.CanCancelLoading && InputManager.Instance.GetEscapeDown())
                    SketchAPI.CancelLoading();

                return;
            }

            // Pop up

            PopupShortcuts();

            if (ProcessEditorWindow.Instance.IsWindowDisplayed)
            {
                ProcessEditorWindowShortcuts();
            }

            if ((GraphEditor.view as IntraverseGraphWindow).IsOpen)
            {
                GraphWindowShortcuts();
            }

            // FROM HERE, ONLY WHEN EDITOR IS OPENED

            if (!UIManager.Instance.IsEditorOpen)
                return;

            if (UIManager.Instance.inputBeingModified.Count == 0)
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
                    UIManager.Instance.closeProjectConfirmationPopUp.OpenPopUp(() =>
                    {
                        SketchAPI.CloseProject();
                        UIManager.Instance.CloseEditor();
                    });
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

            if (InputManager.Instance.GetDuplicateInputDown() && !(IntraverseGraphWindow.Instance.IsOpen))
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
            if (UIManager.Instance.inputBeingModified.Count > 0)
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

        private void ProcessEditorWindowShortcuts()
        {
            if (InputManager.Instance.GetCopyInputDown())
            {
                ProcessEditorWindow.Instance.Copy();
            }
            else if (InputManager.Instance.GetPasteInputDown())
            {
                ProcessEditorWindow.Instance.Paste();
            }
        }

        private void GraphWindowShortcuts()
        {
            if (InputManager.Instance.GetCopyInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).Copy();
            }
            else if (InputManager.Instance.GetPasteInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).Paste();
            }
            else if (InputManager.Instance.GetDuplicateInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).Duplicate();
            }
            else if (InputManager.Instance.GetExtractSubGraphInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).ExtractSubGraph();
            }
            else if (InputManager.Instance.GetDeleteInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).Delete();
            }
            else if (InputManager.Instance.GetSelectAllInputDown())
            {
                (GraphEditor.view as IntraverseGraphWindow).SelectAll();
            }
        }
    }
}

