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
            label1PopUp = popUp.Q<Label>("label1NewLocalWarning");
            label2PopUp = popUp.Q<Label>("label2NewLocalWarning");
            label3PopUp = popUp.Q<Label>("label3NewLocalWarning");

            popUp.Q<Button>("newLocalWarningValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("newLocalWarningCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeNewLocalWarningPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            newLocalWarningDoNotShowAgain = new CustomToggleField(popUp.Q<Toggle>("newLocalWarningDoNotShowAgain"));

            popUp.Q<Button>("newLocalWarningDoNotShowAgainLabel").clickable.clicked += () =>
            {
                newLocalWarningDoNotShowAgain.SetValue(!newLocalWarningDoNotShowAgain.Value);
            };
        }

        public void OpenPopUp(Action<ProjectType> onValidate)
        {
            if (PlayerPrefs.GetInt(doNotShowNewLocalWarningAgainKey, 0) == 1)
            {
                UIManager.Instance.selectProjectTypePopUp.OpenPopUp(onValidate);

                return;
            }

            OpenPopUp();

            this.onValidate = onValidate;
        }

        public override void ValidatePopUp()
        {
            UIManager.Instance.selectProjectTypePopUp.OpenPopUp(onValidate);
            onValidate = null;

            if (newLocalWarningDoNotShowAgain.Value)
                PlayerPrefs.SetInt(doNotShowNewLocalWarningAgainKey, 1);

            ClosePopUp();
        }
    }
}