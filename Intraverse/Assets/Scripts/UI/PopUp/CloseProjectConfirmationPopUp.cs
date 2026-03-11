using DigitalTwinMaker.UI;
using System;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class CloseProjectConfirmationPopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label labelLocalPopUp;
        private Label labelFactoryPopUp;

        private Action onValidate;

        public CloseProjectConfirmationPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            label1PopUp = popUp.Q<Label>("label1CloseProjectConfirmation");
            labelLocalPopUp = popUp.Q<Label>("labelLocalCloseProjectConfirmation");
            labelFactoryPopUp = popUp.Q<Label>("labelFactoryCloseProjectConfirmation");

            popUp.Q<Button>("closeProjectConfirmationValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("closeProjectConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeCloseProjectConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(Action onValidate)
        {
            this.onValidate = onValidate;

            if (SketchAPI.IsFactory())
            {
                labelLocalPopUp.style.display = DisplayStyle.None;
                labelFactoryPopUp.style.display = DisplayStyle.Flex;
            }
            else
            {
                labelLocalPopUp.style.display = DisplayStyle.Flex;
                labelFactoryPopUp.style.display = DisplayStyle.None;
            }

            base.OpenPopUp();

            popUp.BringToFront();
        }

        public override void OpenPopUp()
        {

        }

        public override void ValidatePopUp()
        {
            onValidate?.Invoke();
            onValidate = null;

            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
        }
    }
}