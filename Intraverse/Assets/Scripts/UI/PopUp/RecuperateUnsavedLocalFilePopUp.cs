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
            label1PopUp = popUp.Q<Label>("label1RecuperateUnsavedLocalFile");
            label2PopUp = popUp.Q<Label>("label2RecuperateUnsavedLocalFile");
            label3PopUp = popUp.Q<Label>("label3RecuperateUnsavedLocalFile");

            popUp.Q<Button>("recuperateUnsavedLocalFileRestorePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("recuperateUnsavedLocalFileDeletePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeRecuperateUnsavedLocalFilePopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void ValidatePopUp()
        {
            if (sendToPlayAPI)
            {
                sendToPlayAPI = false;
                SketchAPI.RestoreUnsavedLocalFile();
            }

            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            if (sendToPlayAPI)
            {
                sendToPlayAPI = false;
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