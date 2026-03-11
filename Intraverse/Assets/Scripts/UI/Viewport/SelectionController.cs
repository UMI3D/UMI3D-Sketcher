using DigitalTwinMaker.UI;
using Dreamtime.inputs;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class SelectionController : MonoBehaviour
    {
        #region Fields

        /// <summary>
        /// All object in these layers can be selected.
        /// </summary>
        [SerializeField]
        private LayerMask selectionMask;

        /// <summary>
        /// Default layer (must be only one layer) where objects are instanciated.
        /// </summary>
        [SerializeField]
        private LayerMask defaultObjectMask;

        /// <summary>
        /// Layer (must be one layer) to add a selection outline on a object.
        /// </summary>
        [SerializeField]
        private LayerMask selectionOutlineMask;

        /// <summary>
        /// Layer (must be one layer) to add an hover outline on a object.
        /// </summary>
        [SerializeField]
        private LayerMask hoverOutlineMask;

        /// <summary>
        /// All object in these layers can be selected.
        /// </summary>
        public static LayerMask SelectionMask;

        /// <summary>
        /// Default layer (must be only one layer) where objects are instanciated.
        /// </summary>
        public static int DefaultObjectMask;

        /// <summary>
        /// Layer (must be one layer) to add a selection outline on a object.
        /// </summary>
        public static int SelectionOutlineMask;

        /// <summary>
        /// Layer (must be one layer) to add an hover outline on a object.
        /// </summary>
        public static int HoverOutlineMask;

        #endregion

        #region Methods

        private void Awake()
        {
            SelectionMask = selectionMask;
            DefaultObjectMask = (int)Mathf.Log(defaultObjectMask.value, 2);
            SelectionOutlineMask = (int)Mathf.Log(selectionOutlineMask.value, 2);
            HoverOutlineMask = (int)Mathf.Log(hoverOutlineMask.value, 2);
        }

        //Selection preview
        private AssetGraphPanel startingSelection;
        private readonly List<AssetGraphPanel> currentPreselection = new List<AssetGraphPanel>();
        public static bool isPreselectionCurrentlyPerformed = false;

        /// <summary>
        /// Each frame check if it needs to set up the preselection system.
        /// </summary>
        private void LateUpdate()
        {
            if (SketchAPI.CurrentItemsSelected.Count == 1)
            {
                if (InputManager.Instance.GetAltDown())
                {
                    startingSelection = SketchAPI.CurrentItemsSelected[0];
                    currentPreselection.Add(startingSelection);
                    isPreselectionCurrentlyPerformed = true;
                }
                else if (InputManager.Instance.GetAlt())
                {
                    Preselect();
                }
                else if (InputManager.Instance.GetAltUp() && isPreselectionCurrentlyPerformed)
                {
                    startingSelection = null;
                    currentPreselection[currentPreselection.Count - 1].UnPreviewHighlight(true);
                    currentPreselection.Clear();
                    isPreselectionCurrentlyPerformed = false;
                }
                else
                {
                    isPreselectionCurrentlyPerformed = false;
                }
            }


            if (UIManager.Instance.IsMouseHoveringViewport)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    ManageLeftMouseClick();
                }
                else if (Input.GetMouseButtonUp(1))
                {
                    ManageRightMouseClick();
                }
                ManagePreviewHighlight();
            }
            else
            {
                ClickableObject.CurrentObject = null;
            }
        }

        public void ManagePreviewHighlight()
        {
            Ray ray = UIManager.Instance.cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectionMask))
            {
                ClickableObject clickable = hit.collider.GetComponent<ClickableObject>();
                if (clickable != null)
                {
                    ClickableObject.CurrentObject = clickable;
                }
            }
            else if (!UIManager.Instance.IsMenuOpen)
            {
                ClickableObject.CurrentObject = null;
            }
        }

        /// <summary>
        /// Select/Unselect with left click
        /// </summary>
        private void ManageLeftMouseClick()
        {
            if (isPreselectionCurrentlyPerformed)
                return;

            Ray ray = UIManager.Instance.cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectionMask))
            {
                ClickableObject clickable = hit.collider.GetComponent<ClickableObject>();
                if (clickable != null)
                {
                    clickable.OnClickDown();
                }
            }
            else if (!UIManager.Instance.IsMenuOpen)
            {
                SketchAPI.UnSelectAll();
                SketchAPI.UnSelectAllAssetsExplorerItems();
            }
        }

        /// <summary>
        /// Opens the contextual menu if allowed.
        /// </summary>
        private void ManageRightMouseClick()
        {
            if (CameraMovement.Instance.SouldOpenContextualMenu())
            {
                Ray ray = UIManager.Instance.cam.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectionMask))
                {
                    ClickableObject clickable = hit.transform.GetComponent<ClickableObject>();
                    if (clickable != null)
                    {
                        ContextualMenu.Instance.OpenMenu(false, clickable.panel);
                    }
                }
                else
                {
                    ContextualMenu.Instance.OpenMenu(false);
                }
            }
        }

        /// <summary>
        /// Methods wich enables a pre selection system. When an objet is selected in the scene Alt + scroll wheel up extends the selection to its parent.
        /// If the selection was already extended, users can reduce it with Alt + scroll wheel down
        /// </summary>
        private void Preselect()
        {
            if (!UIManager.Instance.IsMouseHoveringViewport)
                return;

            if (Input.mouseScrollDelta.y >= 1)
            {
                AssetGraphPanel lastEltSelected = currentPreselection[currentPreselection.Count - 1];

                if (lastEltSelected.GetParent() == null)
                    return;
                if (lastEltSelected.GetParent().type == GraphPanelType.Scene)
                    return;

                AssetGraphPanel currentParentPreselected = lastEltSelected.GetParent();
                currentParentPreselected.PreviewHighlight(false);

                currentPreselection.Add(currentParentPreselected);
            }
            else if (Input.mouseScrollDelta.y <= -1)
            {
                if (currentPreselection.Count > 0)
                {
                    if (currentPreselection[currentPreselection.Count - 1] != startingSelection)
                    {
                        AssetGraphPanel eltToRemove = currentPreselection[currentPreselection.Count - 1];
                        eltToRemove.UnPreviewHighlight();
                        currentPreselection.Remove(eltToRemove);
                    }
                }
            }

            //Confirm selection
            if (Input.GetMouseButtonDown(0) && isPreselectionCurrentlyPerformed)
            {
                AssetGraphPanel newEltToSelect = currentPreselection[currentPreselection.Count - 1];

                startingSelection = null;
                foreach (AssetGraphPanel elt in currentPreselection)
                {
                    elt.UnPreviewHighlight();
                }

                SketchAPI.UnSelectAll();

                newEltToSelect.Select();

                currentPreselection.Clear();
                StartCoroutine(ResetPreselection());
            }
        }

        private IEnumerator ResetPreselection()
        {
            yield return null;
            isPreselectionCurrentlyPerformed = false;
        }
    }

    #endregion
}
