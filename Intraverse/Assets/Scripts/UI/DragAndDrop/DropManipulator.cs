using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.DragAndDrop
{
    public class DropManipulator : Manipulator
    {
        public static string DEFAULT_DRAG_AND_DROP_HOVER_CLASS = "element-drag-and-drop--hovered";

        #region Fields

        private bool isOverlapping = false;

        private readonly List<DragType> types;
        private static readonly Dictionary<VisualElement, DropManipulator> elementsToManipulators = new Dictionary<VisualElement, DropManipulator>();

        public bool onlyAvailableInVRProject = false;

        #endregion

        #region Methods

        public static void RemoveManipulator(object obj, string elementName)
        {
            VisualElement elt = elementsToManipulators.Keys.ToList().Find(e => e.userData == obj && e.name.CompareTo(elementName) == 0);
            if (elt != null)
            {
                elt.RemoveManipulator(elementsToManipulators[elt]);
                elementsToManipulators.Remove(elt);
            }
        }

        public DropManipulator(params DragType[] types)
        {
            Debug.Assert(types.Length > 0);

            this.types = types.ToList();
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void RegisterCallbacksOnTarget()
        {
            DragAndDropRuntime.OnDragStartEvent += OnDragStart;
            DragAndDropRuntime.OnDragUpdateEvent += OnDragUpdate;
            DragAndDropRuntime.OnDragExitEvent += OnDragEnd;

            elementsToManipulators.Add(target, this);

            if (target.name != "foldoutAsset" && target.name != "reorganizationBorderAsset")
            {
                target.RegisterCallback<DetachFromPanelEvent>(e =>
                {
                    if (target == null) return;
                    if (elementsToManipulators.ContainsKey(target))
                        elementsToManipulators.Remove(target);
                    target.RemoveManipulator(this);
                });
            }
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        protected override void UnregisterCallbacksFromTarget()
        {
            DragAndDropRuntime.OnDragStartEvent -= OnDragStart;
            DragAndDropRuntime.OnDragUpdateEvent -= OnDragUpdate;
            DragAndDropRuntime.OnDragExitEvent -= OnDragEnd;
        }

        private void OnDragStart(object sender, EventArgs e)
        {
            // TODO if necessary
        }

        /// <summary>
        /// Add a feedback on the dropZone when the drag and drop is performed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDragUpdate(object sender, EventArgs e)
        {
            if (onlyAvailableInVRProject && SketchAPI.currentProjectType != ProjectType.VR)
                return;

            CheckIfOverlap();

            if (isOverlapping)
            {
                DragAndDropRuntime.ElementHovered = target;

                target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);

                if ((target.name == "previewViewport") && DragAndDropRuntime.currentDragTypes.Contains(DragType.LoadModelInViewPort))
                    target.AddToClassList("droppable");
                else if ((target.name == "foldoutAsset") && (target.userData != DragAndDropRuntime.currentObjectDragged))
                {
                    if (DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                        target.AddToClassList("foldoutHovered");
                }
                else if ((target.name == "foldout" || target.name == "hierarchy-tool-item") && (target.userData != DragAndDropRuntime.currentObjectDragged))
                    target.AddToClassList("foldoutHovered");
                else if (target.name == "reorganizationBorder" && !DragAndDropRuntime.currentDragTypes.Contains(DragType.AddComponent))
                    target.AddToClassList("orangeBck");
                else if (target.name == "reorganizationBorderAsset" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    target.AddToClassList("orangeBck");
                else if (target.name == "itemLeft" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    target.AddToClassList("dragged");
                else if (target.name == "assetsExplorer" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    target.AddToClassList("droppable");
            }
            else
            {
                if (DragAndDropRuntime.ElementHovered == target)
                    DragAndDropRuntime.ElementHovered = null;

                ResetCSSClass();
            }
        }

        /// <summary>
        /// Called  when any element with DragManipulator is dropped on this object
        /// </summary>
        /// <param name="sender">A visual element wich represents the mouse</param>
        /// <param name="e"></param>
        private void OnDragEnd(object sender, EventArgs e)
        {
            ResetCSSClass();

            if (onlyAvailableInVRProject && SketchAPI.currentProjectType != ProjectType.VR)
                return;

            if (DragAndDropRuntime.ElementHovered != target)
                return;

            CheckIfOverlap();

            if (isOverlapping)
            {
                target.RemoveFromClassList("droppable");
                DragAndDropRuntime.DragSuccess(target, types);
            }
        }

        /// <summary>
        /// Check if the current element and the element dropped are overlapping. 
        /// </summary>
        private void CheckIfOverlap()
        {
            isOverlapping = false;

            var l1 = new Vector2(target.worldBound.x, target.worldBound.y); //Top left corner of drop zone
            var r1 = new Vector2(target.worldBound.x + target.worldBound.width, target.worldBound.y + target.worldBound.height); //bottom right corner of drop zone

            l1 /= ScreenScaler.WindowScale;
            r1 /= ScreenScaler.WindowScale;

            if (float.IsNaN(r1.x))
                return;

            if ((l1.x < Input.mousePosition.x) && (Input.mousePosition.x < r1.x)
                && (l1.y < (Screen.height - Input.mousePosition.y)) && (r1.y > (Screen.height - Input.mousePosition.y)))
            {
                isOverlapping = true;
            }
        }

        private void ResetCSSClass()
        {
            if (target == null)
                return;

            target.RemoveFromClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
            target.RemoveFromClassList("droppable");
            target.RemoveFromClassList("foldoutHovered");
            target.RemoveFromClassList("orangeBck");
            target.RemoveFromClassList("dragged");
        }

        #endregion
    }
}