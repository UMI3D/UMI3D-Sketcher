using UnityEngine;

public class LineLook : MonoBehaviour
{
    public Transform target;

    // Update is called once per frame
    private void Update()
    {
        transform.LookAt(target);
        var globalScale = new Vector3(1, 1, Vector3.Distance(transform.position, target.position));
        transform.localScale = Vector3.one;
        transform.localScale = 0.5f * new Vector3(globalScale.x / transform.lossyScale.x, globalScale.y / transform.lossyScale.y, globalScale.z / transform.lossyScale.z);
    }
}
