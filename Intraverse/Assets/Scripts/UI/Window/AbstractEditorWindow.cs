using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    /// <summary>
    /// Class to display a window in the Sketcher.
    /// </summary>
    public abstract class AbstractEditorWindow : MonoBehaviour
    {
        #region Fields

        public UIDocument document;

        public VisualTreeAsset assetTreeAsset;

        public VisualElement window;

        [SerializeField]
        [Tooltip("Name of the uxml tag where this window will be added.")]
        private string tagNameOfWindowParent;

        private VisualElement parent;

        /// <summary>
        /// Is this window displayed.
        /// </summary>
        public bool IsWindowDisplayed { get; private set; } = false;

        /// <summary>
        /// Opens the window in the Sketcher.
        /// </summary>
        public virtual void OpenWindow()
        {
            if (!IsWindowDisplayed)
            {
                IsWindowDisplayed = true;
                UIManager.Instance.IsSceneEditorDisplayed = false;
                parent.Add(window);
                window.StretchToParentSize();
                window.style.position = Position.Absolute;
            }
        }

        /// <summary>
        /// Closes window.
        /// </summary>
        public virtual void CloseWindow()
        {
            if (IsWindowDisplayed)
            {
                IsWindowDisplayed = false;
                UIManager.Instance.IsSceneEditorDisplayed = true;
                window.RemoveFromHierarchy();
            }
        }

        protected virtual void Start()
        {
            Debug.Assert(assetTreeAsset != null);
            window = assetTreeAsset.Instantiate();

            Debug.Assert(!string.IsNullOrEmpty(tagNameOfWindowParent));

            parent = document.rootVisualElement.Q<VisualElement>(tagNameOfWindowParent);
            Debug.Assert(parent != null);

            BindUI();

            RegisterEvents();
        }

        protected void OnDestroy()
        {
            UnRegisterEvents();
        }

        #endregion

        /// <summary>
        /// Binds the whole UI of the window.
        /// </summary>
        protected abstract void BindUI();

        /// <summary>
        /// Registers to all events required to make this window works.
        /// </summary>
        protected virtual void RegisterEvents()
        {

        }

        /// <summary>
        /// Unregisters all events registered in <see cref="RegisterEvents"/>.
        /// </summary>
        protected virtual void UnRegisterEvents()
        {

        }
    }

}
