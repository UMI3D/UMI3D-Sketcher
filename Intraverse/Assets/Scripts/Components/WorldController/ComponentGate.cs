using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.common.collaboration.dto.networking;
using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using umi3d.edk.volume;
using UnityEngine;
using Intraverse.Common.Extensions;

[AssetPath("Components/World")]
[ComponentLabel("Gate")]
public class ComponentGate : AbstractComponent, IMultiEditable, IGateDefinition
{
    #region Fields

    private static List<IGateDefinition> gates = new List<IGateDefinition>();

    private static List<Action<ComponentGate, Transaction>> beforeCallback = new List<Action<ComponentGate, Transaction>>();
    private static List<Action<ComponentGate, Transaction>> afterCallback = new List<Action<ComponentGate, Transaction>>();

    private string name = "Gate";
    private string label = "Move";

    private Vector3 spawnPointOffset = Vector3.zero;
    private float spawnPointRadius = 1f;
    private float spawnOrientation = 0;

    private bool isAnInteraction = true;
    private float interactionDistance = 5f;

    private bool isCylinderCollider = false;
    private Vector3 cylinderColliderOffset = Vector3.zero;
    private float cylinderColliderRadius = 1f;
    private float cylinderColliderHeight = 1f;

    private bool isBoxCollider = false;
    private Vector3 boxColliderOffset = Vector3.zero;
    private float boxColliderWidth = 1f;
    private float boxColliderHeight = 1f;
    private float boxColliderDepth = 1f;
    private float boxColliderAngle = 0f;

    // UMI3D
    private UMI3DInteractable interactable = null;
    private UMI3DEvent umi3dEvent = null;

    private UMI3DNode colliderNode = null;
    private Cylinder cylinderCollider = null;
    private Box boxCollider = null;

    public string Label
    {
        get => this.label; set
        {
            this.label = value;
            if(umi3dEvent != null)
                umi3dEvent.Display.name = value;
            if(interactable != null)
                interactable.Display.name = value;
        }
    }

    public string Id => name;
    public string Name => name;

    #endregion

    #region Constructor & Clone

