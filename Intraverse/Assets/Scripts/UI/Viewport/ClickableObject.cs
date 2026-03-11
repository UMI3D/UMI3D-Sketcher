using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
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
            this.abstractAsset = GetComponent<AbstractAsset>();
        }

        private void PreviewHightlight()
        {
            if (!this.panel.isSelected && UIManager.Instance.IsMouseHoveringViewport && !GizmoManager.Instance.isGizmoCurrentlyUsed)
            {
                this.panel.PreviewHighlight();
            }
        }

        private void UnPreviewHighlight()
        {
            if (!this.panel.isSelected)
            {
                this.panel.UnPreviewHighlight();
            }
        }

        public void OnClickDown()
        {
            if (!UIManager.Instance.IsMouseHoveringViewport || GizmoManager.Instance.isGizmoCurrentlyUsed || GizmoManager.Instance.currentAxisHovered != null
                || ComponentGizmo.Instance.isGizmoCurrentlyUsed || ComponentGizmo.Instance.currentAxisHovered != null)
                return;

            if (this.abstractAsset != null)
            {
                if (!this.abstractAsset.IsClickableWhenHidden()) return;
            }

            if (InputManager.Instance.GetControl())
            {
                if (this.panel.isSelected)
                    this.panel.UnSelect();
                else
                    this.panel.Select(true);
            }
            else
            {
                if (SketchAPI.CurrentItemsSelected.Count >= 1)
                {
                    foreach (AssetGraphPanel obj in SketchAPI.CurrentItemsSelected.ToArray())
                        obj.UnSelect();
                }

                this.panel.Select(true);
            }
        }
    }
}

