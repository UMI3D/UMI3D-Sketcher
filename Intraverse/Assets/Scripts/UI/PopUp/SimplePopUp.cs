using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class SimplePopUp : AbstractPopUp
    {
        private TextElement message;
        private VisualElement buttons;

        public VisualElement Buttons => this.buttons;

        public SimplePopUp(VisualElement popUp) : base(popUp)
        {
            this.message = popUp.Q<TextElement>("message");
            popUp.Q<Button>("closeSimplePopupPopUp").clicked += ClosePopUp;
            this.buttons = popUp.Q("buttons");
        }

        public void Open(string message)
        {
            this.message.text = message;
            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
        }
    }
}