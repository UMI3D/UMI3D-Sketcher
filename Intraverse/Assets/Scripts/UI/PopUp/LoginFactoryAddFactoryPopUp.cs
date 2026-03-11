using DigitalTwinMaker.UI;
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class LoginFactoryAddFactoryPopUp : AbstractPopUp
    {
        // private TextField urlInputField;
        private TextField name;
        private TextField url;

        private Label message;

        private Button connectButton;
        private Button closeButton;

        List<string> names;
        Action<string, string> callback;

        public LoginFactoryAddFactoryPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.name = this.popUp.Q<TextField>("nameAddFactoryField");
            this.url = this.popUp.Q<TextField>("urlAddFactoryField");

            this.url.isPasswordField = false;

            this.message = this.popUp.Q<Label>("message");

            this.connectButton = this.popUp.Q<Button>("addFactoryValidatePopUp");
            this.closeButton = this.popUp.Q<Button>("addFactoryClosePopUp");

            this.message.text = "";

            this.name.RegisterValueChangedCallback(e =>
            {
                this.message.text = this.names.Contains(e.newValue) ? $"portal list already contain a {e.newValue}" : "";
            });

            this.connectButton.clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.closeButton.clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(List<string> names, Action<string, string> callback)
        {
            this.names = (names ?? new());
            this.callback = callback;

            base.OpenPopUp();

            this.name.SetValueWithoutNotify("");
            this.url.SetValueWithoutNotify("");
        }

        public override void OpenPopUp() => OpenPopUp(null, null);

        public override void ClosePopUp()
        {
            this.name.SetValueWithoutNotify("");
            this.url.SetValueWithoutNotify("");
            this.message.text = "";
            this.names = null;
            this.callback = null;

            base.ClosePopUp();
        }

        public override void ValidatePopUp()
        {
            this.callback?.Invoke(this.name.value, this.url.value);

            ClosePopUp();
        }
    }
}