using DigitalTwinMaker.Scene;
using System.Collections.Generic;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentDesignReviewInspector : ComponentToolBoxInspector
    {
        public ComponentDesignReviewInspector(string label, string type, List<AbstractComponent> components) : base(label, type, components)
        {
        }
    }
}