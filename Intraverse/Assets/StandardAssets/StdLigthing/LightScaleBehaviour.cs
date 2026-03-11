using UnityEngine;

public class LightScaleBehaviour : MonoBehaviour
{
    private Vector3 targetScale;

    private void Awake()
    {
        targetScale = new Vector3(transform.localScale.x, transform.localScale.y, transform.localScale.z);

        UpdateScale();
    }

    private void LateUpdate()
    {
        if (transform.lossyScale != targetScale)
            UpdateScale();

        transform.rotation = new Quaternion();
    }

    private void UpdateScale()
    {
        Vector3 lossyScale = transform.parent.lossyScale;

        if (lossyScale.x != 0 && lossyScale.y != 0 && lossyScale.z != 0)
            transform.localScale = new Vector3(targetScale.x / lossyScale.x, targetScale.y / lossyScale.y, targetScale.z / lossyScale.z);
    }
}
