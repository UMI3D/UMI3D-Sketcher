using DigitalTwinMaker.Factory;
using DigitalTwinMaker.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class AddonDownload2Popup : AbstractPopUp
    {
        private Label addonName;
        private Label addonSize;
        private VisualElement loadingBarInner;
        private Label addonNumber;
        private Label addonTotal;
        private Action downloaded;
        private Action cancel;
        private bool downloading;
        private float total = 0;
        private bool createANewScenario;
        private Project project;
        private string scenarioName;
        private ProjectType projectType;
        private List<Addon.AddonMemory> addonsToAdd;

        public AddonDownload2Popup(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        public void OpenAddonDownloadPopup(List<Addon.AddonMemory> addons, Action Downloaded, Action Cancel)
        {
            OpenPopUp();
            this.createANewScenario = false;
            this.addonsToAdd = addons;
            this.downloaded = Downloaded;
            this.cancel = Cancel;
            this.downloading = true;
            this.total = addons.Count;
            this.addonTotal.text = this.total.ToString();
            DownloadAddon(addons.GetEnumerator(), 0);
        }

        public void OpenAddonDownloadPopup(Project project, string name, ProjectType type, List<Addon.AddonMemory> addons, Action Downloaded, Action Cancel)
        {
            if (addons.Count > 0)
                OpenPopUp();

            if (type == ProjectType.XRStories)
                addons = new List<Addon.AddonMemory>();

            this.createANewScenario = true;
            this.scenarioName = name;
            this.project = project;
            this.projectType = type;
            this.addonsToAdd = addons;
            this.downloaded = Downloaded;
            this.cancel = Cancel;
            this.downloading = true;
            this.total = addons.Count;
            this.addonTotal.text = this.total.ToString();
            DownloadAddon(addons.GetEnumerator(), 0);
        }

        public void DownloadAddon(IEnumerator<Addon.AddonMemory> addons, int i)
        {
            if (this.downloading)
                if (addons.MoveNext())
                {
                    this.addonNumber.text = i.ToString();
                    Addon.AddonMemory addon = addons.Current;
                    this.addonName.text = addon.addon.name;
                    this.addonSize.text = addon.version.size.ToString();
                    this.loadingBarInner.style.width = new StyleLength(new Length(i * 100 / this.total, LengthUnit.Percent));
                    SketchAPI.GetAddon(addon, () =>
                     {
                         DownloadAddon(addons, i + 1);
                     },
                    (string str) =>
                    {
                        SketchAPI.Log($"Error while downloading an Addon [{addon.addon.name}:{addon.version.version}] : {str}", LOG_SEVERITY.Medium, true);
                        ClosePopUp();
                    });
                }
                else
                {
                    this.addonNumber.text = i.ToString();
                    this.loadingBarInner.style.width = new StyleLength(new Length(i * 100 / this.total, LengthUnit.Percent));
                    UIManager.StartCoroutine(Load());
                }
        }

        private IEnumerator Load()
        {
            if (this.createANewScenario)
            {
                void s() { UIManager.Instance.SetLoadingScreen("NewScenario", false); this.downloaded?.Invoke(); ClosePopUp(); }

                void f(string str) { UIManager.Instance.SetLoadingScreen("NewScenario", false); OnFailure(str); }

                yield return 0;
                ClosePopUp();
                UIManager.Instance.SetLoadingScreen("NewScenario", true);
                yield return 0;
                UIManager.Instance.SetScenePathLabel("Project : " + this.project.name + "   |   Scenario : " + this.scenarioName);
                SketchAPI.NewScenario(this.project, this.scenarioName, this.projectType, this.addonsToAdd, s, f);
            }
            else
            {
                ClosePopUp();
                foreach (Addon.AddonMemory addon in this.addonsToAdd)
                    SketchAPI.CreateConnector(typeof(Dreamtime.Modding.Import.Addon).ToString(), addon.addon.name, addon.version.version, new Dreamtime.Modding.Import.AddonCreatorInfo(addon.localPath));
                this.downloaded?.Invoke();
            }
        }

        public override void ValidatePopUp()
        {
            ClosePopUp();
            this.cancel?.Invoke();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            this.downloading = false;
        }

        private void OnFailure(string str)
        {
            ClosePopUp();
            this.cancel?.Invoke();
        }

        private void BindUI()
        {

            this.addonName = this.popUp.Q<Label>("addon-name");
            this.addonSize = this.popUp.Q<Label>("addon-size");
            this.loadingBarInner = this.popUp.Q<VisualElement>("loading-bar-inner");
            this.addonNumber = this.popUp.Q<Label>("addon-number");
            this.addonTotal = this.popUp.Q<Label>("addon-total");

            this.popUp.Q<Button>("addonDownload2CancelPopUp").clickable.clicked += () =>
            {
                this.cancel?.Invoke();
                ClosePopUp();
            };
        }
    }
}