using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class RecuperateUnsavedLocalFilePopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label label2PopUp;
        private Label label3PopUp;

        private bool sendToPlayAPI = true;

        public RecuperateUnsavedLocalFilePopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.label1PopUp = this.popUp.Q<Label>("label1RecuperateUnsavedLocalFile");
            this.label2PopUp = this.popUp.Q<Label>("label2RecuperateUnsavedLocalFile");
            this.label3PopUp = this.popUp.Q<Label>("label3RecuperateUnsavedLocalFile");

            this.popUp.Q<Button>("recuperateUnsavedLocalFileRestorePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("recuperateUnsavedLocalFileDeletePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeRecuperateUnsavedLocalFilePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void ValidatePopUp()
        {
            if (this.sendToPlayAPI)
            {
                this.sendToPlayAPI = false;
                SketchAPI.RestoreUnsavedLocalFile();
            }

            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            if (this.sendToPlayAPI)
            {
                this.sendToPlayAPI = false;
                SketchAPI.DeleteUnsavedLocalFile();
            }

            base.ClosePopUp();
        }

        public void CancelPopUp()
        {
            base.ClosePopUp();
        }
    }
}