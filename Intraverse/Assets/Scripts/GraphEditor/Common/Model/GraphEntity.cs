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
    }
}

