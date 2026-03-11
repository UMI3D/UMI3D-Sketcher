using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public abstract class AbstractPopUp
    {
        protected VisualElement popUp;

        private bool isDisplayed = false;

        public AbstractPopUp(VisualElement popUp)
        {
            this.popUp = popUp;
            popUp.style.left = -10000;

            GetPopUpManipulable().AddManipulator(new PopUpManipulator(this));
        }

        public abstract void ValidatePopUp();

        public virtual void ClosePopUp()
        {
            //1. Hides the pop up
            this.popUp.style.left = -10000;

            //2.Informs UIManager
            PopUpManager.Instance.RemovePopUp(this);

            this.isDisplayed = false;

            UIManager.Instance.document.rootVisualElement.UnregisterCallback<GeometryChangedEvent>(CenterPopUpOnGeometryChange);
        }

        private void CenterPopUpOnGeometryChange(GeometryChangedEvent e)
        {
            CenterPopUp();
        }

        public virtual void CenterPopUp()
        {
            Rect rootWorldBound = UIManager.Instance.document.rootVisualElement.worldBound;

            float screenWidth = rootWorldBound.width;
            float screenHeight = rootWorldBound.height;

            this.popUp.style.left = screenWidth / 2 - this.popUp.layout.width / 2;
            this.popUp.style.top = screenHeight / 2 - this.popUp.layout.height / 2;
        }

        public virtual void OpenPopUp()
        {
            if (this.isDisplayed)
                return;

            //1.Displays it
            CenterPopUp();

            //2.Informs PopUpManager
            PopUpManager.Instance.AddPopUp(this);
            this.popUp.BringToFront();

            this.isDisplayed = true;

            UIManager.Instance.document.rootVisualElement.RegisterCallback<GeometryChangedEvent>(CenterPopUpOnGeometryChange);
        }

        public virtual VisualElement GetPopUpManipulable()
        {
            return this.popUp;
        }

        public VisualElement GetPopUpElement()
        {
            return this.popUp;
        }

        public bool IsDisplayed()
        {
            return this.isDisplayed;
        }
    }
}

