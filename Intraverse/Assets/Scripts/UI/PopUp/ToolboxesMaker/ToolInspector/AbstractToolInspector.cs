using DigitalTwinMaker.ComponentInspector;
using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ToolInspector
{
    /// <summary>
    /// This class represents the display for a tool in the toolboxes maker pop up.
    /// </summary>
    public abstract class AbstractToolInspector
    {
        #region Fields

        /// <summary>
        /// UI prefab to display the inspector associated to the tool.
        /// </summary>
        private readonly VisualTreeAsset inspectorUIPrefab;

        /// <summary>
        /// Instance of <see cref="inspectorUIPrefab"/>.
        /// </summary>
        public VisualElement inspectorUI;

        /// <summary>
        /// Node represented the node within the <see cref="ToolboxesMakerPopUp"/>.
        /// </summary>
        protected ToolHierarchyNode toolNode;

        #endregion

        #region Methods

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="tool"></param>
        public AbstractToolInspector(ToolHierarchyNode tool)
        {
            toolNode = tool;
            InformationEditionTool info = tool.GetInformation();

            if (string.IsNullOrEmpty(info.type))
                inspectorUIPrefab = ComponentInspectorManager.Instance.emptyToolUI;
            else
                inspectorUIPrefab = ComponentInspectorManager.Instance.FindToolUI(tool.GetInformation().type).inspectorUI;

            Debug.Assert(inspectorUIPrefab != null);
        }

        /// <summary>
        /// Sets inspector's values according to the tool parameters.
        /// </summary>
        protected abstract void SetInspector();

        /// <summary>
        /// Binds inspector UI to actions.
        /// </summary>
        protected abstract void BindUI();

        /// <summary>
        /// Returns the type of the JsonEntity which describes the associated tool.
        /// </summary>
        /// <returns></returns>
        public abstract System.Type GetEditionToolInformationType();

        /// <summary>
        /// Displays the tool inspector in the <see cref="ToolboxesMakerPopUp"/>.
        /// </summary>
        /// <param name="parent"></param>
        public void Display(VisualElement parent)
        {
            inspectorUI = inspectorUIPrefab.CloneTree();
            inspectorUI.Q<Foldout>("containerFoldout").text = toolNode.GetName();
            BindUI();
            parent.Add(inspectorUI);
            SetInspector();
        }

        #endregion
    }
}
