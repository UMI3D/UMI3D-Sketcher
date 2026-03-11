using DigitalTwinMaker.UI;
using System;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class TwoButtonPopUp : AbstractPopUp
    {
        private TextElement message;
        private Button firstButton;
        private Button secondButton;

        public TwoButtonPopUp(VisualElement popUp) : base(popUp)
        {
            this.message = popUp.Q<TextElement>("message");
            this.firstButton = popUp.Q<Button>("firstButton");
            this.secondButton = popUp.Q<Button>("secondButton");

            popUp.Q<Button>("closeTwoButtonPopUp").clicked += ClosePopUp;
        }

        public void Open(string message, string textOne, Action actionOne, string textTwo, Action actionTwo)
        {
            this.message.text = message;

            this.firstButton.text = textOne;
            this.firstButton.clicked += actionOne;

            this.secondButton.text = textTwo;
            this.secondButton.clicked += actionTwo;

            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
        }
    }
}