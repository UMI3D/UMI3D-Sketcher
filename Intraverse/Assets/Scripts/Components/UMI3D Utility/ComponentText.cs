using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using Intraverse.Back.Component;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

[HiddenComponent(true, false)]
[ComponentLabel("Text"), ComponentGizmo(nameof(ComponentTextGizmo))]
public class ComponentText : AbstractGenericComponent, IMultiEditable
{
    #region Const 

    private const string TEXT_PROPERTIES_SECTION = "Text properties";

    private const string BACKGOUND_PROPERTIES_SECTION = "Background properties";

    public const int BACKGROUND_MARGIN = 10;

    public const int DEFAULT_SIZE = 100;

    public const int DEFAULT_FONT_SIZE = 10;

    public const string DEFAULT_TEXT = "Text";

    public static readonly Color defaultFontColor = Color.white;

    public static readonly Color defaultColor = new(0.2f, 0.2f, 0.2f, 1f);

    public const TextAnchor DEFAULT_TEXT_ALIGNMENT = TextAnchor.MiddleCenter;

    public const FontStyle DEFAULT_TEXT_STYLE = FontStyle.Normal;

    public const int RATIO = 10;

    #endregion

    #region Fields

    private readonly IUMI3DServer server;

    internal UIText Umi3dText { get; } = null;

    internal Text UiText { get; } = null;

    internal RectTransform TextRect { get; } = null;

    internal UIImage Umi3dBackground { get; } = null;

    internal RectTransform BackgroundRect { get; } = null;

    internal Image BackgroundImage { get; } = null;

    #endregion

    #region Component Properties

    private string text;

    public string Text
    {
        get => this.text;

        set
        {
            this.text = this.UiText.text = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(SetText(value, null));
            this.server.DispatchTransaction(transaction);
        }
    }

    private int fontSize;

