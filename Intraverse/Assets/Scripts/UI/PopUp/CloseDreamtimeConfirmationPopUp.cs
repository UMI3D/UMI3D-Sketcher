using DigitalTwinMaker.UI;
using inetum.unityUtils.lifeCycle;
using System;
using System.Threading.Tasks;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class CloseDreamtimeConfirmationPopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label labelLocalPopUp;
        private Label labelFactoryPopUp;

        private UIManager uiManager;

        public CloseDreamtimeConfirmationPopUp(VisualElement popUp, UIManager uiManager) : base(popUp)
        {
            BindUI();

            this.uiManager = uiManager;
        }

        private void BindUI()
        {
            this.label1PopUp = this.popUp.Q<Label>("label1CloseDreamtimeConfirmation");
            this.labelLocalPopUp = this.popUp.Q<Label>("labelLocalCloseDreamtimeConfirmation");
            this.labelFactoryPopUp = this.popUp.Q<Label>("labelFactoryCloseDreamtimeConfirmation");

            this.popUp.Q<Button>("closeDreamtimeConfirmationValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("closeDreamtimeConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeCloseDreamtimeConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeDreamtimeConfirmationSaveAndClosePopUp").clickable.clicked += () =>
            {
                SaveAndCloseEditor();
            };
        }

        public override void OpenPopUp()
        {
            if (SketchAPI.IsFactory())
            {
                this.labelLocalPopUp.style.display = DisplayStyle.None;
                this.labelFactoryPopUp.style.display = DisplayStyle.Flex;
            }
            else
            {
                this.labelLocalPopUp.style.display = DisplayStyle.Flex;
                this.labelFactoryPopUp.style.display = DisplayStyle.None;
            }

            base.OpenPopUp();
        }

        private void SaveAndCloseEditor()
        {
            try
            {
                this.uiManager.Save(false,
                    async (str) => { await Task.Yield(); ValidatePopUp(); },
                    async (str) => { await Task.Yield(); ValidatePopUp(); });
            }
            catch (Exception e)
            {
                SketchAPI.Log("Impossible to save project", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogError(e);
            }
        }

        public override void ValidatePopUp()
        {
            SketchAPI.CloseDreamtime();

            ClosePopUp();

            Quitting.instance.Confirm(this, true);
        }
    }
}