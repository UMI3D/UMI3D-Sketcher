using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.UtilityList;
using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Debug
{
    [NodeLabel("Debug/Debug Log")]
    public class DebugNode : AbstractNodeController
    {
        public DebugNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Log object input in Sketcher console each time object changes.\nUse Flow Debug to log only when you want.";

        protected override void DefineInputsAndOutputs()
        {
            var linker = new ElementLinker(this, 0, null);
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Object", typeof(object))
                    .ValueDisplayed()
                    .Tooltip("Object to log")
                    .DefaultValue(null)
                    .OnTrigger(OnTrigger)
                    .CanLink(linker.CanLink)
                    .OnLinkCreate(linker.OnLinkCreated)
                    .OnLinkDeleted(linker.OnLinkDeleted)
                    .Build(),
            };

            this.InternalOutputs = new();
        }

        protected virtual void OnTrigger(GraphAnchor anchor, object value)
        {
            if (anchor.Links.Count > 0)
                FlowDebugNode.Log(value);

            anchor.Value = value;
        }
    }
}