using DigitalTwinMaker.PopUp.ToolBoxesMaker;
using System;

namespace DigitalTwinMaker.ToolInspector
{
    public class EmptyToolInspector : AbstractToolInspector
    {
        public EmptyToolInspector(ToolHierarchyNode tool) : base(tool)
        {

        }

        protected override void BindUI()
        {
            // Nothing to do for this tool inspector.
        }

        protected override void SetInspector()
        {
            // Nothing to do for this tool inspector.
        }

        public override Type GetEditionToolInformationType()
        {
            return new InformationEditionTool().GetType();
        }
    }
}