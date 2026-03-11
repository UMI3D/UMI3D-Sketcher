using Intraverse.UI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.Front.Home.CustomElement
{
    public class FileListElement : VisualElement
    {
        private const string CLASS_NAME = "file-list";

        private const string CLASS_NAME_LABEL = CLASS_NAME + "__label";

        private const string CLASS_NAME_LIST = CLASS_NAME + "__list";

        private const string CLASS_NAME_BUTTON_CONTAINER = CLASS_NAME + "__buttons";

        private const string CLASS_NAME_BUTTON = CLASS_NAME_BUTTON_CONTAINER + "__button";

        #region Attributes

        public new class UxmlFactory : UxmlFactory<FileListElement, UxmlTraits> { }

        public new class UxmlTraits : VisualElement.UxmlTraits
        {
#pragma warning disable IDE1006 // Naming Styles
            UxmlStringAttributeDescription m_Label = new() { name = "label" };
            UxmlStringAttributeDescription m_Extensions = new() { name = "extensions" };
#pragma warning restore IDE1006 // Naming Styles

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                ((FileListElement)ve).label = this.m_Label.GetValueFromBag(bag, cc);
                ((FileListElement)ve).extensions = this.m_Extensions.GetValueFromBag(bag, cc);
            }
        }

#pragma warning disable IDE1006 // Naming Styles
        public string label { get => this.labelElement.text; set => this.labelElement.text = value; }

        public string extensions { get; set; } = string.Empty;
#pragma warning restore IDE1006 // Naming Styles

        #endregion;

        #region Fields

        /// <summary>
        /// Returns all files currently selected
        /// </summary>
        public IReadOnlyList<FileInfo> Files => this.files;

        private List<FileInfo> files = new();

        private Label labelElement;

        private ListView listView;

        private VisualElement buttonsContainer;

        private Button addFilesButton, removeFilesButton, clearFilesButton;

        #endregion

        #region Methods

        public FileListElement()
        {
            this.name = CLASS_NAME;
            AddToClassList(CLASS_NAME);

            this.labelElement = new Label();
            this.labelElement.AddToClassList(CLASS_NAME_LABEL);
            Add(this.labelElement);

            this.listView = new ListView();
            this.listView.AddToClassList(CLASS_NAME_LIST);
            this.listView.itemsSource = this.files;
            this.listView.makeItem = MakeItem;
            this.listView.bindItem = BindItem;
            this.listView.selectionType = SelectionType.Multiple;
            this.listView.reorderable = false;
            VisualElement listViewContainer = this.listView.Q<VisualElement>("unity-content-and-vertical-scroll-container");
            this.listView.RegisterCallback<ClickEvent>(e =>
            {
                if (e.target == listViewContainer)
                    this.listView.ClearSelection();
            });
            Add(this.listView);

            this.buttonsContainer = new();
            this.buttonsContainer.AddToClassList(CLASS_NAME_BUTTON_CONTAINER);
            Add(this.buttonsContainer);

            this.addFilesButton = new Button() { text = "Add files" };
            this.addFilesButton.AddToClassList(CLASS_NAME_BUTTON);
            this.buttonsContainer.Add(this.addFilesButton);
            this.addFilesButton.clickable.clicked += AddFiles;

            this.removeFilesButton = new Button() { text = "Remove files" };
            this.removeFilesButton.AddToClassList(CLASS_NAME_BUTTON);
            this.buttonsContainer.Add(this.removeFilesButton);
            this.removeFilesButton.clickable.clicked += RemoveFiles;

            this.clearFilesButton = new Button() { text = "Clear files" };
            this.clearFilesButton.AddToClassList(CLASS_NAME_BUTTON);
            this.buttonsContainer.Add(this.clearFilesButton);
            this.clearFilesButton.clickable.clicked += ClearFiles;
        }

        private void AddFiles()
        {
            FileExplorer.FileExtension[] fileExtensions = new FileExplorer.FileExtension[]
            {
                new() { fileTypeName = this.label, extensions = this.extensions.Split(";") },
            };

            FileExplorer.OpenFileAsync("Select file", nameof(FileListElement), true, (string[] paths) =>
            {
                AddFiles(paths);

            }, fileExtensions);
        }

        public void AddFiles(string[] paths)
        {
            if (paths == null)
            {
                this.files.Clear();
                this.listView.RefreshItems();

                return;
            }

            string[] supportedExtensions = this.extensions.Split(';').Select(e => "." + e).ToArray();

            foreach (string path in paths)
            {
                if (!supportedExtensions.Contains(Path.GetExtension(path)))
                    continue;

                FileInfo f = new(path);

                if (this.files.Find(info => info.FullName == f.FullName) == null)
                    this.files.Add(f);
            }

            this.files.Sort((a, b) => a.Name.CompareTo(b.Name));

            this.listView.RefreshItems();
        }

        public void RemoveFiles()
        {
            foreach (FileInfo info in this.listView.selectedItems)
            {
                this.files.Remove(info);
            }

            this.listView.RefreshItems();
            this.listView.ClearSelection();
        }

        public void ClearFiles()
        {
            this.files.Clear();
            this.listView.RefreshItems();
            this.listView.ClearSelection();
        }

        private VisualElement MakeItem() => new Label();

        private void BindItem(VisualElement element, int index)
        {
            FileInfo fileInfo = this.files[index];
            (element as Label).text = fileInfo.Name;
        }

        #endregion
    }
}
