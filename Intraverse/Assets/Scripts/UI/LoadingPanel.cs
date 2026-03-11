using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class LoadingPanel
{
    public static Color ClearColor = new();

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
        this.background = this.root.Q<VisualElement>("loadingScreen");

        this.label = this.root.Q<Label>("label");
        this.logo = this.root.Q<VisualElement>("logo");

        SetAfterFrame();

        Hide();
    }

    async void SetAfterFrame()
    {
        this.logo.style.scale = new Scale(Vector3.one);
        this.logo.Q<VisualElement>("inverted_logo").transform.rotation = Quaternion.Euler(0, 180, 0);
        this.logo.RegisterCallback<TransitionEndEvent>(Anim);
        await Task.Yield();
        this.logo.style.transitionDuration = new List<TimeValue>() { new(1, TimeUnit.Second) };
        this.logo.style.transitionTimingFunction = new List<EasingFunction>() { EasingMode.EaseInOutSine };
        this.logo.style.transitionProperty = new List<StylePropertyName>() { "scale" };
    }

    async void Anim(TransitionEndEvent _)
    {
        if (this.isDisplayed)
        {
            if (_ is null)
            {
                await Task.Yield();
                await Task.Yield();
            }

            this.logo.style.scale = new Scale(new Vector3(Mathf.Sign(this.logo.resolvedStyle.scale.value.x) * -1, 1, 1));
        }
    }

    public void Show()
    {
        Show(this.defaultLoadingLabel);
    }

    public void Show(string label)
    {
        //if (!schedule.isActive)
        //    schedule.Resume();     Resume takes 2~3 seconds to really resume.

        this.root.style.display = DisplayStyle.Flex;
        this.label.text = label;

        this.isDisplayed = true;
        Anim(null);
    }

    public void Hide()
    {
        if (!this.isDisplayed)
            return;

        //if (schedule.isActive)
        //    schedule.Pause();     Resume takes 2~3 seconds to really resume.

        this.root.style.display = DisplayStyle.None;

        this.isDisplayed = false;
    }

    public bool IsDisplayed()
    {
        return this.isDisplayed;
    }

    public void SetDefaultLabel(string str)
    {
        this.defaultLoadingLabel = str;
    }

    public void SetDefaultBackgroundColor(Color color)
    {
        this.defaultBackgroundColor = color;

        this.background.style.backgroundColor = new StyleColor(color);
    }
}
