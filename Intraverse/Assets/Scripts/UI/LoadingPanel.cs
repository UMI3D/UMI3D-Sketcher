using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

public class LoadingPanel
{
    public static Color ClearColor = new Color();

    public VisualElement root;
    private VisualElement background;

    private Label label;
    private VisualElement logo;

    private string defaultLoadingLabel = "Loading..";
    private Color defaultBackgroundColor = Color.clear;

    private IVisualElementScheduledItem schedule;
    private bool isDisplayed = true;

    public LoadingPanel(VisualElement root)
    {
        this.root = root;

        BindUI();
    }

    private void BindUI()
    {
        background = root.Q<VisualElement>("loadingScreen");

        label = root.Q<Label>("label");
        logo = root.Q<VisualElement>("logo");

        SetAfterFrame();

        Hide();
    }

    async void SetAfterFrame()
    {
        logo.style.scale = new Scale(Vector3.one);
        logo.Q<VisualElement>("inverted_logo").transform.rotation = Quaternion.Euler(0, 180, 0);
        logo.RegisterCallback<TransitionEndEvent>(Anim);
        await Task.Yield();
        logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
        logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.EaseInOutSine };
        logo.style.transitionProperty = new List<StylePropertyName>() { "scale" };
    }

    async void Anim(TransitionEndEvent _)
    {
        if (isDisplayed)
        {
            if (_ is null)
            {
                await Task.Yield();
                await Task.Yield();
            }
            logo.style.scale = new Scale(new Vector3(Mathf.Sign(logo.resolvedStyle.scale.value.x) * -1, 1, 1));
        }
    }

    public void Show()
    {
        Show(defaultLoadingLabel);
    }

    public void Show(string label)
    {
        //if (!schedule.isActive)
        //    schedule.Resume();     Resume takes 2~3 seconds to really resume.

        root.style.display = DisplayStyle.Flex;
        this.label.text = label;

        isDisplayed = true;
        Anim(null);
    }

    public void Hide()
    {
        if (!isDisplayed)
            return;

        //if (schedule.isActive)
        //    schedule.Pause();     Resume takes 2~3 seconds to really resume.

        root.style.display = DisplayStyle.None;

        isDisplayed = false;
    }

    public bool IsDisplayed()
    {
        return isDisplayed;
    }

    public void SetDefaultLabel(string str)
    {
        defaultLoadingLabel = str;
    }

    public void SetDefaultBackgroundColor(Color color)
    {
        defaultBackgroundColor = color;

        background.style.backgroundColor = new StyleColor(color);
    }
}
