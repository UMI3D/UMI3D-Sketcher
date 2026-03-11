using B83.Win32;
using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;
using UnityEngine.UI;

[HiddenComponent(true, false)]
[ComponentLabel("Text")]
public class ComponentText : AbstractComponent, IMultiEditable
{
    private readonly UIText uiText = null;

    private string text = string.Empty;

    public ComponentText(UIText text)
    {
        this.uiText = text;
        this.text = this.uiText.Text.GetValue();
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        Console.Log("Clone() shouldn't be called for the Text Component.", LOG_SEVERITY.High);
        return new ComponentText(uiText);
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

    public override void OnCollectionHide()
    {
        base.OnCollectionHide();

        if (uiText != null)
        {
            uiText.GetComponent<Text>().enabled = false;
            uiText.enabled = false;
        }
    }

    public override void OnCollectionShow()
    {
        base.OnCollectionShow();

        if (uiText != null)
        {
            uiText.GetComponent<Text>().enabled = true;
            uiText.enabled = true;
        }
    }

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

    private void ResetText()
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(SetText(this.text, null));
        TransactionHelper.Dispatch(transaction);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (uiText != null) Object.Destroy(uiText);

        PlayAPI.onUMI3DStopped.RemoveListener(ResetText);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        PlayAPI.onUMI3DStopped.AddListener(ResetText);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        Transaction transaction = TransactionHelper.Create(true);

        if (message is InformationTextMessage)
        {
            var msg = message as InformationTextMessage;

            this.text = msg.text;
            transaction.AddIfNotNull(SetText(msg.text, null));

            uiText.GetComponent<Text>().fontSize = msg.fontSize * 10;
            transaction.AddIfNotNull(uiText.FontSize.SetValue(msg.fontSize * 10));

            uiText.GetComponent<RectTransform>().sizeDelta = new Vector2(msg.width * 10, msg.height * 10);
            transaction.AddIfNotNull(uiText.SizeDelta.SetValue(new Vector2(msg.width * 10, msg.height * 10)));

            uiText.GetComponent<Text>().color = msg.fontColor;
            transaction.AddIfNotNull(uiText.TextColor.SetValue(msg.fontColor));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetTextTextMessage)
        {
            var msg = message as SetTextTextMessage;

            if (SetValueAndNotifyIfChanged(ref this.text, msg.text))
            {
                transaction.AddIfNotNull(SetText(msg.text, null));
            }
        }
        else if (message is SetFontSizeTextMessage)
        {
            var msg = message as SetFontSizeTextMessage;

            uiText.GetComponent<Text>().fontSize = msg.fontSize * 10;
            transaction.AddIfNotNull(uiText.FontSize.SetValue(msg.fontSize * 10));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetWidthTextMessage)
        {
            var msg = message as SetWidthTextMessage;

            uiText.GetComponent<RectTransform>().sizeDelta = new Vector2(msg.width * 10, uiText.SizeDelta.GetValue().y);
            transaction.AddIfNotNull(uiText.SizeDelta.SetValue(new Vector2(msg.width * 10, uiText.SizeDelta.GetValue().y)));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetHeightTextMessage)
        {
            var msg = message as SetHeightTextMessage;

            uiText.GetComponent<RectTransform>().sizeDelta = new Vector2(uiText.SizeDelta.GetValue().x, msg.height * 10);
            transaction.AddIfNotNull(uiText.SizeDelta.SetValue(new Vector2(uiText.SizeDelta.GetValue().x, msg.height * 10)));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetFontColorTextMessage)
        {
            var msg = message as SetFontColorTextMessage;

            Text _text = uiText.GetComponent<Text>();
            _text.color = TwinPlayer.VerifyColor(msg.fontColor, _text.color);
            transaction.AddIfNotNull(uiText.TextColor.SetValue(_text.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetFontColorRedTextMessage)
        {
            var msg = message as SetFontColorRedTextMessage;

            Text _text = uiText.GetComponent<Text>();
            _text.color = new Color(msg.red, _text.color.g, _text.color.b);
            transaction.AddIfNotNull(uiText.TextColor.SetValue(_text.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetFontColorGreenTextMessage)
        {
            var msg = message as SetFontColorGreenTextMessage;

            Text _text = uiText.GetComponent<Text>();
            _text.color = new Color(_text.color.r, msg.green, _text.color.b);
            transaction.AddIfNotNull(uiText.TextColor.SetValue(_text.color));

            PlayAPI.OnComponentModified(this);
        }
        else if (message is SetFontColorBlueTextMessage)
        {
            var msg = message as SetFontColorBlueTextMessage;

            Text _text = uiText.GetComponent<Text>();
            _text.color = new Color(_text.color.r, _text.color.g, msg.blue);
            transaction.AddIfNotNull(uiText.TextColor.SetValue(_text.color));

            PlayAPI.OnComponentModified(this);
        }
        else
            Console.Log(new MessageUnknownForComponent(message, this), false);

        TransactionHelper.Dispatch(transaction);
    }

    /// <summary>
    /// Set text without changing component data.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="users"></param>
    /// <returns></returns>
    public IEnumerable<Operation> SetText(string value, IEnumerable<UMI3DUser> users)
    {
        List<Operation> ops = new();

        if (users is null)
            uiText.GetComponent<Text>().text = value;

        if (users is null)
            ops.Add(uiText.Text.SetValue(value));
        else
        {
            foreach(UMI3DUser user in users)
            {
                ops.Add(uiText.Text.SetValue(user, value));
            }
        }

        return ops;
    }

    public override AbstractComponentMessage GetInformation()
    {
        return new InformationTextMessage
        {
            text = uiText.Text.GetValue(),
            fontSize = uiText.FontSize.GetValue() / 10,
            width = (int)uiText.SizeDelta.GetValue().x / 10,
            height = (int)uiText.SizeDelta.GetValue().y / 10,
            fontColor = uiText.TextColor.GetValue()
        };
    }
}

public class SetTextTextMessage : AbstractComponentMessage
{
    public string text;
}

public class SetFontSizeTextMessage : AbstractComponentMessage
{
    public int fontSize;
}

public class SetWidthTextMessage : AbstractComponentMessage
{
    public int width;
}

public class SetHeightTextMessage : AbstractComponentMessage
{
    public int height;
}

public class SetFontColorTextMessage : AbstractComponentMessage
{
    public SerializableColor fontColor;
}

public class SetFontColorRedTextMessage : AbstractComponentMessage
{
    public float red;
}

public class SetFontColorGreenTextMessage : AbstractComponentMessage
{
    public float green;
}

public class SetFontColorBlueTextMessage : AbstractComponentMessage
{
    public float blue;
}

public class InformationTextMessage : AbstractComponentMessage
{
    public string text;
    public int fontSize;
    public int width;
    public int height;
    public SerializableColor fontColor;
}