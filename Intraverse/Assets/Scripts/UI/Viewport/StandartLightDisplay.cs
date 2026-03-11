using UnityEngine;

namespace DigitalTwinMaker.Viewport
{
    public class StandartLightDisplay : MonoBehaviour
    {
        public float minSize;
        public float maxSize;

        private void Update()
        {
            float size = Vector3.Distance(GizmoManager.Instance.cam.transform.position, transform.position);
            size = Mathf.Clamp(size, minSize, maxSize);
            transform.localScale = new Vector3(size, size, size);
        }
    }
}


