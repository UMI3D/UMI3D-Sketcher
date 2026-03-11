using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.DragAndDrop
{
    public enum DragType
    {
        LoadModelInViewPort,
        LoadModelInHierarchy,
        HierarchyReorganization,
        AddComponent,
        AddThing,
        AssetsLibraryReorganization,
        AddComponentInInspector,
        ToolboxesMakerHierarchyReoganization,
        ToolboxesMakerAddTool,
        ToolboxesMakerSetTool,
        DragAssetInput,
        AddGraph
    }

    /// <summary>
    /// Static class which provides a DragAndDropSystems for UIToolKit.
    /// To use it :
    /// - Add DragManipulator to VisualElements you want to be able to drag.
    /// - Add DropManipulator to VisualElements you want to be able to receive draggable element.
    /// Warning : when a drag and drop is done, the intersection between DragManipulator.types and DropManipulator.types must has a lenght of 1.
    /// </summary>
    public static class DragAndDropRuntime
    {
        #region Fields

        /// Elements dragged
        private static VisualElement mouse;
        public static object currentObjectDragged;
        public static VisualElement currentVisualEltDragged;

        /// Events called by VisualElements with DragManipulator
        public static event EventHandler OnDragStartEvent;
        public static event EventHandler OnDragUpdateEvent;
        public static event EventHandler OnDragExitEvent;

        /// Events called by VisualElements with DropManipulator
        public delegate void OnDragSuccessEventDelegate(VisualElement dropZone, object droppedObject, DragType type);
        public static event OnDragSuccessEventDelegate OnDragSuccessEvent;

        public static List<DragType> currentDragTypes;

        public static bool IsReallyDragging { get; set; } = false;

        private static VisualElement elementHovered;
        public static VisualElement ElementHovered
        {
            get => elementHovered;
            set
            {
                if (value == null)
                    elementHovered = value;
                else
                {
                    if (value.name != "scene")
                    {
                        elementHovered = value;
                    }
                    else if (elementHovered == null && value.name == "scene")
                        elementHovered = value;
                }
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepares drag and drop system for a new drag.
        /// </summary>
        /// <param name="mouseElement"></param>
        public static void PrepareDrag(VisualElement mouseElement)
        {
            mouse = mouseElement;

            IsReallyDragging = false;
        }

        /// <summary>
        /// Starts a new drag and drop.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="currentElementDragged"></param>
        /// <param name="types"></param>
        public static void StartDrag(VisualElement element, object currentElementDragged, List<DragType> types)
        {
            currentVisualEltDragged = element;
            currentObjectDragged = currentElementDragged;

            if (currentVisualEltDragged.name == "itemLeft")
                currentVisualEltDragged.AddToClassList("dragged");

            currentDragTypes = types;

            OnDragStartEvent?.Invoke(mouse, EventArgs.Empty);
        }

        /// <summary>
        /// Updates current drag and drop.
        /// </summary>
        public static void UpdateDrag()
        {
            OnDragUpdateEvent?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Stops current drag and drop.
        /// </summary>
        public static void StopDrag()
        {
            currentVisualEltDragged.RemoveFromClassList("dragged");

            try
            {
                if (IsReallyDragging)
                    OnDragExitEvent?.Invoke(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                SketchAPI.Log("Error while stopping drag and drop", LOG_SEVERITY.High);
                UnityEngine.Debug.LogException(ex);
            }

            IsReallyDragging = false;
        }

        /// <summary>
        /// If a drag and drop succeeded, raises an event.
        /// </summary>
        /// <param name="dropArea"></param>
        /// <param name="dropTypes"></param>
        public static void DragSuccess(VisualElement dropArea, List<DragType> dropTypes)
        {
            if (dropArea.Equals(currentVisualEltDragged))
                return;

            var typeIntersection = currentDragTypes.Intersect(dropTypes).ToList();

            if (typeIntersection.Count == 1)
            {
                DragType dragType = typeIntersection[0];
                OnDragSuccessEvent?.Invoke(dropArea, currentObjectDragged, dragType);
            }
            else if (typeIntersection.Count > 1)
            {
                // Must never happen
            }
        }

        #endregion
    }
}

