namespace dtm.process
{
    /// <summary>
    /// An attribute to set a graph name and its category.
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public class NodeLabel : System.Attribute
    {
        public string label;

        public NodeLabel(string label)
        {
            this.label = label;
        }
    }
}

