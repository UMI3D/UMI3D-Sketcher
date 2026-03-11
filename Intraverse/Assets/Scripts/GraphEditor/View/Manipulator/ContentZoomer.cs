using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.Manipulator
{
    public class ContentZoomer : UnityEngine.UIElements.Manipulator
    {
        public float MinScale { get; set; } = 0.03f;
        public float MaxScale { get; set; } = 5f;
        public float Zoom { get; set; } = 1f;

        public float ZoomSpeed { get; set; } = 4f;

        private VisualElement container;

        public void SetContainer(VisualElement container)
        {
            if (container == null)
                return;
            this.Zoom = container.transform.scale.x;

            this.container = container;
        }

        protected override void RegisterCallbacksOnTarget() => this.target.RegisterCallback<WheelEvent>(OnWheel);

        protected override void UnregisterCallbacksFromTarget() => this.target.UnregisterCallback<WheelEvent>(OnWheel);

        private void OnWheel(WheelEvent evt)
        {
            if (this.container == null)
                return;

            SetZoom(this.Zoom - (evt.delta.y * Time.deltaTime * this.ZoomSpeed * this.Zoom), this.target.ChangeCoordinatesTo(this.container, evt.localMousePosition));

            evt.StopPropagation();
        }

        /// <summary>
        /// Zoom
        /// </summary>
        /// <param name="zoom">Zoom value</param>
        /// <param name="zoomPosition">Zoom center (locally to container)</param>
        public void SetZoom(float zoom, Vector2 zoomCenter)
        {
            Vector3 position = this.container.transform.position;
            Vector3 scale = this.container.transform.scale;

            position += Vector3.Scale(zoomCenter, scale);

            // Apply the new zoom.
            this.Zoom = Mathf.Clamp(zoom, this.MinScale, this.MaxScale);

            scale.x = this.Zoom;
            scale.y = this.Zoom;
            scale.z = 1;

            position -= Vector3.Scale(zoomCenter, scale);

            this.container.transform.position = position;
            this.container.transform.scale = scale;
        }
    }
}