using UnityEngine;

public class MoveEight : MonoBehaviour
{
    public ComponentMoveEight component;
    public float velocity;

    public float angle = 0f;

    private void Update()
    {
        angle += Time.deltaTime * velocity;
        if (angle >= 4 * Mathf.PI)
            angle -= 4 * Mathf.PI;

        transform.localPosition = Vector3.zero;
        if (angle < 2 * Mathf.PI)
            transform.localPosition += Vector3.back + Vector3.forward * Mathf.Cos(angle) + Vector3.left * Mathf.Sin(angle);
        else
            transform.localPosition += Vector3.forward + Vector3.forward * Mathf.Cos(angle + Mathf.PI) - Vector3.left * Mathf.Sin(angle + Mathf.PI);

        component.OnValueChange();
    }
}
