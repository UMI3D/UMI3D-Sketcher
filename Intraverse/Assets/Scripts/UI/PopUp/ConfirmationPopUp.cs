using DigitalTwinMaker.UI;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class ConfirmationPopUp : AbstractPopUp
    {
        private Action<bool> validationCallback;
        private readonly Label confirmationPopUpDescription;
        private readonly Button confirmationPopUpOptionA;
        private readonly Button confirmationPopUpOptionB;

        public ConfirmationPopUp(VisualElement popUp) : base(popUp)
        {
            Button closeButton = popUp.Q<Button>("closeConfirmationPopUp");
            closeButton.clickable.clicked += ClosePopUp;

            confirmationPopUpDescription = popUp.Q<Label>("confirmationPopUpDescription");
            confirmationPopUpDescription.text = "";

            confirmationPopUpOptionA = popUp.Q<Button>("confirmationPopUpOptionA");
            confirmationPopUpOptionA.text = "";
            confirmationPopUpOptionA.clickable.clicked += () =>
            {
                validationCallback(true);
                ClosePopUp();
            };

            confirmationPopUpOptionB = popUp.Q<Button>("confirmationPopUpOptionB");
            confirmationPopUpOptionB.text = "";
            confirmationPopUpOptionB.clickable.clicked += () =>
            {
                validationCallback(false);
                ClosePopUp();
            };
        }

        public void OpenAndSetPopUp(Action<bool> validationCallback, string description, string optionALabel, string optionBLabel)
        {
            this.validationCallback = validationCallback;

            confirmationPopUpDescription.text = description;
            confirmationPopUpOptionA.text = optionALabel;
            confirmationPopUpOptionB.text = optionBLabel;

            base.OpenPopUp();

            popUp.parent.BringToFront();
        }

        public override void OpenPopUp()
        {
            Debug.LogError("For this pop up, do not use ths method to open it. Use Confirmation.OpenAndSetPopUp()");
        }

        public override void ValidatePopUp()
        {
            validationCallback?.Invoke(true);
            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            validationCallback = null;
        }

    }
}