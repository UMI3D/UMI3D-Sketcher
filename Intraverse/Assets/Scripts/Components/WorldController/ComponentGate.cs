using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
#if UNITY_REFERENCES
using Intraverse.Common.Extensions;
#endif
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

[AssetPath("Components/World")]
[ComponentLabel("Gate")]
public class ComponentGate : AbstractComponent, IMultiEditable, IGateDefinition
{
    #region Fields

    private static List<IGateDefinition> gates = new();

    private static List<Action<ComponentGate, Transaction>> beforeCallback = new();
    private static List<Action<ComponentGate, Transaction>> afterCallback = new();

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
            if (this.umi3dEvent != null)
                this.umi3dEvent.Display.name = value;
            if (this.interactable != null)
                this.interactable.Display.name = value;
        }
    }

    public string Id => this.name;
    public string Name => this.name;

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

        if (this.isAnInteraction)
            transaction.AddIfNotNull(this.interactable.objectInteractions.Remove(this.umi3dEvent));

        if (this.colliderNode != null)
        {
            transaction.AddIfNotNull(this.colliderNode.GetDeleteEntity());
            UnityEngine.Object.Destroy(this.colliderNode.gameObject);
        }

        ((AbstractAsset)this.collection).DeclareInteraction(this, false, out Operation operation);

        transaction.AddIfNotNull(operation);
        transaction.AddIfNotNull(this.umi3dEvent.GetDeleteEntity());
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        gates.Add(this);

        Transaction transaction = TransactionHelper.Create(true);

        this.interactable = ((AbstractAsset)collection).DeclareInteraction(this, true, out Operation operation);
        transaction.AddIfNotNull(operation);
        this.interactable.Display.name = this.Label;

        this.umi3dEvent = ((AbstractAsset)collection).gameObject.AddComponent<UMI3DEvent>();
        this.umi3dEvent.Display.name = this.Label;
        this.umi3dEvent.onTrigger.AddListener(content => OnInteract(content.user as UMI3DCollaborationUser));
        transaction.AddIfNotNull(this.umi3dEvent.GetLoadEntity());

        if (this.isAnInteraction)
            transaction.AddIfNotNull(this.interactable.objectInteractions.Add(this.umi3dEvent));

        transaction.AddIfNotNull(this.interactable.interactionDistance.SetValue(this.interactionDistance));

        TransactionHelper.Dispatch(transaction);
    }

    #endregion

    #region Setters

    #region General

    private void SetName(string str, bool update = true)
    {
        str = str.Replace("\\", "").Replace("\"", "").Replace("\t", "").Replace("\n", "").Replace("\"", "");
        if (this.name != str)
        {
            this.name = str;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetLabel(string str, bool update = true)
    {
        str = str.Replace("\\", "").Replace("\"", "").Replace("\t", "").Replace("\n", "").Replace("\"", "");
        if (this.Label != str)
        {
            this.Label = str;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    #region Spawn Point

    private void SetSpawnPointRadius(float f, bool update = true)
    {
        if (this.spawnPointRadius != f)
        {
            this.spawnPointRadius = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetX(float f, bool update = true)
    {
        if (this.spawnPointOffset.x != f)
        {
            this.spawnPointOffset.x = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetY(float f, bool update = true)
    {
        if (this.spawnPointOffset.y != f)
        {
            this.spawnPointOffset.y = f;

            if (update)
                PlayAPI.OnComponentModified(this);
        }
    }

    private void SetSpawnPointOffsetZ(float f, bool update = true)
    {
        if (this.spawnPointOffset.z != f)
        {
            this.spawnPointOffset.z = f;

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

        if (this.isAnInteraction != b)
        {
            this.isAnInteraction = b;

            if (this.isAnInteraction)
                operation = this.interactable.objectInteractions.Add(this.umi3dEvent);
            else
                operation = this.interactable.objectInteractions.Remove(this.umi3dEvent);

            if (update)
                PlayAPI.OnComponentModified(this);
        }

        return operation;
    }

    private Operation SetInteractionDistance(float f, bool update = true)
    {
        Operation operation = null;

        if (this.interactionDistance != f)
        {
            this.interactionDistance = f;

            operation = this.interactable.interactionDistance.SetValue(this.interactionDistance);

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

        if (this.isCylinderCollider != b)
        {
            this.isCylinderCollider = b;
            if (this.isCylinderCollider)
                this.isBoxCollider = false;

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

        if (this.cylinderColliderOffset.x != f)
        {
            this.cylinderColliderOffset.x = f;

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

        if (this.cylinderColliderOffset.y != f)
        {
            this.cylinderColliderOffset.y = f;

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

        if (this.cylinderColliderOffset.z != f)
        {
            this.cylinderColliderOffset.z = f;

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

        if (this.cylinderColliderRadius != f)
        {
            this.cylinderColliderRadius = f;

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

        if (this.cylinderColliderHeight != f)
        {
            this.cylinderColliderHeight = f;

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

        if (this.isBoxCollider != b)
        {
            this.isBoxCollider = b;
            if (this.isBoxCollider)
                this.isCylinderCollider = false;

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

        if (this.boxColliderOffset.x != f)
        {
            this.boxColliderOffset.x = f;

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

        if (this.boxColliderOffset.y != f)
        {
            this.boxColliderOffset.y = f;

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

        if (this.boxColliderOffset.z != f)
        {
            this.boxColliderOffset.z = f;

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

        if (this.boxColliderWidth != f)
        {
            this.boxColliderWidth = f;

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

        if (this.boxColliderHeight != f)
        {
            this.boxColliderHeight = f;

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

        if (this.boxColliderDepth != f)
        {
            this.boxColliderDepth = f;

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

        if (this.boxColliderAngle != f)
        {
            this.boxColliderAngle = f;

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
            name = this.name,
            label = this.Label,

            spawnPointOffset = this.spawnPointOffset,
            spawnPointRadius = this.spawnPointRadius,
            spawnOrientation = this.spawnOrientation,

            isAnInteraction = this.isAnInteraction,
            interactionDistance = this.interactionDistance,

            isCylinderCollider = this.isCylinderCollider,
            cylinderColliderOffset = this.cylinderColliderOffset,
            cylinderColliderRadius = this.cylinderColliderRadius,
            cylinderColliderHeight = this.cylinderColliderHeight,

            isBoxCollider = this.isBoxCollider,
            boxColliderOffset = this.boxColliderOffset,
            boxColliderWidth = this.boxColliderWidth,
            boxColliderHeight = this.boxColliderHeight,
            boxColliderDepth = this.boxColliderDepth,
            boxColliderAngle = this.boxColliderAngle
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
            gateId = this.name,
            metaData = System.Text.Encoding.UTF8.GetBytes(this.name)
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
        List<IGateDefinition> gates = ComponentGate.gates;

        if (gates.Count == 0)
        {
            gates.Add(new DefaultGateDefinition());
        }

        JSONObject jsonObject = new(JSONObject.Type.ARRAY);
        HashSet<string> uniqueGateNames = new();

        foreach (IGateDefinition gate in gates)
        {
            if (!uniqueGateNames.Contains(gate.Id))
            {
                uniqueGateNames.Add(gate.Id);

                JSONObject obj = new();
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

        Vector3 spawnPoint =
#if UNITY_REFERENCES
                (this.collection as Listable).transform.TransformPointUnscaled(new Vector3(this.spawnPointOffset.x, this.spawnPointOffset.y, this.spawnPointOffset.z));
#else
                new();
#endif

        if (this.spawnPointRadius == 0f)
            return spawnPoint;

        float angle = UnityEngine.Random.Range(0, 2f * Mathf.PI);
        float dis = Mathf.Sqrt(UnityEngine.Random.Range(0f, 1f)) * this.spawnPointRadius;

        return spawnPoint + Vector3.right * Mathf.Cos(angle) * dis + Vector3.forward * Mathf.Sin(angle) * dis;
    }

    public float GetSpawnPointOrientation()
    {
        return this.spawnOrientation;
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
        List<Operation> lst = new();
        GameObject go = null;

        bool hasTransformBeenModifiedWithoutOperation = false;

        if (this.colliderNode == null && (this.isBoxCollider || this.isCylinderCollider))
        {
            go = new GameObject("collider");
            go.transform.SetParent(((AbstractAsset)this.collection).transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            this.colliderNode = go.AddComponent<UMI3DNode>();
        }
        else if (this.colliderNode != null && !this.isBoxCollider && !this.isCylinderCollider)
        {
            if (this.boxCollider != null)
                lst.Add(this.boxCollider.GetDeleteEntity());

            if (this.cylinderCollider != null)
                lst.Add(this.cylinderCollider.GetDeleteEntity());

            lst.Add(this.colliderNode.GetDeleteEntity());

            UnityEngine.Object.Destroy(this.colliderNode.gameObject);

            this.colliderNode = null;
            this.boxCollider = null;
            this.cylinderCollider = null;

            return lst;
        }

        if (this.isBoxCollider)
        {
            if (this.boxCollider == null)
            {
                this.boxCollider = this.colliderNode.gameObject.AddComponent<Box>();
                this.boxCollider.onUserEnter.AddListener(OnInteract);
                this.boxCollider.extendFromBottom = false;
                this.boxCollider.size.SetValue(new Vector3(this.boxColliderWidth, this.boxColliderHeight, this.boxColliderDepth));

                lst.Add(this.boxCollider.GetLoadEntity());
            }
            else
                lst.Add(this.boxCollider.size.SetValue(new Vector3(this.boxColliderWidth, this.boxColliderHeight, this.boxColliderDepth)));

            if (go == null)
            {
                this.colliderNode.transform.localPosition = this.boxColliderOffset;
                this.colliderNode.transform.localRotation = Quaternion.Euler(0, this.boxColliderAngle, 0);
                this.colliderNode.transform.localScale = Vector3.one;
                hasTransformBeenModifiedWithoutOperation = true;
            }
            else
            {
                lst.Add(this.colliderNode.objectPosition.SetValue(this.boxColliderOffset));
                lst.Add(this.colliderNode.objectRotation.SetValue(Quaternion.Euler(0, this.boxColliderAngle, 0)));
                lst.Add(this.colliderNode.objectScale.SetValue(Vector3.one));
            }
        }
        else if (this.boxCollider != null)
        {
            lst.Add(this.boxCollider.GetDeleteEntity());
            UnityEngine.Object.Destroy(this.boxCollider);
            this.boxCollider = null;
        }

        if (this.isCylinderCollider)
        {
            if (this.cylinderCollider == null)
            {
                this.cylinderCollider = this.colliderNode.gameObject.AddComponent<Cylinder>();
                this.cylinderCollider.onUserEnter.AddListener(OnInteract);
                this.cylinderCollider.height.SetValue(this.cylinderColliderHeight);
                this.cylinderCollider.radius.SetValue(this.cylinderColliderRadius);

                lst.Add(this.cylinderCollider.GetLoadEntity());
            }
            else
            {
                lst.Add(this.cylinderCollider.height.SetValue(this.cylinderColliderHeight));
                lst.Add(this.cylinderCollider.radius.SetValue(this.cylinderColliderRadius));
            }

            if (go == null)
            {
                this.colliderNode.transform.localPosition = this.cylinderColliderOffset + Vector3.down * this.cylinderColliderHeight / 2f;
                this.colliderNode.transform.localRotation = Quaternion.identity;
                this.colliderNode.transform.localScale = Vector3.one;

                hasTransformBeenModifiedWithoutOperation = true;
            }
            else
            {
                lst.Add(this.colliderNode.objectPosition.SetValue(this.cylinderColliderOffset + Vector3.down * this.cylinderColliderHeight / 2f));
                lst.Add(this.colliderNode.objectRotation.SetValue(Quaternion.identity));
                lst.Add(this.colliderNode.objectScale.SetValue(Vector3.one));
            }
        }
        else if (this.cylinderCollider != null)
        {
            lst.Add(this.cylinderCollider.GetDeleteEntity());
            UnityEngine.Object.Destroy(this.cylinderCollider);
            this.cylinderCollider = null;
        }

        if (go != null)
            lst.Add(this.colliderNode.GetLoadEntity());
        else if (hasTransformBeenModifiedWithoutOperation)
        {
            lst.Add(this.colliderNode.objectPosition.SetValue(this.colliderNode.transform.localPosition));
            lst.Add(this.colliderNode.objectRotation.SetValue(this.colliderNode.transform.localRotation));
            lst.Add(this.colliderNode.objectScale.SetValue(this.colliderNode.transform.localScale));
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