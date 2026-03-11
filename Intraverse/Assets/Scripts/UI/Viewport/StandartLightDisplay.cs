using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class StandartLightDisplay : MonoBehaviour
    {
        public float minSize;
        public float maxSize;

        private void Update()
        {
            float size = Vector3.Distance(GizmoManager.Instance.cam.transform.position, this.transform.position);
            size = Mathf.Clamp(size, this.minSize, this.maxSize);
            this.transform.localScale = new Vector3(size, size, size);
        }
    }
}

