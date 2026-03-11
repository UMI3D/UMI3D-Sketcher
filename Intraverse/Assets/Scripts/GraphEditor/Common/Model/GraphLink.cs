namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Base model for a link between two <see cref="GraphAnchor"/>.
    /// </summary>
    public class GraphLink : GraphEntity
    {
        /// <summary>
        /// Id of the first <see cref="GraphAnchor"/>.
        /// </summary>
        public ulong From { get; set; }

        /// <summary>
        /// Id of the second <see cref="GraphAnchor"/>.
        /// </summary>
        public ulong To { get; set; }

        /// <summary>
        /// Determine if the link is displayed as a curve or a line.
        /// </summary>
        public bool IsDisplayedAsLine { get; set; } = false;

        public GraphLink() : base()
        {
        }

        public GraphLink(GraphLink other) : base(other)
        {
            SetContentFrom(other);
        }

        public void SetContentFrom(GraphLink other)
        {
            this.From = other.From;
            this.To = other.To;
            this.IsDisplayedAsLine = other.IsDisplayedAsLine;
        }

        public override bool ContentEquals(GraphEntity other)
        {
            if (!base.ContentEquals(other)) return false;

            if (other is not GraphLink otherLink) return false;

            if (this.To != otherLink.To) return false;
            else if (this.From != otherLink.From) return false;
            else if (this.IsDisplayedAsLine != otherLink.IsDisplayedAsLine) return false;

            return true;
        }
    }
}