    public ComponentGate()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentGate();
    }

    #endregion

    #region Dependencies & Compatibility

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    #endregion

    #region Hide & Show

    public override void OnCollectionHide()
    {
        base.OnCollectionHide();


    }

    public override void OnCollectionShow()
    {
        base.OnCollectionShow();


    }

    #endregion

    #region Changes

    public override void OnValueChange()
    {

    }

    public override void OnDataEntryChange(DataEntry entry)
    {

    }

    public override void OnDataSourceRemovedFromParents(DataSource dataSource)
    {

    }

    public override void OnDataEntryDeleted(DataEntry entry)
    {

    }

    #endregion

    #region Setup & Clear

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        gates.Remove(this);

        if (isAnInteraction)
            transaction.AddIfNotNull(interactable.objectInteractions.Remove(umi3dEvent));

        if (colliderNode != null)
        {
            transaction.AddIfNotNull(colliderNode.GetDeleteEntity());
            UnityEngine.Object.Destroy(colliderNode.gameObject);
        }

        ((AbstractAsset)collection).DeclareInteraction(this, false, out Operation operation);

        transaction.AddIfNotNull(operation);
        transaction.AddIfNotNull(umi3dEvent.GetDeleteEntity());
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        gates.Add(this);

        Transaction transaction = TransactionHelper.Create(true);

        interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        interactable.Display.name = Label;

        umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        umi3dEvent.Display.name = Label;
        umi3dEvent.onTrigger.AddListener(content => OnInteract(content.user as UMI3DCollaborationUser));
        transaction.AddIfNotNull(umi3dEvent.GetLoadEntity());

        if (isAnInteraction)
            transaction.AddIfNotNull(interactable.objectInteractions.Add(umi3dEvent));
        
        transaction.AddIfNotNull(interactable.interactionDistance.SetValue(interactionDistance));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Setters

        #region General

    private void SetName(string str, bool update = true)
    {
        str = str.Replace("\\", "").Replace("\"", "").Replace("\t", "").Replace("\n", "").Replace("\"", "");
        if (name != str)
        {
            name = str;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetLabel(string str, bool update = true)
    {
        str = str.Replace("\\", "").Replace("\"", "").Replace("\t", "").Replace("\n", "").Replace("\"", "");
        if (Label != str)
        {
            Label = str;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    #region Spawn Point

    private void SetSpawnPointRadius(float f, bool update = true)
    {
        if (spawnPointRadius != f)
        {
            spawnPointRadius = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetX(float f, bool update = true)
    {
        if (spawnPointOffset.x != f)
        {
            spawnPointOffset.x = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetY(float f, bool update = true)
    {
        if (spawnPointOffset.y != f)
        {
            spawnPointOffset.y = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetZ(float f, bool update = true)
    {
        if (spawnPointOffset.z != f)
        {
            spawnPointOffset.z = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnOrientation(float spawnOrientation, bool update = true)
    {
        if (spawnOrientation != this.spawnOrientation)
        {
            this.spawnOrientation = spawnOrientation;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

        #endregion

        #region Interaction

    private Operation SetInteraction(bool b, bool update = true)
    {
        Operation operation = null;

        if (isAnInteraction != b)
        {
            isAnInteraction = b;

            if (isAnInteraction)
                operation = interactable.objectInteractions.Add(umi3dEvent);
            else
                operation = interactable.objectInteractions.Remove(umi3dEvent);

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetInteractionDistance(float f, bool update = true)
    {
        Operation operation = null;

        if (interactionDistance != f)
        {
            interactionDistance = f;

            operation = interactable.interactionDistance.SetValue(interactionDistance);

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    #endregion

        #region Cylinder Collider

    private List<Operation> SetIsCylinderCollider(bool b, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (isCylinderCollider != b)
        {
            isCylinderCollider = b;
            if (isCylinderCollider)
                isBoxCollider = false;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetCylinderColliderOffsetX(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (cylinderColliderOffset.x != f)
        {
            cylinderColliderOffset.x = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetCylinderColliderOffsetY(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (cylinderColliderOffset.y != f)
        {
            cylinderColliderOffset.y = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetCylinderColliderOffsetZ(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (cylinderColliderOffset.z != f)
        {
            cylinderColliderOffset.z = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetCylinderColliderRadius(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (cylinderColliderRadius != f)
        {
            cylinderColliderRadius = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetCylinderColliderHeight(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (cylinderColliderHeight != f)
        {
            cylinderColliderHeight = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

        #endregion

        #region Box Collider

    private List<Operation> SetIsBoxCollider(bool b, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (isBoxCollider != b)
        {
            isBoxCollider = b;
            if (isBoxCollider)
                isCylinderCollider = false;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderOffsetX(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderOffset.x != f)
        {
            boxColliderOffset.x = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderOffsetY(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderOffset.y != f)
        {
            boxColliderOffset.y = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderOffsetZ(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderOffset.z != f)
        {
            boxColliderOffset.z = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderWidth(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderWidth != f)
        {
            boxColliderWidth = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderHeight(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderHeight != f)
        {
            boxColliderHeight = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderDepth(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderDepth != f)
        {
            boxColliderDepth = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

    private List<Operation> SetBoxColliderAngle(float f, bool update = true, bool refreshCollider = true)
    {
        List<Operation> lst = null;

        if (boxColliderAngle != f)
        {
            boxColliderAngle = f;

            if (refreshCollider)
                lst = RefreshCollider();

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return lst;
    }

        #endregion

    #endregion

    #region Information & Message

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        switch (message)
        {
            case InformationGateMessage msg:
                SetName(msg.name, false);
                SetLabel(msg.label, false);

                SetSpawnPointOffsetX(msg.spawnPointOffset.X, false);
                SetSpawnPointOffsetY(msg.spawnPointOffset.Y, false);
                SetSpawnPointOffsetZ(msg.spawnPointOffset.Z, false);
                SetSpawnPointRadius(msg.spawnPointRadius, false);

                transaction.AddIfNotNull(SetInteraction(msg.isAnInteraction, false));
                transaction.AddIfNotNull(SetInteractionDistance(msg.interactionDistance, false));

                transaction.AddIfNotNull(SetIsCylinderCollider(msg.isCylinderCollider, false, false));
                transaction.AddIfNotNull(SetCylinderColliderOffsetX(msg.cylinderColliderOffset.X, false, false));
                transaction.AddIfNotNull(SetCylinderColliderOffsetY(msg.cylinderColliderOffset.Y, false, false));
                transaction.AddIfNotNull(SetCylinderColliderOffsetZ(msg.cylinderColliderOffset.Z, false, false));
                transaction.AddIfNotNull(SetCylinderColliderRadius(msg.cylinderColliderRadius, false, false));
                transaction.AddIfNotNull(SetCylinderColliderHeight(msg.cylinderColliderHeight, false, false));

                transaction.AddIfNotNull(SetIsBoxCollider(msg.isBoxCollider, false, false));
                transaction.AddIfNotNull(SetBoxColliderOffsetX(msg.boxColliderOffset.X, false, false));
                transaction.AddIfNotNull(SetBoxColliderOffsetY(msg.boxColliderOffset.Y, false, false));
                transaction.AddIfNotNull(SetBoxColliderOffsetZ(msg.boxColliderOffset.Z, false, false));
                transaction.AddIfNotNull(SetBoxColliderWidth(msg.boxColliderWidth, false, false));
                transaction.AddIfNotNull(SetBoxColliderHeight(msg.boxColliderHeight, false, false));
                transaction.AddIfNotNull(SetBoxColliderDepth(msg.boxColliderDepth, false, false));
                transaction.AddIfNotNull(SetBoxColliderAngle(msg.boxColliderAngle, false, false));

                transaction.AddIfNotNull(RefreshCollider());

                SetSpawnOrientation(msg.spawnOrientation, false);

                PlayAPI.OnComponentModified(this);
                break;
            case SetNameGateMessage msg:
                SetName(msg.name);
                break;
            case SetLabelGateMessage msg:
                SetLabel(msg.label);
                break;
            case SetSpawnPointOffsetXGateMessage msg:
                SetSpawnPointOffsetX(msg.offset);
                break;
            case SetSpawnPointOffsetYGateMessage msg:
                SetSpawnPointOffsetY(msg.offset);
                break;
            case SetSpawnPointOffsetZGateMessage msg:
                SetSpawnPointOffsetZ(msg.offset);
                break;
            case SetSpawnPointRadiusGateMessage msg:
                SetSpawnPointRadius(msg.radius);
                break;
            case SetIsAnInteractionGateMessage msg:
                transaction.AddIfNotNull(SetInteraction(msg.isAnInteraction));
                break;
            case SetInteractionDistanceGateMessage msg:
                transaction.AddIfNotNull(SetInteractionDistance(msg.interactionDistance));
                break;
            case SetIsCylinderColliderGateMessage msg:
                transaction.AddIfNotNull(SetIsCylinderCollider(msg.isCylinderCollider));
                break;
            case SetCylinderColliderOffsetXGateMessage msg:
                transaction.AddIfNotNull(SetCylinderColliderOffsetX(msg.offset));
                break;
            case SetCylinderColliderOffsetYGateMessage msg:
                transaction.AddIfNotNull(SetCylinderColliderOffsetY(msg.offset));
                break;
            case SetCylinderColliderOffsetZGateMessage msg:
                transaction.AddIfNotNull(SetCylinderColliderOffsetZ(msg.offset));
                break;
            case SetCylinderColliderRadiusGateMessage msg:
                transaction.AddIfNotNull(SetCylinderColliderRadius(msg.radius));
                break;
            case SetCylinderColliderHeightGateMessage msg:
                transaction.AddIfNotNull(SetCylinderColliderHeight(msg.height));
                break;
            case SetIsBoxColliderGateMessage msg:
                transaction.AddIfNotNull(SetIsBoxCollider(msg.isBoxCollider));
                break;
            case SetBoxColliderOffsetXGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderOffsetX(msg.offset));
                break;
            case SetBoxColliderOffsetYGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderOffsetY(msg.offset));
                break;
            case SetBoxColliderOffsetZGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderOffsetZ(msg.offset));
                break;
            case SetBoxColliderWidthGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderWidth(msg.width));
                break;
            case SetBoxColliderHeightGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderHeight(msg.height));
                break;
            case SetBoxColliderDepthGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderDepth(msg.depth));
                break;
            case SetBoxColliderAngleGateMessage msg:
                transaction.AddIfNotNull(SetBoxColliderAngle(msg.angle));
                break;
            case SetSpawnOrientationGateMessage msg:
                SetSpawnOrientation(msg.spawnOrientation);
                break;
            default:
                DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationGateMessage
        {
            name = name,
            label = Label,

            spawnPointOffset = spawnPointOffset,
            spawnPointRadius = spawnPointRadius,
            spawnOrientation = spawnOrientation,

            isAnInteraction = isAnInteraction,
            interactionDistance = interactionDistance,

            isCylinderCollider = isCylinderCollider,
            cylinderColliderOffset = cylinderColliderOffset,
            cylinderColliderRadius = cylinderColliderRadius,
            cylinderColliderHeight = cylinderColliderHeight,

            isBoxCollider = isBoxCollider,
            boxColliderOffset = boxColliderOffset,
            boxColliderWidth = boxColliderWidth,
            boxColliderHeight = boxColliderHeight,
            boxColliderDepth = boxColliderDepth,
            boxColliderAngle = boxColliderAngle
        };
    }

    #endregion

    #region Interact

    internal void OnInteract(UMI3DUser user)
    {
        if (user == null)
            return;

        var gate = new GateDto()
        {
            gateId = name,
            metaData = System.Text.Encoding.UTF8.GetBytes(name)
        };

        var redirection = new RedirectionDto()
        {
            gate = gate,
            media = new MediaDto()
            {
                name = "World Controller",
                url = TwinPlayer.Instance.worldControllerBrowserUrl
            }
        };

        Transaction transaction = TransactionHelper.Create(true);

        try
        {
            beforeCallback.ForEach(a => a(this, transaction));
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }

        transaction.AddIfNotNull(new RedirectionRequest(redirection) { users = new HashSet<UMI3DUser> { user } });

        try
        {
            afterCallback.ForEach(a => a(this, transaction));
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogException(e);
        }

        transaction.Dispatch();
    }

    #endregion

    #region Static

    public static IGateDefinition GetGate(string sketcherId)
    {
        return gates?.FirstOrDefault(g => g?.Name == sketcherId) ?? new DefaultGateDefinition();
    }

    public static string GetJsonDescription()
    {
        var gates = ComponentGate.gates;

        if (gates.Count == 0)
        {
            gates.Add(new DefaultGateDefinition());
        }

        JSONObject jsonObject = new JSONObject(JSONObject.Type.ARRAY);

        JSONObject obj = null;

        HashSet<string> uniqueGateNames = new HashSet<string>();

        foreach (var gate in gates)
        {
            if (!uniqueGateNames.Contains(gate.Id))
            {
                uniqueGateNames.Add(gate.Id);

                obj = new JSONObject();

                obj.AddField("id", gate.Id);
                obj.AddField("name", gate.Name);

                jsonObject.Add(obj);
            }
        }

        return jsonObject.ToString();
    }

    #endregion

    #region Public

    public Vector3 GetOneSpawnPoint()
    {
        Vector3 spawnPoint = (collection as Listable).transform.TransformPointUnscaled(new Vector3(spawnPointOffset.x, spawnPointOffset.y, spawnPointOffset.z));

        if (spawnPointRadius == 0f)
            return spawnPoint;

        float angle = UnityEngine.Random.Range(0, 2f * Mathf.PI);
        float dis = Mathf.Sqrt(UnityEngine.Random.Range(0f, 1f)) * spawnPointRadius;

        return spawnPoint + Vector3.right * Mathf.Cos(angle) * dis + Vector3.forward * Mathf.Sin(angle) * dis;
    }

    public float GetSpawnPointOrientation()
    {
        return spawnOrientation;
    }


    public static void AddBeforeRedirectionCallback(Action<ComponentGate, Transaction> action)
    {
        beforeCallback.Add(action);
    }

    public static void RemoveBeforeRedirectionCallback(Action<ComponentGate, Transaction> action)
    {
        beforeCallback.Remove(action);
    }

    public static void AddAfterRedirectionCallback(Action<ComponentGate, Transaction> action)
    {
        afterCallback.Add(action);
    }

    public static void RemoveAfterRedirectionCallback(Action<ComponentGate, Transaction> action)
    {
        afterCallback.Remove(action);
    }

    #endregion

    #region Private

    public List<Operation> RefreshCollider()
    {
        List<Operation> lst = new List<Operation>();
        GameObject go = null;

        bool hasTransformBeenModifiedWithoutOperation = false;

        if (colliderNode == null && (isBoxCollider || isCylinderCollider))
        {
            go = new GameObject("collider");
            go.transform.SetParent(((AbstractAsset)collection).transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            colliderNode = go.AddComponent<UMI3DNode>();
        }
        else if (colliderNode != null && !isBoxCollider && !isCylinderCollider)
        {
            if (boxCollider != null)
                lst.Add(boxCollider.GetDeleteEntity());

            if (cylinderCollider != null)
                lst.Add(cylinderCollider.GetDeleteEntity());

            lst.Add(colliderNode.GetDeleteEntity());

            UnityEngine.Object.Destroy(colliderNode.gameObject);

            colliderNode = null;
            boxCollider = null;
            cylinderCollider = null;

            return lst;
        }

        if (isBoxCollider)
        {
            if (boxCollider == null)
            {
                boxCollider = colliderNode.gameObject.AddComponent<Box>();
                boxCollider.onUserEnter.AddListener(OnInteract);
                boxCollider.extendFromBottom = false;
                boxCollider.size.SetValue(new Vector3(boxColliderWidth, boxColliderHeight, boxColliderDepth));

                lst.Add(boxCollider.GetLoadEntity());
            }
            else
                lst.Add(boxCollider.size.SetValue(new Vector3(boxColliderWidth, boxColliderHeight, boxColliderDepth)));

            if (go == null)
            {
                colliderNode.transform.localPosition = boxColliderOffset;
                colliderNode.transform.localRotation = Quaternion.Euler(0, boxColliderAngle, 0);
                colliderNode.transform.localScale = Vector3.one;
                hasTransformBeenModifiedWithoutOperation = true;
            }
            else
            {
                lst.Add(colliderNode.objectPosition.SetValue(boxColliderOffset));
                lst.Add(colliderNode.objectRotation.SetValue(Quaternion.Euler(0, boxColliderAngle, 0)));
                lst.Add(colliderNode.objectScale.SetValue(Vector3.one));
            }
        }
        else if (boxCollider != null)
        {
            lst.Add(boxCollider.GetDeleteEntity());
            UnityEngine.Object.Destroy(boxCollider);
            boxCollider = null;
        }

        if (isCylinderCollider)
        {
            if (cylinderCollider == null)
            {
                cylinderCollider = colliderNode.gameObject.AddComponent<Cylinder>();
                cylinderCollider.onUserEnter.AddListener(OnInteract);
                cylinderCollider.height.SetValue(cylinderColliderHeight);
                cylinderCollider.radius.SetValue(cylinderColliderRadius);

                lst.Add(cylinderCollider.GetLoadEntity());
            }
            else
            {
                lst.Add(cylinderCollider.height.SetValue(cylinderColliderHeight));
                lst.Add(cylinderCollider.radius.SetValue(cylinderColliderRadius));
            }

            if (go == null)
            {
                colliderNode.transform.localPosition = cylinderColliderOffset + Vector3.down * cylinderColliderHeight / 2f;
                colliderNode.transform.localRotation = Quaternion.identity;
                colliderNode.transform.localScale = Vector3.one;

                hasTransformBeenModifiedWithoutOperation = true;
            }
            else
            {
                lst.Add(colliderNode.objectPosition.SetValue(cylinderColliderOffset + Vector3.down * cylinderColliderHeight / 2f));
                lst.Add(colliderNode.objectRotation.SetValue(Quaternion.identity));
                lst.Add(colliderNode.objectScale.SetValue(Vector3.one));
            }
        }
        else if (cylinderCollider != null)
        {
            lst.Add(cylinderCollider.GetDeleteEntity());
            UnityEngine.Object.Destroy(cylinderCollider);
            cylinderCollider = null;
        }

        if (go != null)
            lst.Add(colliderNode.GetLoadEntity());
        else if (hasTransformBeenModifiedWithoutOperation)
        {
            lst.Add(colliderNode.objectPosition.SetValue(colliderNode.transform.localPosition));
            lst.Add(colliderNode.objectRotation.SetValue(colliderNode.transform.localRotation));
            lst.Add(colliderNode.objectScale.SetValue(colliderNode.transform.localScale));
        }

        return lst;
    }

    #endregion
}



public class SetNameGateMessage : AbstractComponentMessage
{
    public string name;
}

public class SetLabelGateMessage : AbstractComponentMessage
{
    public string label;
}

public class SetSpawnPointOffsetXGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetSpawnPointOffsetYGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetSpawnPointOffsetZGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetSpawnPointRadiusGateMessage : AbstractComponentMessage
{
    public float radius;
}

public class SetSpawnOrientationGateMessage : AbstractComponentMessage
{
    public float spawnOrientation = 0;
}

public class SetIsAnInteractionGateMessage : AbstractComponentMessage
{
    public bool isAnInteraction;
}

public class SetInteractionDistanceGateMessage : AbstractComponentMessage
{
    public float interactionDistance;
}

public class SetIsCylinderColliderGateMessage : AbstractComponentMessage
{
    public bool isCylinderCollider;
}

public class SetCylinderColliderOffsetXGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetCylinderColliderOffsetYGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetCylinderColliderOffsetZGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetCylinderColliderRadiusGateMessage : AbstractComponentMessage
{
    public float radius;
}

public class SetCylinderColliderHeightGateMessage : AbstractComponentMessage
{
    public float height;
}

public class SetIsBoxColliderGateMessage : AbstractComponentMessage
{
    public bool isBoxCollider;
}

public class SetBoxColliderOffsetXGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetBoxColliderOffsetYGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetBoxColliderOffsetZGateMessage : AbstractComponentMessage
{
    public float offset;
}

public class SetBoxColliderWidthGateMessage : AbstractComponentMessage
{
    public float width;
}

public class SetBoxColliderHeightGateMessage : AbstractComponentMessage
{
    public float height;
}

public class SetBoxColliderDepthGateMessage : AbstractComponentMessage
{
    public float depth;
}

public class SetBoxColliderAngleGateMessage : AbstractComponentMessage
{
    public float angle;
}



public class InformationGateMessage : AbstractComponentMessage
{
    public string name = "Gate";
    public string label = "Move";

    public Gfi.Utils.Json.SerializableVector3 spawnPointOffset = Vector3.zero;
    public float spawnPointRadius = 1f;
    public float spawnOrientation = 0;

    public bool isAnInteraction = true;
    public float interactionDistance = 5;

    public bool isCylinderCollider = false;
    public Gfi.Utils.Json.SerializableVector3 cylinderColliderOffset = Vector3.zero;
    public float cylinderColliderRadius = 1f;
    public float cylinderColliderHeight = 1f;

    public bool isBoxCollider = false;
    public Gfi.Utils.Json.SerializableVector3 boxColliderOffset = Vector3.zero;
    public float boxColliderWidth = 1f;
    public float boxColliderHeight = 1f;
    public float boxColliderDepth = 1f;
    public float boxColliderAngle = 0f;
}

public class DefaultGateDefinition : IGateDefinition
{
    public string Id => "Center Gate";

    public string Name => "Center Gate";

    public Vector3 GetOneSpawnPoint()
    {
        return Vector3.zero;
    }

    public float GetSpawnPointOrientation()
    {
        return 0;
    }
}

public interface IGateDefinition
{
    public string Id { get; }
    public string Name { get; }

    Vector3 GetOneSpawnPoint();
    float GetSpawnPointOrientation();
}