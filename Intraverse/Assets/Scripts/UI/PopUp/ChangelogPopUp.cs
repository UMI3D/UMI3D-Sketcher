using DigitalTwinMaker.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp
{
    public class ChangelogPopUp : AbstractPopUp
    {
        public static readonly string PlayerPrefLastChangelogSeen = "lastChangelogSeen";

        private List<FileInfo> fileInfos = new();
        private List<string> fileContents = new();
        private List<string[]> titles = new();
        private string fileName = null;
        private bool updateLastVersion = false;

        private ListView changelogListView;
        private VisualElement changelogView;
        private Label changelog;
        private Button returnButton;

        public ChangelogPopUp(VisualElement popUp) : base(popUp)
        {
            BindUI();
        }

        private void BindUI()
        {
            this.changelogListView = this.popUp.Q<ListView>("changelogs");
            this.changelogView = this.popUp.Q<VisualElement>("changelogView");
            this.changelog = this.changelogView.Q<Label>("changelog");
            this.returnButton = this.changelogView.Q<Button>("return");

            this.changelogListView.makeItem = MakeItem;
            this.changelogListView.bindItem = BindItem;

            this.returnButton.clicked += () =>
            {
                this.changelogView.Hide();
                this.changelogListView.Display();
            };

            //Close button
            Button serverSettingsPopUpClose = this.popUp.Q<Button>("closePopUp");
            serverSettingsPopUpClose.clickable.clicked += () =>
            {
                ClosePopUp();
            };
        }

        public override void OpenPopUp()
        {
            if (IsDisplayed())
                return;

            base.OpenPopUp();

            if (this.fileContents.Count == 0 && this.fileInfos.Count > 0)
            {

                this.fileContents = this.fileInfos.Select(fi => File.ReadAllText(fi.FullName)).ToList();
                SetTitles();
                if (this.updateLastVersion)
                {
                    this.fileName = this.fileInfos.Select(fi => fi.Name[..^fi.Extension.Length]).FirstOrDefault();
                }
            }

            // fileContents[0].Name.Substring(0, fileContents[0].Name.Length - fileContents[0].Extension.Length)
            if (this.updateLastVersion && this.fileName != null)
                PlayerPrefs.SetString(PlayerPrefLastChangelogSeen, this.fileName);

            this.changelogView.Hide();
            this.changelogListView.Display();

            this.changelogListView.itemsSource = this.fileContents;
            this.changelogListView.Rebuild();

            UIManager.StartCoroutine(OpenPopUpCoroutine());
        }

        private IEnumerator OpenPopUpCoroutine()
        {
            yield return null;

            this.changelogListView.Rebuild();
        }

        public void OpenChangelog(int i)
        {
            this.changelogView.Display();
            this.changelogListView.Hide();

            this.changelog.text = this.fileContents[i];
        }

        public override void ValidatePopUp()
        {
            ClosePopUp();
        }

        public void UpdateFileList(List<FileInfo> fileInfos, bool updateLastVersion)
        {
            this.fileInfos = fileInfos;
            this.fileContents.Clear();
            this.fileName = null;
            this.updateLastVersion = updateLastVersion;
        }
        public void UpdateFileList(List<string> fileInfos, string fileName, bool updateLastVersion)
        {
            this.fileContents = fileInfos;
            SetTitles();
            this.fileName = null;
            this.fileInfos.Clear();
            this.updateLastVersion = updateLastVersion;
        }

        private VisualElement MakeItem()
        {
            TemplateContainer element = UIManager.Instance.changelogItem.CloneTree();

            element.RegisterCallback<MouseDownEvent>((e) =>
            {
                OpenChangelog((int)element.userData);
            });

            return element;
        }

        /// <summary>
        /// Used by the ListView to bind the UI of a new entry.
        /// </summary>
        /// <returns></returns>
        private void BindItem(VisualElement element, int index)
        {
            element.userData = index;
            element.Q<Label>("changelog_title").text = this.titles[index][0];
            element.Q<Label>("changelog_date").text = this.titles[index][1];
        }

        private void SetTitles()
        {
            this.titles = this.fileContents.Select(c => c.Split(new[] { '\r', '\n' }).FirstOrDefault().Split("-")).ToList();
        }
    }
}