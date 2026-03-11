namespace dtm.process.view.nodes
{
    /// <summary>
    /// Interface for all <see cref="AbstractProcessNodeView"/> nodes which can be edited via the graph inspector.
    /// </summary>
    public interface IEditableInInspector
    {
        /// <summary>
        /// Inspector UI.
        /// </summary>
        UnityEngine.UIElements.VisualTreeAsset InspectorTreeAsset { get; set; }

        /// <summary>
        /// Binds the <see cref="AbstractProcessNodeView"/> data with the UI (<see cref="InspectorTreeAsset"/>).
        /// </summary>
        /// <param name="inspectorElement"></param>
        void BindInspectorElementToData(UnityEngine.UIElements.VisualElement inspectorElement);
    }

}
