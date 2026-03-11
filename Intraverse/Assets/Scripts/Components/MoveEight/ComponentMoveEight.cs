using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

[AssetPath("Components/Misc.")]
[ComponentLabel("Move Eight")]
public class ComponentMoveEight : AbstractComponent, IMultiEditable
{
    private GameObject obj;
    private MoveEight moveEight;
    private float velocity = 0.5f;

    public ComponentMoveEight()
    {

    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentMoveEight();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentMoveEight component)
        {
            component.velocity = velocity;
        }
    }


    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    public override void Init()
    {
        base.Init();
    }

    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return true;
    }

    public override void OnValueChange()
    {
        Transaction transaction = TransactionHelper.Create(false);

        transaction.AddIfNotNull(collection.AddPositionDelta(this, obj.transform.localPosition));

        TransactionHelper.Dispatch(transaction);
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

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (obj != null) Object.Destroy(obj);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        if (collection is Listable)
        {
            obj = (GameObject)Object.Instantiate(Resources.Load("Components/" + GetType().ToString()), (collection as Listable).transform);

            moveEight = obj.GetComponent<MoveEight>();
            moveEight.component = this;
            moveEight.velocity = velocity;
        }

        ((AbstractAsset)collection).LockPosition(this, new Vector3(1, 0, 1));
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        if (message is InformationMoveEightMessage)
        {
            velocity = ((InformationMoveEightMessage)message).velocity;
            moveEight.velocity = velocity;

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetVelocityMoveEightMessage)
        {
            velocity = ((SetVelocityMoveEightMessage)message).velocity;
            moveEight.velocity = velocity;

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationMoveEightMessage { velocity = this.velocity };
    }
}

public class SetVelocityMoveEightMessage : AbstractComponentMessage
{
    public float velocity;
}

public class InformationMoveEightMessage : AbstractComponentMessage
{
    public float velocity;
}