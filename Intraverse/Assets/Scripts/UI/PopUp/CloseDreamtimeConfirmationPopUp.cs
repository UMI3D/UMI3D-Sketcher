using DigitalTwinMaker.UI;
using inetum.unityUtils;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class CloseDreamtimeConfirmationPopUp : AbstractPopUp
    {
        private Label label1PopUp;
        private Label labelLocalPopUp;
        private Label labelFactoryPopUp;

        public CloseDreamtimeConfirmationPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            label1PopUp = popUp.Q<Label>("label1CloseDreamtimeConfirmation");
            labelLocalPopUp = popUp.Q<Label>("labelLocalCloseDreamtimeConfirmation");
            labelFactoryPopUp = popUp.Q<Label>("labelFactoryCloseDreamtimeConfirmation");

            popUp.Q<Button>("closeDreamtimeConfirmationValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("closeDreamtimeConfirmationCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };

            popUp.Q<Button>("closeCloseDreamtimeConfirmationPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void OpenPopUp()
        {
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
        }

        public override void ValidatePopUp()
        {
            SketchAPI.CloseDreamtime();

            ClosePopUp();

            NotificationHub.Default.Notify(this, QuittingManagerNotificationKey.QuittingConfirmation, new Dictionary<string, object>()
                {
                    {  QuittingManagerNotificationKey.QuittingConfirmationInfo.Confirmation, true }
                });
        }
    }
}