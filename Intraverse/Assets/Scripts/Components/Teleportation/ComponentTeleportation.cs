using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UI;

[HiddenComponent(true, false)]
[ComponentLabel("Teleportation")]
public class ComponentTeleportation : AbstractComponent, IMultiEditable
{
    private string name = "Teleportation";
    private Vector3 offset = Vector3.zero;

    private readonly UIText uiText;
    private readonly Transform spawnPoint;
    private readonly UMI3DNode nameTag;

    public ComponentTeleportation()
    {

    }

    public ComponentTeleportation(UIText uiText, Transform spawnPoint, UMI3DNode nameTag)
    {
        this.uiText = uiText;
        this.spawnPoint = spawnPoint;
        this.nameTag = nameTag;
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentTeleportation();
    }

    public override void _Clone(AbstractComponent cloned)
    {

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

    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

    }

    public void UpdateOffset()
    {
        this.spawnPoint.position = (this.collection as AbstractAsset).transform.TransformPoint(this.offset);
    }

    #region Setters

    public List<Operation> SetName(string s, bool updatePlayApi = true)
    {
        var operations = new List<Operation>();
        if (s != this.name)
        {
            if (s == "")
            {
                operations.Add(this.nameTag.objectActive.SetValue(false));
                this.nameTag.gameObject.SetActive(false);
            }
            else if (this.name == "")
            {
                operations.Add(this.nameTag.objectActive.SetValue(true));
                this.nameTag.gameObject.SetActive(true);
            }

            this.name = s;

            this.uiText.GetComponent<Text>().text = this.name;
            operations.Add(this.uiText.Text.SetValue(this.name));

            if (updatePlayApi)
                PlayAPI.OnComponentModified(this);
        }

        return operations;
    }

    public void SetOffsetX(float x, bool updatePlayApi = true)
    {
        if (x != this.offset.x)
        {
            this.offset.x = x;

            UpdateOffset();

            if (updatePlayApi)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetOffsetY(float y, bool updatePlayApi = true)
    {
        if (y != this.offset.y)
        {
            this.offset.y = y;

            UpdateOffset();

            if (updatePlayApi)
                PlayAPI.OnComponentModified(this);
        }
    }

    public void SetOffsetZ(float z, bool updatePlayApi = true)
    {
        if (z != this.offset.z)
        {
            this.offset.z = z;

            UpdateOffset();

            if (updatePlayApi)
                PlayAPI.OnComponentModified(this);
        }
    }

    #endregion

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        switch (message)
        {
            case InformationTeleportationMessage msg:
                transaction.AddIfNotNull(SetName(msg.name, false));
                SetOffsetX(msg.offset.X, false);
                SetOffsetY(msg.offset.Y, false);
                SetOffsetZ(msg.offset.Z, false);

                PlayAPI.OnComponentModified(this);
                break;
            case SetNameTeleportationMessage msg:
                transaction.AddIfNotNull(SetName(msg.name));
                break;
            case SetOffsetXTeleportationMessage msg:
                SetOffsetX(msg.offsetX);
                break;
            case SetOffsetYTeleportationMessage msg:
                SetOffsetY(msg.offsetY);
                break;
            case SetOffsetZTeleportationMessage msg:
                SetOffsetZ(msg.offsetZ);
                break;
            default:
                Console.Log(new MessageUnknownForComponent(message, this), false);
                break;
        }

        TransactionHelper.Dispatch(transaction);
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationTeleportationMessage { name = this.name, offset = this.offset };
    }
}

public class SetNameTeleportationMessage : AbstractComponentMessage
{
    public string name;
}

public class SetOffsetXTeleportationMessage : AbstractComponentMessage
{
    public float offsetX;
}

public class SetOffsetYTeleportationMessage : AbstractComponentMessage
{
    public float offsetY;
}

public class SetOffsetZTeleportationMessage : AbstractComponentMessage
{
    public float offsetZ;
}

public class InformationTeleportationMessage : AbstractComponentMessage
{
    public string name = "Teleportation";
    public SerializableVector3 offset = Vector3.zero;
}