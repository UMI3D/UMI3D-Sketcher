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
            get => foldout;
            set
            {
                foldout = value;
                FoldoutContent = foldout.Q<VisualElement>("foldoutContent");
                openCloseBtn = foldout.Q<Button>("exploreToggle");
                label = foldout.Q<Label>("itemName");
                Debug.Assert(FoldoutContent != null);
                BindFoldout();
            }
        }

        public VisualElement FoldoutContent { get; protected set; }

        //Simplified UI used if this panel appears in a research
        protected Label simplifiedLabel;
        public void SetSimplifiedUI(Label label)
        {
            simplifiedLabel = label;
        }

        public StyleColor normalColor = new StyleColor(new Color(.56f, .56f, .56f));
        public StyleColor selectedColor = new StyleColor(new Color(1, 0.66f, .16f));
        public StyleColor hiddenColor = new StyleColor(new Color(.45f, .45f, .45f));
        public StyleColor previewColor = new StyleColor(new Color(0.78f, 01, 1));

        #endregion

        #region Methods

        #region ManageUI

        public virtual void OpenFolder()
        {
            isFoldoutOpen = true;
            FoldoutContent.style.display = DisplayStyle.Flex;
            if (openCloseBtn != null)
            {
                openCloseBtn.AddToClassList("arrowDownBck");
                openCloseBtn.RemoveFromClassList("arrowRightBck");
            }
        }

        public void CloseFolder()
        {
            isFoldoutOpen = false;
            FoldoutContent.style.display = DisplayStyle.None;
            if (openCloseBtn != null)
            {
                openCloseBtn.AddToClassList("arrowRightBck");
                openCloseBtn.RemoveFromClassList("arrowDownBck");
            }
        }

        protected abstract void BindFoldout();

        #endregion

        #endregion
    }
}

