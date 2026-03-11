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
            loginInputField = popUp.Q<TextField>("loginInputField");
            passwordInputField = popUp.Q<TextField>("passwordInputField");

            popUp.Q<Button>("loginValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();

            };

            popUp.Q<Button>("closeLoginPasswordPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(System.Action<string, string> onConnect)
        {
            onConnectLoginPopUp = onConnect;
            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            onConnectLoginPopUp(loginInputField.value, passwordInputField.value);
            ClosePopUp();
        }
    }
}