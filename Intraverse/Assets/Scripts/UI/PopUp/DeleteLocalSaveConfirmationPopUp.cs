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
            this.label1PopUp = this.popUp.Q<Label>("label1DeleteLocalSaveConfirmation");
            this.label2PopUp = this.popUp.Q<Label>("label2DeleteLocalSaveConfirmation");
            this.label3PopUp = this.popUp.Q<Label>("label3DeleteLocalSaveConfirmation");

            this.popUp.Q<Button>("deleteLocalSaveConfirmationValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("deleteLocalSaveConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeDeleteLocalSaveConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(Scenario scenario, Project project)
        {
            this.scenario = scenario;
            this.project = project;

            this.label2PopUp.text = scenario.name;

            if (scenario.isLocalOnly)
            {
                this.label1PopUp.text = "Are you sure you want to delete";
                this.label3PopUp.text = "from the project ?";
            }
            else
            {
                this.label1PopUp.text = "Are you sure you want to revert";
                this.label3PopUp.text = "to the server version ?";
            }

            base.OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            SketchAPI.DeleteLocalSave(this.scenario, this.project);

            UIManager.Instance.SwitchToScenarioView(UIManager.Instance.currentProject);

            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
        }
    }
}