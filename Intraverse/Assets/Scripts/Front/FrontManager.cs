using Intraverse.Common.Logging;
using Intraverse.Front.Sketcher;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Front
{
    /// <summary>
    /// Entry point of the front end.
    /// </summary>
    public class FrontManager : MonoBehaviour
    {
        #region Fields

        [SerializeField]
        private UIDocument document;

        [SerializeField]
        private SketcherView sketcherView;

        private IGenericLogger logger;

        #endregion

        #region Methods

        private void Start()
        {
            Debug.Assert(this.document != null, "Document must not be null");
            Debug.Assert(this.sketcherView != null, "SketcherView must not be null");

            this.logger = new FrontLogger();
            this.sketcherView.Init(this.logger);
        }

        private void OnDestroy()
        {
            this.sketcherView?.Dispose();
        }

        #endregion
    }
}
