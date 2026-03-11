using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class LoginPopUp : AbstractPopUp
    {
        private TextField loginInputField;
        private TextField passwordInputField;

        private System.Action<string, string> onConnectLoginPopUp;

        public LoginPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.loginInputField = this.popUp.Q<TextField>("loginInputField");
            this.passwordInputField = this.popUp.Q<TextField>("passwordInputField");

            this.popUp.Q<Button>("loginValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();

            };

            this.popUp.Q<Button>("closeLoginPasswordPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(System.Action<string, string> onConnect)
        {
            this.onConnectLoginPopUp = onConnect;
            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            this.onConnectLoginPopUp(this.loginInputField.value, this.passwordInputField.value);
            ClosePopUp();
        }
    }
}