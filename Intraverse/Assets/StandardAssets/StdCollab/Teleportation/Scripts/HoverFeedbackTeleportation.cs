using umi3d.edk;
using UnityEngine;


public class HoverFeedbackTeleportation : MonoBehaviour
{
    public UMI3DModel model;

    private void Start()
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(model.objectMaterialsOverrided.SetValue(false));

        TransactionHelper.Dispatch(transaction);
    }

    public void OnHoverEnter(UMI3DUser user, string boneType, string toolId, string interactionId)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(model.objectMaterialsOverrided.SetValue(user, true));

        TransactionHelper.Dispatch(transaction);
    }

    public void OnHoverExit(UMI3DUser user, string boneType, string toolId, string interactionId)
    {
        Transaction transaction = TransactionHelper.Create(true);

        transaction.AddIfNotNull(model.objectMaterialsOverrided.SetValue(user, false));

        TransactionHelper.Dispatch(transaction);
    }
}
