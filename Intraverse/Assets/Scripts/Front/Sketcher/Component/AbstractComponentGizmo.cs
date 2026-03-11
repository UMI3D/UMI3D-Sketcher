using DigitalTwinMaker.UI;

namespace Intraverse.Front.Component
{
    public abstract class AbstractComponentGizmo
    {
        public const string EXTENSION_NAME = "ViewportGizmoDrawer";

        #region Fields

        /// <summary>
        /// Asset which has the component
        /// </summary>
        public AssetGraphPanel Asset { get; }

        /// <summary>
        /// Associated component id.
        /// </summary>
        public int ComponentId { get; }

        #endregion

        #region Methods

        protected internal AbstractComponentGizmo(AssetGraphPanel asset, int componentId)
        {
            this.Asset = asset;
            this.ComponentId = componentId;

            GizmoDrawer.RegisterGizmo(this);

            try
            {
                Init();
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"{GetType().Name} error on init");
                UnityEngine.Debug.LogException(ex);
            }
        }

        /// <summary>
        /// Called when the associated object is created.
        /// </summary>
        protected internal virtual void Init()
        {
        }

        /// <summary>
        /// Called when the associated object is destroyed.
        /// </summary>
        internal void Delete()
        {
            GizmoDrawer.UnregisterGizmo(this);

            try
            {
                Clear();
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"{GetType().Name} error on clear");
                UnityEngine.Debug.LogException(ex);
            }
        }

        protected internal virtual void Clear()
        {

        }

        /// <summary>
        /// Call each frame while the asset is living.
        /// </summary>
        protected internal virtual void DrawGizmo()
        {
        }

        /// <summary>
        /// Call each frame while the asset is selected.
        /// </summary>
        protected internal virtual void DrawGizmoSelected()
        {

        }

        /// <summary>
        /// Called when associated component changed.
        /// </summary>
        /// <param name="componentDescription"></param>
        protected internal virtual void OnComponentDataChanged(AbstractComponentMessage componentDescription)
        {
        }

        #endregion
    }
}
