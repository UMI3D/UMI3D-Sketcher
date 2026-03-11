using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.manipulator
{
    public class ContentZoomer : Manipulator
    {
        public float MinScale { get; set; } = 0.3f;
        public float MaxScale { get; set; } = 5f;
        public float Zoom { get; set; } = 1f;

        public float ZoomSpeed { get; set; } = 4f;

        private VisualElement container;

        public void SetContainer(VisualElement container)
        {
            if (container == null)
                return;
            Zoom = container.transform.scale.x;

            this.container = container;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<WheelEvent>(OnWheel);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<WheelEvent>(OnWheel);
        }

        private void OnWheel(WheelEvent evt)
        {
            if (container == null)
                return;

            Vector3 position = container.transform.position;
            Vector3 scale = container.transform.scale;

            Vector2 zoomCenter = target.ChangeCoordinatesTo(container, evt.localMousePosition);

            position += Vector3.Scale(zoomCenter, scale);

            // Apply the new zoom.
            Zoom = Mathf.Clamp(Zoom - evt.delta.y * Time.deltaTime * ZoomSpeed * Zoom, MinScale, MaxScale);

            scale.x = Zoom;
            scale.y = Zoom;
            scale.z = 1;

            position -= Vector3.Scale(zoomCenter, scale);

            container.transform.position = position;
            container.transform.scale = scale;

            evt.StopPropagation();
        }
    }
}