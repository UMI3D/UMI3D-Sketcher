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
            accept = Accept;
            reject = Reject;
            addonToDownloadCount.text = AddonCount;
            addonsSize.text = TotalSize;
            OpenPopUp();
        }

        public override void ValidatePopUp()
        {
            accept?.Invoke();
            base.ClosePopUp();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            reject?.Invoke();
        }

        private void BindUI()
        {
            addonToDownloadCount = popUp.Q<Label>("addon-to-download-count");
            addonsSize = popUp.Q<Label>("addons-size");

            popUp.Q<Button>("addonDownloadValidatePopUp").clickable.clicked += () =>
            {
                ValidatePopUp();
            };

            popUp.Q<Button>("addonDownloadCancelPopUp").clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }
    }
}