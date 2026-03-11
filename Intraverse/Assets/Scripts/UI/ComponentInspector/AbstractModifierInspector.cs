using DigitalTwinMaker.Scene;
using DigitalTwinMaker.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public abstract class AbstractModifierInspector
    {
        #region Fields

        /// <summary>
        /// Class which represents each component (standart component or material) for its display in the inspector.
        /// </summary>
        /// 
        protected string label;

        /// <summary>
        /// List of components which use this AbstractComponentInspector to display their data.
        /// </summary>
        public List<AbstractComponent> Components { get; protected set; }

        /// <summary>
        /// UI Prefab used to create <see cref="inspectorUi"/>. 
        /// </summary>
        protected VisualTreeAsset inspectorUiPrefab;

        /// <summary>
        /// Instance of <see cref="inspectorUiPrefab"/> to draw an inspector.
        /// </summary>
        protected VisualElement inspectorUi;

        #endregion

        #region Methods

        public AbstractModifierInspector(string componentLabel, string type, List<AbstractComponent> components)
        {
            this.inspectorUiPrefab = ComponentInspectorManager.Instance.FindComponentsUI(type).inspectorUI
                                  ?? ComponentInspectorManager.Instance.FindComponentsUI(type.Split('.').Last()).inspectorUI;

            Debug.Assert(inspectorUiPrefab != null, $"No inspector UI found for {componentLabel} {type} {components?.Count}");
            Components = new List<AbstractComponent>(components);
            label = componentLabel;
        }

        /// <summary>
        /// Create a new UI, add it to the inspector and uodate the data.
        /// </summary>
        /// <param name="parent"></param>
        public virtual void Display(VisualElement parent)
        {
            inspectorUi = inspectorUiPrefab.CloneTree();
            inspectorUi.Q<Foldout>().text = label;
            BindUI();
            UpdateUI();
            parent.Add(inspectorUi);
        }

        /// <summary>
        /// Hide the component from the inspector.
        /// </summary>
        public virtual void Hide()
        {
            UIManager.Instance.inputBeingModified.Clear();
            inspectorUi.RemoveFromHierarchy();
        }

        /// <summary>
        /// Binds UI elements to actions.
        /// </summary>
        public abstract void BindUI();

        /// <summary>
        /// Updates inspectors data.
        /// </summary>
        public abstract void UpdateUI();

        /// <summary>
        /// Returns inspector name.
        /// </summary>
        /// <returns></returns>
        public string GetName()
        {
            return label;
        }

        #endregion
    }
}