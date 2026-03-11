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
            createANewScenario = false;
            this.addonsToAdd = addons;
            downloaded = Downloaded;
            cancel = Cancel;
            downloading = true;
            total = addons.Count;
            addonTotal.text = total.ToString();
            DownloadAddon(addons.GetEnumerator(), 0);
        }

        public void OpenAddonDownloadPopup(Project project, string name, ProjectType type, List<Addon.AddonMemory> addons, Action Downloaded, Action Cancel)
        {
            if (addons.Count > 0)
                OpenPopUp();

            if (type == ProjectType.XRStories)
                addons = new List<Addon.AddonMemory>();

            createANewScenario = true;
            this.scenarioName = name;
            this.project = project;
            projectType = type;
            this.addonsToAdd = addons;
            downloaded = Downloaded;
            cancel = Cancel;
            downloading = true;
            total = addons.Count;
            addonTotal.text = total.ToString();
            DownloadAddon(addons.GetEnumerator(), 0);
        }

        public void DownloadAddon(IEnumerator<Addon.AddonMemory> addons, int i)
        {
            if (downloading)
                if (addons.MoveNext())
                {
                    addonNumber.text = i.ToString();
                    Addon.AddonMemory addon = addons.Current;
                    addonName.text = addon.addon.name;
                    addonSize.text = addon.version.size.ToString();
                    loadingBarInner.style.width = new StyleLength(new Length(i * 100 / total, LengthUnit.Percent));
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
                    addonNumber.text = i.ToString();
                    loadingBarInner.style.width = new StyleLength(new Length(i * 100 / total, LengthUnit.Percent));
                    UIManager.StartCoroutine(Load());
                }
        }

        private IEnumerator Load()
        {
            if (createANewScenario)
            {
                void s() { UIManager.Instance.SetLoadingScreen("NewScenario", false); downloaded?.Invoke(); ClosePopUp(); }
                void f(string str) { UIManager.Instance.SetLoadingScreen("NewScenario", false); OnFailure(str); }
                yield return 0;
                ClosePopUp();
                UIManager.Instance.SetLoadingScreen("NewScenario", true);
                yield return 0;
                UIManager.Instance.SetScenePathLabel("Project : " + project.name + "   |   Scenario : " + scenarioName);
                SketchAPI.NewScenario(project, scenarioName, projectType, addonsToAdd, s, f);
            }
            else
            {
                ClosePopUp();
                foreach (Addon.AddonMemory addon in addonsToAdd)
                    SketchAPI.CreateConnector(typeof(Dreamtime.Modding.Import.Addon).ToString(), addon.addon.name, addon.version.version, new Dreamtime.Modding.Import.AddonCreatorInfo(addon.localPath));
                downloaded?.Invoke();
            }
        }

        public override void ValidatePopUp()
        {
            ClosePopUp();
            cancel?.Invoke();
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();
            downloading = false;
        }

        private void OnFailure(string str)
        {
            ClosePopUp();
            cancel?.Invoke();
        }

        private void BindUI()
        {

            addonName = popUp.Q<Label>("addon-name");
            addonSize = popUp.Q<Label>("addon-size");
            loadingBarInner = popUp.Q<VisualElement>("loading-bar-inner");
            addonNumber = popUp.Q<Label>("addon-number");
            addonTotal = popUp.Q<Label>("addon-total");

            popUp.Q<Button>("addonDownload2CancelPopUp").clickable.clicked += () =>
            {
                cancel?.Invoke();
                ClosePopUp();
            };
        }
    }
}