    [PropertyLabel("Size"), PropertySection(TEXT_PROPERTIES_SECTION)]
    public int FontSize
    {
        get => this.fontSize;

        set
        {
            this.fontSize = Mathf.Clamp(value, 0, 1000);
            this.UiText.fontSize = this.fontSize * RATIO;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.FontSize.SetValue(this.fontSize * RATIO));
            this.server.DispatchTransaction(transaction);
        }
    }

    private bool bestFit = false;

    [PropertyLabel("Resize for best fit"), PropertySection(TEXT_PROPERTIES_SECTION)]
    public bool BestFit
    {
        get => this.bestFit;

        set
        {
            this.bestFit = value;
            this.UiText.resizeTextForBestFit = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.ResizeTextForBestFit.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    private int minFontSize = 3, maxFontSize = 25;

    [PropertyLabel("Min font size"), PropertySection(TEXT_PROPERTIES_SECTION), DisplayOnCondition(nameof(BestFit))]
    public int MinFontSize
    {
        get => this.minFontSize;

        set
        {
            this.minFontSize = Mathf.Clamp(value, 0, int.MaxValue);
            this.UiText.resizeTextMinSize = this.minFontSize * RATIO;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.ResizeTextMinSize.SetValue(this.minFontSize * RATIO));
            this.server.DispatchTransaction(transaction);
        }
    }

    [PropertyLabel("Max font size"), PropertySection(TEXT_PROPERTIES_SECTION), DisplayOnCondition(nameof(BestFit))]
    public int MaxFontSize
    {
        get => this.maxFontSize;

        set
        {
            this.maxFontSize = Mathf.Clamp(value, 0, int.MaxValue);
            this.UiText.resizeTextMaxSize = this.maxFontSize * RATIO;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.ResizeTextMaxSize.SetValue(this.maxFontSize * RATIO));
            this.server.DispatchTransaction(transaction);
        }
    }

    private Color fontColor;

    [PropertyLabel("Color"), PropertySection(TEXT_PROPERTIES_SECTION)]
    public Color FontColor
    {
        get => this.fontColor;

        set
        {
            this.fontColor = value;
            this.UiText.color = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.TextColor.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    private TextAnchor alignment;

    [PropertySection(TEXT_PROPERTIES_SECTION)]
    public TextAnchor Alignment
    {
        get => this.alignment;

        set
        {
            this.alignment = value;
            this.UiText.alignment = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.Alignment.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    private FontStyle style;

    [PropertySection(TEXT_PROPERTIES_SECTION)]
    public FontStyle Style
    {
        get => this.style;

        set
        {
            this.style = value;
            this.UiText.fontStyle = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.FontStyle.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    private int width, height;

    public int Width
    {
        get => this.width;

        set
        {
            this.width = Mathf.Clamp(value, 0, int.MaxValue);
            this.TextRect.sizeDelta = new Vector2(this.Width, this.Height) * RATIO;
            this.BackgroundRect.sizeDelta = new Vector2(this.Width + 2 * BACKGROUND_MARGIN, this.Height + 2 * BACKGROUND_MARGIN) * RATIO;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.SizeDelta.SetValue(this.TextRect.sizeDelta));
            transaction.AddIfNotNull(this.Umi3dBackground.SizeDelta.SetValue(this.BackgroundRect.sizeDelta));
            this.server.DispatchTransaction(transaction);
        }
    }

    public int Height
    {
        get => this.height;

        set
        {
            this.height = Mathf.Clamp(value, 0, int.MaxValue);
            this.TextRect.sizeDelta = new Vector2(this.Width, this.Height) * RATIO;
            this.BackgroundRect.sizeDelta = new Vector2(this.Width + 2 * BACKGROUND_MARGIN, this.Height + 2 * BACKGROUND_MARGIN) * RATIO;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dText.SizeDelta.SetValue(this.TextRect.sizeDelta));
            transaction.AddIfNotNull(this.Umi3dBackground.SizeDelta.SetValue(this.BackgroundRect.sizeDelta));
            this.server.DispatchTransaction(transaction);
        }
    }

    private bool useBackground = false;

    [PropertyLabel("Use background")]
    public bool UseBackground
    {
        get => this.useBackground;

        set
        {
            this.useBackground = value;
            this.BackgroundImage.enabled = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dBackground.objectActive.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    private Color backgroundColor;

    [PropertyLabel("Color"), DisplayOnCondition(nameof(UseBackground))]
    public Color BackgroundColor
    {
        get => this.backgroundColor;

        set
        {
            this.backgroundColor = value;
            this.BackgroundImage.color = value;

            Transaction transaction = new() { reliable = true };
            transaction.AddIfNotNull(this.Umi3dBackground.Color.SetValue(value));
            this.server.DispatchTransaction(transaction);
        }
    }

    #endregion

    public ComponentText(UIText text, UIImage image, IUMI3DServer umi3dServer, IIntraverseLogger logger) : base(logger)
    {
        this.server = umi3dServer;

        this.Umi3dText = text;
        Assert.IsNotNull(this.Umi3dText);
        this.UiText = text.GetComponent<Text>();
        Assert.IsNotNull(this.UiText);
        this.TextRect = text.GetComponent<RectTransform>();
        Assert.IsNotNull(this.TextRect);

        this.Umi3dBackground = image;
        Assert.IsNotNull(this.Umi3dBackground);
        this.BackgroundImage = this.Umi3dBackground.GetComponent<Image>();
        Assert.IsNotNull(this.BackgroundImage);
        this.BackgroundRect = this.Umi3dBackground.GetComponent<RectTransform>();
        Assert.IsNotNull(this.BackgroundRect);

        this.FontSize = DEFAULT_FONT_SIZE;
        this.Text = DEFAULT_TEXT;
        this.FontColor = defaultFontColor;
        this.BestFit = false;
        this.UseBackground = false;
        this.Width = this.Height = DEFAULT_SIZE;
        this.Alignment = DEFAULT_TEXT_ALIGNMENT;
        this.Style = DEFAULT_TEXT_STYLE;

        this.BackgroundColor = defaultColor;
    }

    public override void OnCollectionHide()
    {
        base.OnCollectionHide();

        if (this.Umi3dText != null)
        {
            this.Umi3dText.GetComponent<Text>().enabled = false;
            this.Umi3dText.enabled = false;
        }
    }

    public override void OnCollectionShow()
    {
        base.OnCollectionShow();

        if (this.Umi3dText != null)
        {
            this.Umi3dText.GetComponent<Text>().enabled = true;
            this.Umi3dText.enabled = true;
        }
    }

    private void ResetText()
    {
        Transaction transaction = TransactionHelper.Create(true);
        transaction.AddIfNotNull(SetText(this.Text, null));
        this.server.DispatchTransaction(transaction);
    }

    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        if (this.Umi3dText != null) Object.Destroy(this.Umi3dText);

        PlayAPI.onUMI3DStopped.RemoveListener(ResetText);
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        PlayAPI.onUMI3DStopped.AddListener(ResetText);
    }

    public override void ReceiveMessage(AbstractComponentMessage message)
    {
        base.ReceiveMessage(message);

        // old save compatibility
        if (message is InformationTextMessage msg)
        {
            this.Text = msg.text;
            this.FontSize = msg.fontSize;
            this.Width = msg.width;
            this.Height = msg.height;
            this.FontColor = msg.fontColor;

            PlayAPI.OnComponentModified(this);
        }
    }

    /// <summary>
    /// Set text without changing component data.
    /// if user is null, the text is sync.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="users"></param>
    /// <returns></returns>
    public IEnumerable<Operation> SetText(string value, IEnumerable<UMI3DUser> users)
    {
        List<Operation> ops = new();

        if (users is null)
            this.Umi3dText.GetComponent<Text>().text = value;

        if (users is null)
        {
            ops.Add(this.Umi3dText.Text.SetValue(value));
            ops.Add(this.Umi3dText.Text.Sync());
        }
        else
        {
            foreach (UMI3DUser user in users)
            {
                ops.Add(this.Umi3dText.Text.SetValue(user, value));
            }
        }

        return ops;
    }
}

public class InformationTextMessage : AbstractComponentMessage
{
    public string text;
    public int fontSize;
    public int width;
    public int height;
    public SerializableColor fontColor;
}