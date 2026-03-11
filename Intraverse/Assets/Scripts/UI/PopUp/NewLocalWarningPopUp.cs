using DigitalTwinMaker.Inspector;
using DigitalTwinMaker.UI;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class NewLocalWarningPopUp : AbstractPopUp
    {
        private const string doNotShowNewLocalWarningAgainKey = "doNotShowNewLocalWarningAgainKey";

        private Label label1PopUp;
        private Label label2PopUp;
        private Label label3PopUp;

        private CustomToggleField newLocalWarningDoNotShowAgain;

        private Action<ProjectType> onValidate;

        public NewLocalWarningPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.label1PopUp = this.popUp.Q<Label>("label1NewLocalWarning");
            this.label2PopUp = this.popUp.Q<Label>("label2NewLocalWarning");
            this.label3PopUp = this.popUp.Q<Label>("label3NewLocalWarning");

            this.popUp.Q<Button>("newLocalWarningValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("newLocalWarningCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeNewLocalWarningPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.newLocalWarningDoNotShowAgain = new CustomToggleField(this.popUp.Q<Toggle>("newLocalWarningDoNotShowAgain"));

            this.popUp.Q<Button>("newLocalWarningDoNotShowAgainLabel").clickable.clicked += () =>
            {
                this.newLocalWarningDoNotShowAgain.SetValue(!this.newLocalWarningDoNotShowAgain.Value);
            };
        }

        public void OpenPopUp(Action<ProjectType> onValidate)
        {
            if (PlayerPrefs.GetInt(doNotShowNewLocalWarningAgainKey, 0) == 1)
            {
                onValidate?.Invoke(ProjectType.VR);

                return;
            }

            OpenPopUp();

            this.onValidate = onValidate;
        }

        public override void ValidatePopUp()
        {
            this.onValidate?.Invoke(ProjectType.VR);
            this.onValidate = null;

            if (this.newLocalWarningDoNotShowAgain.Value)
                PlayerPrefs.SetInt(doNotShowNewLocalWarningAgainKey, 1);

            ClosePopUp();
        }
    }
}