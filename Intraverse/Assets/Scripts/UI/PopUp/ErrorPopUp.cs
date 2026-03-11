using DigitalTwinMaker.UI;
using System.Collections;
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
        popUp.Q<Button>("closeErrorPopUp").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        popUp.Q<Button>("closeBtnErrorPopUp").clickable.clicked += () =>
        {
            ClosePopUp();
        };

        errorMessageLabel = popUp.Q<Label>("errorMessageLabel");
        errorMessage = popUp.Q<Label>("errorMessage");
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

        popUp.BringToFront();
    }
}
