using UnityEngine;

public class MoveEight : MonoBehaviour
{
    public ComponentMoveEight component;
    public float velocity;

    public float angle = 0f;

    private void Update()
    {
        this.angle += Time.deltaTime * this.velocity;
        if (this.angle >= 4 * Mathf.PI)
            this.angle -= 4 * Mathf.PI;

        this.transform.localPosition = Vector3.zero;
        if (this.angle < 2 * Mathf.PI)
            this.transform.localPosition += Vector3.back + Vector3.forward * Mathf.Cos(this.angle) + Vector3.left * Mathf.Sin(this.angle);
        else
            this.transform.localPosition += Vector3.forward + Vector3.forward * Mathf.Cos(this.angle + Mathf.PI) - Vector3.left * Mathf.Sin(this.angle + Mathf.PI);

        this.component.OnValueChange();
    }
}
