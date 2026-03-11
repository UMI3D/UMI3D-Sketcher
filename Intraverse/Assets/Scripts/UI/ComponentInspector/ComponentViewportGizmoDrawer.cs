using DigitalTwinMaker.UI;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Makes an <see cref="AbstractModifierInspector"/> draws a viewport gizmos.
    /// </summary>
    public abstract class ComponentViewportGizmoDrawer
    {
        /// <summary>
        /// Draws a viewport gizmo always visable.
        /// </summary>
        public abstract void DrawSceneGizmo();

        /// <summary>
        /// Updates component data.
        /// </summary>
        /// <param name="message"></param>
        public abstract void UpdateData(AssetGraphPanel panel, AbstractComponentMessage message);

        /// <summary>
        /// Clears data if needed.
        /// </summary>
        public abstract void Clear();
    }
}