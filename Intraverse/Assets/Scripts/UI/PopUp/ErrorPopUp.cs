using DigitalTwinMaker.UI;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ErrorPopUp : AbstractPopUp
{
    private Label errorMessageLabel;
    private Label errorMessage;

    public ErrorPopUp(VisualElement popUp) : base(popUp)
    {
        BindUI();
    }

    private void BindUI()
    {
        this.popUp.Q<Button>("closeErrorPopUp").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        this.popUp.Q<Button>("closeBtnErrorPopUp").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        this.popUp.Q<Button>("copyErrorBtn").clickable.clicked += () =>
        {
            GUIUtility.systemCopyBuffer = this.errorMessage.text;
        };

        this.errorMessageLabel = this.popUp.Q<Label>("errorMessageLabel");
        this.errorMessage = this.popUp.Q<Label>("errorMessage");
    }

    public override void ValidatePopUp()
    {
        ClosePopUp();
    }

    public void Open(string errorMessageLabel, string errorMessage)
    {
        this.errorMessageLabel.text = errorMessageLabel;
        this.errorMessage.text = errorMessage;

        UIManager.StartCoroutine(CenterPopUpNextFrame());
    }

    private IEnumerator CenterPopUpNextFrame()
    {
        yield return null;

        OpenPopUp();

        this.popUp.BringToFront();
    }
}
