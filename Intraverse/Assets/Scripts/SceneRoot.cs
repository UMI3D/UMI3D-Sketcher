using UnityEngine;

public class SceneRoot : MonoBehaviour
{
    private void Awake()
    {
        DigitalTwinMaker.TwinPlayer.Instance.root = this.gameObject.transform;
    }
}
