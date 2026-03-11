using DigitalTwinMaker.UI;
using System;

namespace DigitalTwinMaker.ComponentInspector
{
    /// <summary>
    /// Makes an <see cref="AbstractModifierInspector"/> draws a viewport gizmos.
    /// </summary>
    [Obsolete("Deprecated feature : will be removed in 2.11. Use Intraverse.Front.Component.AbstractComponentGizmo instead")]
    public abstract class ComponentViewportGizmoDrawer
    {
        /// <summary>
        /// Draws a viewport gizmo always visible.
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