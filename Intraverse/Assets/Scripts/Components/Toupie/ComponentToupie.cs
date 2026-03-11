using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections;
using System.Collections.Generic;
using umi3d.common;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Toupie")]
public class ComponentToupie : AbstractComponent, IMultiEditable
{
    #region Fields

    /// <summary>
    /// Rotation speed (degrees/s)
    /// </summary>
    private float velocity = 100f;

    /// <summary>
    /// Rotation axis (local space)
    /// </summary>
    private Vector3 axe = Vector3.up;

    private UMI3DNodeAnimation animationNode;

    private float animationStep = 1 / 30f;

    private Coroutine animationCoroutine;

    #endregion

    #region Methods

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        this.animationNode = (collection as AbstractAsset).gameObject.AddComponent<UMI3DNodeAnimation>();
        this.animationNode.objectLooping.SetValue(true);
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(this.animationNode.GetLoadEntity());
        TransactionHelper.Dispatch(transaction);

        PlayAPI.onUMI3DLaunched.AddListener(OnServerStart);
        PlayAPI.onUMI3DStopped.AddListener(OnServerStop);
        UMI3DCollaborationServer.Instance.OnUserActive.AddListener(StartAnimation);

        UpdateAnimation();
    }

    /// <summary>
    /// Starts animation when server is launched.
    /// </summary>
    private void OnServerStart()
    {
        AbstractAsset asset = this.collection as AbstractAsset;
        this.animationCoroutine = asset.StartCoroutine(AnimationCoroutine());
    }

    /// <summary>
    /// Stops animation when server stops.
    /// </summary>
    private void OnServerStop()
    {
        AbstractAsset asset = this.collection as AbstractAsset;
        asset.StopCoroutine(this.animationCoroutine);
        asset.object3D.objectRotation.SetValue(Quaternion.Euler(asset.Rotation));

        this.animationNode.objectPlaying.SetValue(false);
        this.animationNode.objectStartTime.SetValue(0);

        this.animationCoroutine = null;
    }

    /// <summary>
    /// Starts animation for <paramref name="user"/> synchronized with others.
    /// </summary>
    /// <param name="user"></param>
    private void StartAnimation(UMI3DUser user)
    {
        if (!this.Enabled)
            return;

        Transaction transaction = new() { reliable = true };
        float startTime = UMI3DCollaborationServer.ForgeServer.GetNetWorker().Time.Timestep - (this.currentProgress * 1000f);
        transaction.AddIfNotNull(this.animationNode.objectStartTime.SetValue(user, (ulong)startTime));
        transaction.AddIfNotNull(this.animationNode.objectPlaying.SetValue(user, true));
        transaction.Dispatch();
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        OnServerStop();

        transaction.AddIfNotNull(this.animationNode.GetDeleteEntity());
        Object.Destroy(this.animationNode);

        PlayAPI.onUMI3DLaunched.RemoveListener(OnServerStart);
        PlayAPI.onUMI3DStopped.RemoveListener(OnServerStop);
        UMI3DCollaborationServer.Instance.OnUserActive.RemoveListener(StartAnimation);
    }

    float currentProgress = 0;
    /// <summary>
    /// Coroutine which performs the animation.
    /// </summary>
    /// <returns></returns>
    private IEnumerator AnimationCoroutine()
    {
        UMI3DAbstractNode node = (this.collection as AbstractAsset).object3D;

        this.currentProgress = 0f;

        var wait = new WaitForFixedUpdate();
        List<UMI3DNodeAnimation.OperationChain> chain = this.animationNode.ObjectAnimationChain.GetValue();
        int currentOp = 0;

        while (true)
        {
            if (this.currentProgress >= chain[currentOp].progress)
            {
                Quaternion rot = ((Vector4Dto)(chain[currentOp].Operation as SetEntityProperty).value).Quaternion();
                node.objectRotation.SetValue(rot);

                if (currentOp == chain.Count - 1)
                {
                    this.currentProgress = 0f;
                    currentOp = 0;

                    yield return wait;
                }
                else
                    currentOp++;
            }

            yield return wait;
            this.currentProgress += Time.fixedDeltaTime;
        }
    }

    private void UpdateAnimation()
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(UpdateAnimationNode());
        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Updates <see cref="animationNode"/> with parameters.
    /// </summary>
    private List<Operation> UpdateAnimationNode()
    {
        UMI3DAbstractNode node = (this.collection as AbstractAsset).object3D;

        List<Operation> ops = new();

        float lenght = (this.velocity != 0) ? 360 / this.velocity : 0;

        ops.Add(this.animationNode.ObjectDuration.SetValue(lenght));

        var chain = new List<UMI3DNodeAnimation.OperationChain>();
        float nbOp = lenght / this.animationStep;
        float progress = 0;

        Quaternion startRot = node.objectRotation.GetValue();

        for (int i = 0; i < nbOp; i++)
        {
            var operation = new SetEntityProperty()
            {
                users = null,
                entityId = node.Id(),
                property = UMI3DPropertyKeys.Rotation,
                value = ToUMI3DSerializable.ToSerializableVector4(startRot * Quaternion.Euler(this.axe.normalized * (progress / lenght) * 360), null)
            };

            chain.Add(
                new UMI3DNodeAnimation.OperationChain()
                {
                    Operation = operation,
                    progress = progress
                });
            progress += this.animationStep;
        }

        ops.Add(this.animationNode.ObjectAnimationChain.SetValue(chain));

        return ops;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationToupieMessage info)
        {
            SetVelocity(info.velocity, false);
            SetAxe(info.axe, false);
        }
        else if (message is SetVelocityToupieMessage setVelocity)
        {
            SetVelocity(setVelocity.velocity, true);
        }
        else if (message is SetAxeToupieMessage setAxe)
        {
            SetAxe(setAxe.axe, true);
        }
        else if (message is SetAxeXToupieMessage setAxeX)
        {
            SetAxeX(setAxeX.axeX, true);
        }
        else if (message is SetAxeYToupieMessage setAxeY)
        {
            SetAxeY(setAxeY.axeY, true);
        }
        else if (message is SetAxeZToupieMessage setAxeZ)
        {
            SetAxeZ(setAxeZ.axeZ, true);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        return new InformationToupieMessage { velocity = this.velocity, axe = this.axe };
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnDisable()
    {
        base.OnDisable();

        if (UMI3DCollaborationServer.Instance.isRunning)
        {
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(this.animationNode.objectPlaying.Sync());
            transaction.AddIfNotNull(this.animationNode.objectPlaying.SetValue(false));
            TransactionHelper.Dispatch(transaction);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void OnEnable()
    {
        base.OnEnable();

        if (UMI3DCollaborationServer.Instance.isRunning)
        {
            Transaction transaction = TransactionHelper.Create(true);
            transaction.AddIfNotNull(this.animationNode.objectPlaying.Sync());
            transaction.AddIfNotNull(this.animationNode.objectPlaying.SetValue(true));
            TransactionHelper.Dispatch(transaction);
        }
    }

    #region Setter

    public void SetVelocity(float vel, bool updatePlayAPI)
    {
        if (this.velocity != vel)
        {
            this.velocity = vel;

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);

            UpdateAnimation();
        }
    }

    public void SetAxe(Vector3 axe, bool updatePlayAPI)
    {
        if (this.axe != axe)
        {
            this.axe = axe;
            ((AbstractAsset)this.collection).LockRotation(this, axe);

            UpdateAnimation();

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetAxeX(float x, bool updatePlayAPI)
    {
        if (this.axe.x != x)
        {
            this.axe.x = x;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            UpdateAnimation();

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetAxeY(float y, bool updatePlayAPI)
    {
        if (this.axe.y != y)
        {
            this.axe.y = y;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            UpdateAnimation();

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetAxeZ(float z, bool updatePlayAPI)
    {
        if (this.axe.z != z)
        {
            this.axe.z = z;
            ((AbstractAsset)this.collection).LockRotation(this, this.axe);

            UpdateAnimation();

            if (updatePlayAPI)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    #region Useless for this component

    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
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

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentToupie();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentToupie component)
        {
            component.axe = new Vector3(this.axe.x, this.axe.y, this.axe.z);
            component.velocity = this.velocity;
        }
    }

    #endregion

    #endregion
}

public class SetVelocityToupieMessage : AbstractComponentMessage
{
    public float velocity;
}

public class SetAxeToupieMessage : AbstractComponentMessage
{
    public Gfi.Utils.Json.SerializableVector3 axe = Vector3.zero;
}

public class SetAxeXToupieMessage : AbstractComponentMessage
{
    public float axeX;
}

public class SetAxeYToupieMessage : AbstractComponentMessage
{
    public float axeY;
}

public class SetAxeZToupieMessage : AbstractComponentMessage
{
    public float axeZ;
}

public class InformationToupieMessage : AbstractComponentMessage
{
    public float velocity;
    public Gfi.Utils.Json.SerializableVector3 axe = Vector3.zero;
}
