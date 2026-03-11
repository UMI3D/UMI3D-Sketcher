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

            this.confirmationPopUpDescription = popUp.Q<Label>("confirmationPopUpDescription");
            this.confirmationPopUpDescription.text = "";

            this.confirmationPopUpOptionA = popUp.Q<Button>("confirmationPopUpOptionA");
            this.confirmationPopUpOptionA.text = "";
            this.confirmationPopUpOptionA.clickable.clicked += () =>
            {
                this.validationCallback(true);
                ClosePopUp();
            };

            this.confirmationPopUpOptionB = popUp.Q<Button>("confirmationPopUpOptionB");
            this.confirmationPopUpOptionB.text = "";
            this.confirmationPopUpOptionB.clickable.clicked += () =>
            {
                this.validationCallback(false);
                ClosePopUp();
            };
        }

        public void OpenAndSetPopUp(Action<bool> validationCallback, string description, string optionALabel, string optionBLabel)
        {
            this.validationCallback = validationCallback;

            this.confirmationPopUpDescription.text = description;
            this.confirmationPopUpOptionA.text = optionALabel;
            this.confirmationPopUpOptionB.text = optionBLabel;

            base.OpenPopUp();

            this.popUp.parent.BringToFront();
        }

        public override void OpenPopUp()
        {
            Debug.LogError("For this pop up, do not use ths method to open it. Use Confirmation.OpenAndSetPopUp()");
        }

        public override void ValidatePopUp()
        {
            this.validationCallback?.Invoke(true);
            ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            this.validationCallback = null;
        }
    }
}