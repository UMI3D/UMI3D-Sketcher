using DigitalTwinMaker.Factory;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class DeleteLocalSaveConfirmationPopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label label2PopUp;
        private Label label3PopUp;

        private Scenario scenario = null;
        private Project project = null;

        public DeleteLocalSaveConfirmationPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            label1PopUp = popUp.Q<Label>("label1DeleteLocalSaveConfirmation");
            label2PopUp = popUp.Q<Label>("label2DeleteLocalSaveConfirmation");
            label3PopUp = popUp.Q<Label>("label3DeleteLocalSaveConfirmation");

            popUp.Q<Button>("deleteLocalSaveConfirmationValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("deleteLocalSaveConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeDeleteLocalSaveConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(Scenario scenario, Project project)
        {
            this.scenario = scenario;
            this.project = project;

            label2PopUp.text = scenario.name;

            if (scenario.isLocalOnly)
            {
                label1PopUp.text = "Are you sure you want to delete";
                label3PopUp.text = "from the project ?";
            }
            else
            {
                label1PopUp.text = "Are you sure you want to revert";
                label3PopUp.text = "to the server version ?";
            }

            base.OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            SketchAPI.DeleteLocalSave(scenario, project);

            UIManager.Instance.SwitchToScenarioView(UIManager.Instance.currentProject);

            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
        }
    }
}