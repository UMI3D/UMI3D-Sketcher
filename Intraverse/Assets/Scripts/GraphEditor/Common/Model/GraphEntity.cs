namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for all <see cref="GraphEntity"/>.
    /// </summary>
    [System.Serializable]
    public class GraphEntity
    {
        public ulong Id { get; set; }

        public GraphEntity()
        {

        }

        public GraphEntity(GraphEntity copy)
        {
            this.Id = copy.Id;
        }

        /// <summary>
        /// Checks if two entities have the same content (all fields are compared except Id).
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public virtual bool ContentEquals(GraphEntity other)
        {
            return true;
        }
    }
}

