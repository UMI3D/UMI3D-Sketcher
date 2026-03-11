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
        public const string DEFAULT_DRAG_AND_DROP_HOVER_CLASS = "element-drag-and-drop--hovered";

        #region Fields

        private bool isOverlapping = false;

        private readonly List<DragType> types;
        private static readonly Dictionary<VisualElement, DropManipulator> elementsToManipulators = new();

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

            elementsToManipulators.Add(this.target, this);

            if (this.target.name == "foldoutAsset" || this.target.name == "reorganizationBorderAsset")
                return;

            this.target.RegisterCallback<DetachFromPanelEvent>(e =>
            {
                if (this.target == null) return;

                if (elementsToManipulators.ContainsKey(this.target))
                    elementsToManipulators.Remove(this.target);
            });

            this.target.RegisterCallback<AttachToPanelEvent>(e =>
            {
                if (this.target == null) return;

                if (!elementsToManipulators.ContainsKey(this.target))
                    elementsToManipulators.Add(this.target, this);
            });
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
            if (this.onlyAvailableInVRProject && SketchAPI.currentProjectType != ProjectType.VR)
                return;

            CheckIfOverlap();

            if (this.isOverlapping)
            {
                DragAndDropRuntime.ElementHovered = this.target;

                this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);

                if ((this.target.name == "previewViewport") && DragAndDropRuntime.currentDragTypes.Contains(DragType.LoadModelInViewPort))
                {
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                }
                else if ((this.target.name == "foldoutAsset") && (this.target.userData != DragAndDropRuntime.currentObjectDragged))
                {
                    if (DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                        this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                }
                else if ((this.target.name == "foldout" || this.target.name == "hierarchy-tool-item") && (this.target.userData != DragAndDropRuntime.currentObjectDragged))
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                else if (this.target.name == "reorganizationBorder" && !DragAndDropRuntime.currentDragTypes.Contains(DragType.AddComponent))
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                else if (this.target.name == "reorganizationBorderAsset" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                else if (this.target.name == "itemLeft" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
                else if (this.target.name == "assetsExplorer" && DragAndDropRuntime.currentDragTypes.Contains(DragType.AssetsLibraryReorganization))
                    this.target.AddToClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
            }
            else
            {
                if (DragAndDropRuntime.ElementHovered == this.target)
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

            if (this.onlyAvailableInVRProject && SketchAPI.currentProjectType != ProjectType.VR)
                return;

            if (DragAndDropRuntime.ElementHovered != this.target)
                return;

            CheckIfOverlap();

            if (this.isOverlapping)
            {
                DragAndDropRuntime.DragSuccess(this.target, this.types);
            }
        }

        /// <summary>
        /// Check if the current element and the element dropped are overlapping. 
        /// </summary>
        private void CheckIfOverlap()
        {
            this.isOverlapping = false;

            var l1 = new Vector2(this.target.worldBound.x, this.target.worldBound.y); //Top left corner of drop zone
            var r1 = new Vector2(this.target.worldBound.x + this.target.worldBound.width, this.target.worldBound.y + this.target.worldBound.height); //bottom right corner of drop zone

            l1 /= ScreenScaler.WindowScale;
            r1 /= ScreenScaler.WindowScale;

            if (float.IsNaN(r1.x))
                return;

            if ((l1.x < Input.mousePosition.x) && (Input.mousePosition.x < r1.x)
                && (l1.y < (Screen.height - Input.mousePosition.y)) && (r1.y > (Screen.height - Input.mousePosition.y)))
            {
                this.isOverlapping = true;
            }
        }

        private void ResetCSSClass()
        {
            if (this.target == null)
                return;

            this.target.RemoveFromClassList(DEFAULT_DRAG_AND_DROP_HOVER_CLASS);
        }

        #endregion
    }
}