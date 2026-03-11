using DigitalTwinMaker.UI;
using System;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class AddonDownloadPopup : AbstractPopUp
    {
        private Label addonToDownloadCount;
        private Label addonsSize;
        private Action accept;
        private Action reject;

        public AddonDownloadPopup(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        public void OpenAddonDownloadPopup(string AddonCount, string TotalSize, Action Accept, Action Reject)
        {
            this.accept = Accept;
            this.reject = Reject;
            this.addonToDownloadCount.text = AddonCount;
            this.addonsSize.text = TotalSize;
            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            this.accept?.Invoke();
            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            this.reject?.Invoke();
        }

        private void BindUI()
        {
            this.addonToDownloadCount = this.popUp.Q<Label>("addon-to-download-count");
            this.addonsSize = this.popUp.Q<Label>("addons-size");

            this.popUp.Q<Button>("addonDownloadValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            this.popUp.Q<Button>("addonDownloadCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }
    }
}