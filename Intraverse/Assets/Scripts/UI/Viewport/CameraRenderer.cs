using DigitalTwinMaker.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Viewport
{
    /// <summary>
    /// This class makes cameras render only what could be seen in the viewport
    /// </summary>
    public class CameraRenderer : MonoBehaviour
    {
        public List<Camera> cameras;

        [SerializeField]
        [Tooltip("To prevent some visual artefacts, make cameras render a bit more than only the viewport rect. In pixels.")]
        private int borderMargin;
        private VisualElement viewport;
        private VisualElement inspector;

        private void Start()
        {
            VisualElement root = UIManager.Instance.document.rootVisualElement;

            this.viewport = root.Q<VisualElement>("previewViewport");
            this.inspector = root.Q<VisualElement>("inspector");

            Debug.Assert(this.viewport != null);
            Debug.Assert(this.inspector != null);

            Debug.Assert(this.cameras.Count >= 1);

            this.viewport.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (UIManager.Instance.IsEditorOpen)
                {
                    ChangeCamerasRect();
                }
            });

            this.inspector.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (UIManager.Instance.IsEditorOpen)
                {
                    ChangeCamerasRect();
                }
            });
        }

        /// <summary>
        ///  /// <summary>
        /// Changes all cameras' rects to fit the viewport size and position.
        /// </summary>
        /// </summary>
        private void ChangeCamerasRect()
        {
            foreach (Camera cam in this.cameras)
                ChangeCameraRect(cam);
        }

        /// <summary>
        /// Changes cam's rect to fit the viewport size and position.
        /// </summary>
        /// <param name="cam"></param>
        private void ChangeCameraRect(Camera cam)
        {
            Rect rootWorldBound = UIManager.Instance.document.rootVisualElement.worldBound;
            float screenWidth = rootWorldBound.width;
            float screenHeight = rootWorldBound.height;

            float xPos = (this.viewport.worldBound.x - this.borderMargin) / ((float)screenWidth);
            float yPos = (((screenHeight) - (this.inspector.worldBound.y + this.inspector.worldBound.height) - this.borderMargin) / (float)(screenHeight));
            float width = ((float)(this.viewport.worldBound.width + 2 * this.borderMargin) / (float)(screenWidth));
            float height = (((float)this.inspector.worldBound.height + 2 * this.borderMargin) / (float)(screenHeight));

            if (width > height)
            {
                float previousHeight = height;
                height = width;
                yPos -= (height - previousHeight) / 2;
            }

            else if (height > width)
            {
                float previousWidth = width;
                width = height;
                xPos -= (width - previousWidth) / 2;
            }

            if (!float.IsNaN(xPos) && !float.IsNaN(yPos) && !float.IsNaN(width) && !float.IsNaN(height) &&
                isBoolRange(xPos, 0, 1) && isBoolRange(yPos, 0, 1) && isBoolRange(width, 0, 1) && isBoolRange(height, 0, 1))
                cam.rect = new Rect(xPos, yPos, width, height);
        }

        /// <summary>
        /// Returns true if value is in the range [0, 100];
        /// </summary>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        private bool isBoolRange(float value, float min, float max)
        {
            return (value >= min && value <= max);
        }
    }
}