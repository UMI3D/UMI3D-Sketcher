using Intraverse.GraphEditor.Common.Model;

namespace Intraverse.GraphEditor.View
{
    public interface IGraphEntityView
    {
        /// <summary>
        /// Updates view with new entity model.
        /// </summary>
        /// <param name="entity"></param>
        void SetData(GraphEntity entity);

        /// <summary>
        /// Clears view when associated <see cref="GraphEntity"/> is deleted.
        /// </summary>
        void Delete();

        /// <summary>
        /// Id of associated entity.
        /// </summary>
        ulong Id { get; }
    }
}
