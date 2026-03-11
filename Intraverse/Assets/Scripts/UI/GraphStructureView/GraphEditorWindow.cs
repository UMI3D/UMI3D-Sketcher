using DigitalTwinMaker.UI;
using dtm.graphview.manipulator;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview
{
    /// <summary>
    /// Base class to display and edit <see cref="GraphView"/>
    /// </summary>
    public class GraphEditorWindow : AbstractEditorWindow
    {

        #region Fieds

        public static GraphEditorWindow Instance;

        #region UI

        public Color lineGridColor;

        public Color caseGridColor;

        public VisualElement viewport;

        protected ContentZoomer zoomer;

        public VisualElement viewportTab;

        public Dictionary<GraphView, Button> graphTabs = new Dictionary<GraphView, Button>();

        /// <summary>
        /// Gets current zoom of the window.
        /// </summary>
        public float Zoom => zoomer == null ? 1 : zoomer.Zoom;

        #endregion

        #region Data

        /// <summary>
        /// List of all graph for the project.
        /// </summary>
        protected Dictionary<ulong, GraphView> graphs = new Dictionary<ulong, GraphView>();

        /// <summary>
        /// Gets current graph displayed.
        /// </summary>
        public GraphView CurrentGraphDisplayed { get; protected set; }

        /// <summary>
        /// Gets all current selected nodes.
        /// </summary>
        public List<AbstractGraphNodeView> selectedNodes = new List<AbstractGraphNodeView>();

        #endregion

        #endregion

        #region Methods

        #region MonoBehaviour callbacks

        protected virtual void Awake()
        {
            if (Instance != null)
            {
                Debug.LogError("Only one ProcessEditorWindow can exist in the scene");
            }

            Instance = this;
        }

        #endregion

        /// <summary>
        /// Binds the whole UI of the window.
        /// </summary>
        protected override void BindUI()
        {
            viewport = window.Q<VisualElement>("viewport");
            Debug.Assert(viewport != null);
            zoomer = new ContentZoomer();
            viewport.AddManipulator(zoomer);
        }

        public GraphView GetGraph(ulong id)
        {
            if (graphs.ContainsKey(id))
                return graphs[id];
            else
                return null;
        }

        #region Window methods

        public IEnumerator CenterViewCoroutine()
        {
            yield return null;
            CenterView();
        }

        public void CenterView()
        {
            if (CurrentGraphDisplayed != null)
            {
                VisualElement container = CurrentGraphDisplayed.Container;
                Vector2 worldContainerCenter = container.LocalToWorld(new Vector2(container.layout.width / 2, container.layout.height / 2));
                Vector2 worlViewportCenter = viewport.LocalToWorld(new Vector2(viewport.layout.width / 2, viewport.layout.height / 2));

                Vector2 offset = worlViewportCenter - worldContainerCenter;

                container.SetPosition(new Vector2(container.resolvedStyle.left, container.resolvedStyle.top) + offset);
            }
        }

        #endregion

        #endregion
    }
}
