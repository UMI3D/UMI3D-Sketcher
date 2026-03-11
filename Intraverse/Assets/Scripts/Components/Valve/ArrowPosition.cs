using DigitalTwinMaker;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

public class ArrowPosition : MonoBehaviour
{
    private GameObject follow = null;
    private UMI3DNode node;

    // Update is called once per frame
    private void Update()
    {
        Transaction transaction = TransactionHelper.Create(false);
        transaction.AddIfNotNull(Move());
        if (transaction.Count() > 0)
            TransactionHelper.Dispatch(transaction);
    }

    private readonly List<Operation> operations = new List<Operation>();
    public List<Operation> Move()
    {
        operations.Clear();

        if (follow == null)
        {
            foreach (UMI3DLoadableEntity node in gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                operations.Add(node.GetDeleteEntity());

            Destroy(gameObject);
        }
        else
        {
            transform.position = follow.transform.position;
            transform.rotation = Quaternion.identity;

            if (node != null)
            {
                operations.Add(node.objectPosition.SetValue(transform.localPosition));
                operations.Add(node.objectRotation.SetValue(transform.localRotation));
            }
            else
                Console.Log("Forgot the UMI3DNode in the Arrow prefab for ValveComponent. Contact a " + Application.productName + " Administrator.", LOG_SEVERITY.Medium, true);
        }

        return operations;
    }

    public void Follow(GameObject go)
    {
        follow = go;

        node = GetComponent<UMI3DNode>();
    }
}
