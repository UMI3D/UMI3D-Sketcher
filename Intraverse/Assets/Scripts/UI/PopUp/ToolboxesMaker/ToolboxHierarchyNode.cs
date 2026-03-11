using DigitalTwinMaker.UI;

namespace DigitalTwinMaker.PopUp.ToolBoxesMaker
{
    /// <summary>
    /// Represents a node within the toolboxes hierarchy for a toolbox. 
    /// </summary>
    public class ToolboxHierarchyNode : ToolboxesHierarchyNode
    {
        private readonly InformationEditionToolbox toolboxInformation = new();

        public override int id { get => this.toolboxInformation.id; protected set => this.toolboxInformation.id = value; }

        public ToolboxHierarchyNode(CustomHierarchy hierarchy, string name, int id) : base(hierarchy, name, id)
        {
            this.toolboxInformation.label = name;
            this.toolboxInformation.id = id;
        }

        public ToolboxHierarchyNode(CustomHierarchy hierarchy, string name) : base(hierarchy, name, -1)
        {
            this.toolboxInformation.label = name;
            this.toolboxInformation.id = -1;
        }

        public override void SetName(string name)
        {
            base.SetName(name);
            this.toolboxInformation.label = name;
        }

        public InformationEditionToolbox GetInformation()
        {
            this.toolboxInformation.tools.Clear();

            foreach (ToolHierarchyNode toolNode in GetChildren())
            {
                this.toolboxInformation.tools.Add(toolNode.GetInformation());
            }

            return this.toolboxInformation;
        }
    }
}

