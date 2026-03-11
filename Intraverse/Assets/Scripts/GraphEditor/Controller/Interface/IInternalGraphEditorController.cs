using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using System;

namespace Intraverse.GraphEditor.Controller.Interface
{
    public interface IInternalGraphEditorController : IGraphEditorController
    {
        /// <summary>
        /// Gets the service provider used to resolve application services.
        /// </summary>
        IServiceProvider ServiceProvider { get; }

        /// <summary>
        /// Raised when a <see cref="Graph"/> is deleted.
        /// </summary>
        event Action<Graph> OnGraphDeleted;

        /// <summary>
        /// Raised when a <see cref="Graph.Variables"/> is modified.
        /// </summary>
        event Action<Graph> OnGraphVariableModified;

        /// <summary>
        /// Returns if if exists, the <see cref="IGraphController"/> associated to the graph id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IGraphController GetGraphController(ulong id);

        IGraphUpdater GraphUpdater { get; }

        void CreateGraphInstance(IGraphController controller);

        void DeleteGraphInstance(IGraphController controller);

        void CreateVariableFromSave(ulong graphId, GraphVariable variable);

        #region Function
        /// <summary>
        /// Retrieves a graph function based on the specified graph and function identifiers.
        /// </summary>
        /// <param name="graphId">The unique identifier of the graph containing the function.</param>
        /// <param name="functionId">The unique identifier of the function within the graph.</param>
        /// <returns>A <see cref="GraphFunction"/> object representing the specified function within the graph. Returns <see
        /// langword="null"/> if the function does not exist in the specified graph.</returns>
        GraphFunction GetGraphFunction(ulong graphId, ulong functionId);

        /// <summary>
        /// Subscribes to notifications when a graph function changes.
        /// </summary>
        /// <param name="onGraphFunctionChanged">A callback that is invoked when a graph function changes. The callback receives the following parameters: •
        /// The ID of the graph where the change occurred. • The ID of the function that changed. • The updated
        /// GraphFunction instance representing the changed function.</param>
        void SubscribeOnGraphFunctionChanged(Action<ulong, ulong, GraphFunction> onGraphFunctionChanged);

        /// <summary>
        /// Unsubscribes a previously registered callback from receiving notifications when a graph function changes.
        /// </summary>
        /// <remarks>If the specified callback was not previously subscribed, this method has no
        /// effect.</remarks>
        /// <param name="onGraphFunctionChanged">The callback to unsubscribe. This must be the same delegate instance that was previously subscribed.</param>
        void UnSubscribeOnGraphFunctionChanged(Action<ulong, ulong, GraphFunction> onGraphFunctionChanged);

        /// <summary>
        /// Subscribes to an event that is triggered when a graph function is deleted.
        /// </summary>
        /// <param name="onVariableDeleted">A callback that is invoked when a graph function is deleted. The callback receives two parameters:        
        /// the unique identifier of the graph and the unique identifier of the deleted function.</param>
        void SubscribeOnGraphFunctionDeleted(Action<ulong, ulong> onVariableDeleted);

        /// <summary>
        /// Unsubscribes the specified callback from being invoked when a graph function is deleted.
        /// </summary>
        /// <param name="onVariableDeleted">The callback to unsubscribe. The callback takes two <see cref="ulong"/> parameters: the first represents the
        /// ID of the graph, and the second represents the ID of the deleted function.</param>
        void UnSubscribeOnGraphFunctionDeleted(Action<ulong, ulong> onVariableDeleted);
        #endregion
    }
}
