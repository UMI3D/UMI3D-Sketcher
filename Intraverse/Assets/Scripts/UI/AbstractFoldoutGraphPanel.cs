using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public abstract class AbstractFoldoutGraphPanel
    {
        #region Fields

        //Status
        public bool isFoldoutOpen = false;

        //UI

        protected VisualElement foldout;
        protected Button openCloseBtn;
        public Label label;

        public virtual VisualElement Foldout
        {
            get => this.foldout;
            set
            {
                this.foldout = value;
                this.FoldoutContent = this.foldout.Q<VisualElement>("foldoutContent");
                this.openCloseBtn = this.foldout.Q<Button>("exploreToggle");
                this.label = this.foldout.Q<Label>("itemName");
                Debug.Assert(this.FoldoutContent != null);
                BindFoldout();
            }
        }

        public VisualElement FoldoutContent { get; protected set; }

        //Simplified UI used if this panel appears in a research
        protected Label simplifiedLabel;
        public void SetSimplifiedUI(Label label)
        {
            this.simplifiedLabel = label;
        }

        public StyleColor normalColor = new(new Color(.56f, .56f, .56f));
        public StyleColor selectedColor = new(new Color(1, 0.66f, .16f));
        public StyleColor hiddenColor = new(new Color(.45f, .45f, .45f));
        public StyleColor previewColor = new(new Color(0.78f, 01, 1));

        #endregion

        #region Methods

        #region ManageUI

        public virtual void OpenFolder()
        {
            this.isFoldoutOpen = true;
            this.FoldoutContent.style.display = DisplayStyle.Flex;
            if (this.openCloseBtn != null)
            {
                this.openCloseBtn.AddToClassList("arrowDownBck");
                this.openCloseBtn.RemoveFromClassList("arrowRightBck");
            }
        }

        public void CloseFolder()
        {
            this.isFoldoutOpen = false;
            this.FoldoutContent.style.display = DisplayStyle.None;
            if (this.openCloseBtn != null)
            {
                this.openCloseBtn.AddToClassList("arrowRightBck");
                this.openCloseBtn.RemoveFromClassList("arrowDownBck");
            }
        }

        protected abstract void BindFoldout();

        #endregion

        #endregion
    }
}

