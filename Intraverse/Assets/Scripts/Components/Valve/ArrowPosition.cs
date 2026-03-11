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

    private readonly List<Operation> operations = new();
    public List<Operation> Move()
    {
        this.operations.Clear();

        if (this.follow == null)
        {
            foreach (UMI3DLoadableEntity node in this.gameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                this.operations.Add(node.GetDeleteEntity());

            Destroy(this.gameObject);
        }
        else
        {
            this.transform.position = this.follow.transform.position;
            this.transform.rotation = Quaternion.identity;

            if (this.node != null)
            {
                this.operations.Add(this.node.objectPosition.SetValue(this.transform.localPosition));
                this.operations.Add(this.node.objectRotation.SetValue(this.transform.localRotation));
            }
            else
                Console.Log("Forgot the UMI3DNode in the Arrow prefab for ValveComponent. Contact a " + Application.productName + " Administrator.", LOG_SEVERITY.Medium, true);
        }

        return this.operations;
    }

    public void Follow(GameObject go)
    {
        this.follow = go;

        this.node = GetComponent<UMI3DNode>();
    }
}
