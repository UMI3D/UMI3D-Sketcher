using DigitalTwinMaker.DragAndDrop;
using DigitalTwinMaker.UI;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.PopUp.ToolBoxesMaker
{
    /// <summary>
    /// Represents a node within the toolboxes hierarchy : it could be a toolbox (ToolboxHierarchyNode) or a tool (ToolHierarchyNode).
    /// </summary>
    public abstract class ToolboxesHierarchyNode : HierarchyNode
    {
        public readonly Manipulator dropManipulator;

        public abstract int id
        {
            get; protected set;
        }

        public ToolboxesHierarchyNode(CustomHierarchy hierarchy, string name, int id) : base(hierarchy, name)
        {
            this.dropManipulator = new DropManipulator(DragType.ToolboxesMakerHierarchyReoganization, DragType.ToolboxesMakerAddTool);
            this.id = id;
        }

        public override bool IsHidden()
        {
            return false;
        }

        public override void ToggleHide()
        {
        }
    }
}