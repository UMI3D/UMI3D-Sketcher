/*
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HotSteam : MonoBehaviour
{
    public ComponentHotSteam component = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HandL"))
        {
            other.GetComponent<HandHandler>()?.handler.GetBurnt(true, (component.glovesEquipped != null) ? component.glovesEquipped.Name : "");
        }
        else if (other.CompareTag("HandR"))
        {
            other.GetComponent<HandHandler>()?.handler.GetBurnt(false, (component.glovesEquipped != null) ? component.glovesEquipped.Name : "");
        }
    }
}
*/