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

        private List<FileInfo> fileInfos = new List<FileInfo>();
        private List<string> fileContents = new List<string>();
        private List<string[]> titles = new List<string[]>();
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
            changelogListView = popUp.Q<ListView>("changelogs");
            changelogView = popUp.Q<VisualElement>("changelogView");
            changelog = changelogView.Q<Label>("changelog");
            returnButton = changelogView.Q<Button>("return");

            changelogListView.makeItem = MakeItem;
            changelogListView.bindItem = BindItem;

            returnButton.clicked += () =>
            {
                changelogView.Hide();
                changelogListView.Display();
            };

            //Close button
            Button serverSettingsPopUpClose = popUp.Q<Button>("closePopUp");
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

            if (fileContents.Count == 0 && fileInfos.Count > 0)
            {

                fileContents = fileInfos.Select(fi => File.ReadAllText(fi.FullName)).ToList();
                SetTitles();
                if (updateLastVersion)
                {
                    fileName = fileInfos.Select(fi => fi.Name.Substring(0, fi.Name.Length - fi.Extension.Length)).FirstOrDefault();
                }
            }


            // fileContents[0].Name.Substring(0, fileContents[0].Name.Length - fileContents[0].Extension.Length)
            if (updateLastVersion && fileName != null)
                PlayerPrefs.SetString(PlayerPrefLastChangelogSeen, fileName);

            changelogView.Hide();
            changelogListView.Display();

            changelogListView.itemsSource = fileContents;
            changelogListView.Rebuild();

            UIManager.StartCoroutine(OpenPopUpCoroutine());
        }

        private IEnumerator OpenPopUpCoroutine()
        {
            yield return null;

            changelogListView.Rebuild();
        }

        public void OpenChangelog(int i)
        {
            changelogView.Display();
            changelogListView.Hide();

            changelog.text = fileContents[i];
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
            element.Q<Label>("changelog_title").text = titles[index][0];
            element.Q<Label>("changelog_date").text = titles[index][1];
        }

        private void SetTitles()
        {
            titles = fileContents.Select(c => c.Split(new[] { '\r', '\n' }).FirstOrDefault().Split("-")).ToList();
        }

    }
}