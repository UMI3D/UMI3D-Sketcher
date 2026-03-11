using DigitalTwinMaker.UI;
using System;
using System.Threading.Tasks;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class CloseProjectConfirmationPopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label labelLocalPopUp;
        private Label labelFactoryPopUp;

        private Action closeAction;

        private UIManager uiManager;

        public CloseProjectConfirmationPopUp(VisualElement popUp, UIManager uiManager) : base(popUp)
        {
            BindUI();

            this.uiManager = uiManager;
        }

        private void BindUI()
        {
            this.label1PopUp = this.popUp.Q<Label>("label1CloseProjectConfirmation");
            this.labelLocalPopUp = this.popUp.Q<Label>("labelLocalCloseProjectConfirmation");
            this.labelFactoryPopUp = this.popUp.Q<Label>("labelFactoryCloseProjectConfirmation");

            this.popUp.Q<Button>("closeProjectConfirmationValidatePopUp").clickable.clicked += () =>
            {
                CloseEditor();
            };

            this.popUp.Q<Button>("closeProjectConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeCloseProjectConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            this.popUp.Q<Button>("closeProjectConfirmationSaveAndClosePopUp").clickable.clicked += () =>
            {
                SaveAndCloseEditor();
            };
        }

        public void OpenPopUp(Action closeAction)
        {
            this.closeAction = closeAction;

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

            this.popUp.BringToFront();
        }

        public override void OpenPopUp()
        {

        }

        public override void ValidatePopUp()
        {
            CloseEditor();
        }

        private void SaveAndCloseEditor()
        {
            try
            {
                this.uiManager.Save(false,
                    async (str) => { await Task.Yield(); CloseEditor(); },
                    async (str) => { await Task.Yield(); CloseEditor(); });
            }
            catch (Exception e)
            {
                SketchAPI.Log("Impossible to save project", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogError(e);
            }
        }

        private void CloseEditor()
        {
            try
            {
                this.closeAction?.Invoke();
            }
            catch (Exception e)
            {
                SketchAPI.Log("Impossible to close project", LOG_SEVERITY.High, true);
                UnityEngine.Debug.LogError(e);
            }

            this.closeAction = null;

            ClosePopUp();
        }
    }
}