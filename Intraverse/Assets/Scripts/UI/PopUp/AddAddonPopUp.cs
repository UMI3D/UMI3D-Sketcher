using DigitalTwinMaker.Factory;
using DigitalTwinMaker.UI;
using inetum.unityUtils;
using Intraverse.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class AddAddonPopUp : AbstractPopUp
    {
        private Button connectToTheFactoryButton;
        private Button browseLocal;
        private VisualElement factoryAddons;
        private AddonView factoryAddonsView;
        private LoadingPanel loadingPanel;
        private List<Addon.AddonMemory> memory;

        public AddAddonPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.connectToTheFactoryButton = this.popUp.Q<Button>("ConnectToTheFactory");
            this.browseLocal = this.popUp.Q<Button>("BrowseLocal");

            this.factoryAddons = this.popUp.Q<VisualElement>("factoryAddons");

            this.factoryAddonsView = new AddonView(this.factoryAddons);

            this.loadingPanel = new LoadingPanel(this.factoryAddons.Q<VisualElement>("Loading"));
            this.loadingPanel.SetDefaultLabel("Loading Addon List..");
            this.loadingPanel.SetDefaultBackgroundColor(new Color(0.25f, 0.25f, 0.25f, 0.95f));

            this.browseLocal.clickable.clicked += () =>
            {
                FileExplorer.OpenFileAsync("Import Addons", "Sketcher.AddAddonPopUp", true, paths =>
                {
                    if (paths.Length > 0)
                    {
                        var pathsToHandle = paths.Where(p => !string.IsNullOrEmpty(p)).ToList();
                        SketchAPI.GetAddonListFromPath(pathsToHandle, (l) =>
                        {
                            OpenPopUp(l, false);
                            SetSelected(l);
                        },
                        (s) => { });
                    }
                }, new FileExplorer.FileExtension[]
                {
                    new() {
                        fileTypeName = "Addon",
                        extensions = new string[] { Dreamtime.Modding.AddonAndModConst.AddonZipExtension[1..] }
                    }
                });
            };

            this.connectToTheFactoryButton.clickable.clicked += () =>
            {
                //loadingPanel.Show("Fetching Addon List from Factory..");

                SketchAPI.GetAddonList((List<Addon.AddonMemory> lst) =>
                {
                    OpenPopUp(lst, true, false);
                },
                (string str) =>
                {
                    SketchAPI.Log("Error while pulling Addon and template list : " + str, LOG_SEVERITY.Medium, true);
                });
            };

            //Close Button
            Button addAssetsLibraryPopUpClose = this.popUp.Q<Button>("closeAddAssetsLibraryPopUp");
            addAssetsLibraryPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Cancel Button
            Button addAssetsLibraryPopUpCancel = this.popUp.Q<Button>("addAssetsLibraryCancel");
            addAssetsLibraryPopUpCancel.clickable.clicked += () =>
            {
                ClosePopUp();
            };

            //Clear Button
            Button addAssetsLibraryPopUpClear = this.popUp.Q<Button>("addAssetsLibraryClear");
            addAssetsLibraryPopUpClear.clickable.clicked += () =>
            {
                this.memory.ForEach(a => a.selected = a.alreadyInScene);
                this.factoryAddonsView.PopulateAddonNTemplateEntries(this.memory);
            };

            // Add Button
            Button addAssetsLibraryPopUpAdd = this.popUp.Q<Button>("addAssetsLibraryAdd");
            addAssetsLibraryPopUpAdd.clickable.clicked += () =>
            {
                ValidatePopUp();
            };
        }

        public override void ValidatePopUp()
        {
            this.factoryAddonsView.ValidateAddonList(
                (l) =>
                {
                    IEnumerable<Addon.AddonMemory> toRemove = this.memory.Where(a => a.alreadyInScene && !a.selected);
                    IEnumerable<Addon.AddonMemory> toAdd = this.memory.Where(a => !a.alreadyInScene && a.selected);
                    toRemove.ForEach(a => SketchAPI.DeleteConnector(a.connector));
                    UIManager.Instance.AddonDownload2Popup.OpenAddonDownloadPopup(
                            toAdd.ToList(),
                            () =>
                            {
                                ClosePopUp();
                            },
                            () => { }
                        );
                },
                () =>
                {

                });
        }

        public override void ClosePopUp()
        {
            base.ClosePopUp();

            this.loadingPanel.Hide();
        }

        public override void OpenPopUp()
        {
            if (IsDisplayed())
                return;

            base.OpenPopUp();

            if (SketchAPI.IsFactory() || SketchAPI.IsConnected())
            {
                this.connectToTheFactoryButton.Hide();

                this.loadingPanel.Show("Fetching Addon List from Factory..");

                SketchAPI.GetAddonList((List<Addon.AddonMemory> lst) =>
                {
                    OpenPopUp(lst, true, true);
                },
                (string str) =>
                {
                    OpenPopUp(SketchAPI.GetAddonsInScene(), false, true);

                    SketchAPI.Log("Error while pulling Addon and template list : " + str, LOG_SEVERITY.Medium, true);
                });
            }
            else
            {
                OpenPopUp(SketchAPI.GetAddonsInScene(), false, true);
            }
        }

        public void OpenPopUp(IEnumerable<Addon.AddonMemory> lst, bool connected, bool clear)
        {
            if (connected)
                this.connectToTheFactoryButton.Hide();
            else
                this.connectToTheFactoryButton.Display();

            OpenPopUp(lst, clear);
        }

        public void OpenPopUp(IEnumerable<Addon.AddonMemory> lst, bool clear)
        {
            this.loadingPanel.Hide();

            if (clear)
            {
                this.memory = lst.Do(a => a.selected |= a.alreadyInScene).ToList();
            }
            else
            {
                if (this.memory == null)
                    this.memory = new List<Addon.AddonMemory>();

                OverrideAddons(lst, this.memory);

                this.memory.AddRange(lst.Except(this.memory).Do(a => a.selected |= a.alreadyInScene));
            }

            this.factoryAddonsView.SetDisplay();
            this.factoryAddonsView.PopulateAddonNTemplateEntries(this.memory);
        }

        /// <summary>
        /// Checks if they are addons in <paramref name="newAddons"/> that are in <paramref name="currentAddons"/> bu with a new path.
        /// (It means users import a new version of the addon without changing its version number)
        /// </summary>
        /// <param name="newAddons"></param>
        /// <param name="currentAddons"></param>
        private void OverrideAddons(IEnumerable<Addon.AddonMemory> newAddons, List<Addon.AddonMemory> currentAddons)
        {
            foreach (Addon.AddonMemory addon in newAddons)
            {
                Addon.AddonMemory found = currentAddons.Find(a => a.Equals(addon));

                if (found != null && found.localPath != addon.localPath)
                {
                    found.localPath = addon.localPath;
                }
            }
        }

        private void SetSelected(IEnumerable<Addon.AddonMemory> lst)
        {
            this.memory.Where(m => lst.Contains(m)).Do(m => m.selected = true).ToList();

            this.factoryAddonsView.SetDisplay();
            this.factoryAddonsView.PopulateAddonNTemplateEntries(this.memory);
        }
    }
}

