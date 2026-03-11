using UnityEngine;
using UnityEngine.UI;

namespace DigitalTwinMaker.Viewport
{
    public class Viewport3DText : MonoBehaviour
    {
        [SerializeField] private Text text;

        [SerializeField] private float defaultSize = 0.001f;

        public void SetLabel(string label)
        {
            text.text = label;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetTextDirection(Vector3 forward, Vector3 upward)
        {
            transform.rotation = Quaternion.LookRotation(forward, upward);
        }

        public void SetSize(float size)
        {
            if (size >= 0)
            {
                transform.localScale = Vector3.one * defaultSize * size;
            }
        }
    }
}

