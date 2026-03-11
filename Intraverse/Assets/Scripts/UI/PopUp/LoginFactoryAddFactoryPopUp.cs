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
            name = popUp.Q<TextField>("nameAddFactoryField");
            url = popUp.Q<TextField>("urlAddFactoryField");

            url.isPasswordField = false;

            message = popUp.Q<Label>("message");

            connectButton = popUp.Q<Button>("addFactoryValidatePopUp");
            closeButton = popUp.Q<Button>("addFactoryClosePopUp");

            message.text = "";

            name.RegisterValueChangedCallback(e =>
            {
                message.text = names.Contains(e.newValue) ? $"portal list already contain a {e.newValue}" : "";
            });

            connectButton.clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            closeButton.clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public void OpenPopUp(List<string> names, Action<string, string> callback)
        {
            this.names = (names ?? new());
            this.callback = callback;

            base.OpenPopUp();

            name.SetValueWithoutNotify("");
            url.SetValueWithoutNotify("");
        }

        public override void OpenPopUp() => OpenPopUp(null, null);

        public override void ClosePopUp()
        {
            name.SetValueWithoutNotify("");
            url.SetValueWithoutNotify("");
            message.text = "";
            this.names = null;
            this.callback = null;

            base.ClosePopUp();
        }

        public override void ValidatePopUp()
        {
            callback?.Invoke(name.value, url.value);

            ClosePopUp();
        }
    }
}