using DigitalTwinMaker.UI;
using System;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class SelectProjectTypePopUp : AbstractPopUp
    {
        private Button closePopUp;
        private Button validatePopUp;

        private ProjectTypeInput projectTypeInput;

        private Action<ProjectType> onValidate;

        public SelectProjectTypePopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            projectTypeInput = new ProjectTypeInput(popUp.Q<VisualElement>("projectTypeInput"));

            closePopUp = popUp.Q<Button>("closeProjectTypePopUp");
            validatePopUp = popUp.Q<Button>("validateProjectType");

            closePopUp.clicked += ClosePopUp;

            validatePopUp.clicked += ValidatePopUp;
        }

        public void OpenPopUp(Action<ProjectType> onValidate)
        {
            OpenPopUp();

            projectTypeInput.SetDefaultValueWithoutNotify();

            this.onValidate = onValidate;
        }

        public override void ValidatePopUp()
        {
            onValidate?.Invoke(projectTypeInput.GetSelectedType());
            onValidate = null;

            ClosePopUp();
        }
    }
}