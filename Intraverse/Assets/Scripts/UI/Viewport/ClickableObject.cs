using DigitalTwinMaker.UI;
using DigitalTwinMaker.Scene;
using Dreamtime.inputs;
using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class ClickableObject : MonoBehaviour
    {
        public AssetGraphPanel panel;

        private static ClickableObject currentObject;
        public static ClickableObject CurrentObject
        {
            get => currentObject;
            set
            {
                if (value != currentObject)
                {
                    currentObject?.UnPreviewHighlight();
                    currentObject = value;
                    currentObject?.PreviewHightlight();
                }
            }
        }

        public AbstractAsset abstractAsset;
        private void Awake()
        {
            abstractAsset = GetComponent<AbstractAsset>();
        }

        private void PreviewHightlight()
        {
            if (!panel.isSelected && UIManager.Instance.IsMouseHoveringViewport && !GizmoManager.Instance.isGizmoCurrentlyUsed)
            {
                panel.PreviewHighlight();
            }
        }

        private void UnPreviewHighlight()
        {
            if (!panel.isSelected)
            {
                panel.UnPreviewHighlight();
            }
        }

        public void OnClickDown()
        {
            if (!UIManager.Instance.IsMouseHoveringViewport || GizmoManager.Instance.isGizmoCurrentlyUsed || GizmoManager.Instance.currentAxisHovered != null
                || ComponentGizmo.Instance.isGizmoCurrentlyUsed || ComponentGizmo.Instance.currentAxisHovered != null)
                return;

            if (abstractAsset != null)
            {
                if (!abstractAsset.IsClickableWhenHidden()) return;
            }

            if (InputManager.Instance.GetControl())
            {
                if (panel.isSelected)
                    panel.UnSelect();
                else
                    panel.Select(true);
            }
            else
            {
                if (SketchAPI.CurrentItemsSelected.Count >= 1)
                {
                    foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected.ToArray())
                        obj.UnSelect();
                }
                panel.Select(true);
            }
        }
    }
}

