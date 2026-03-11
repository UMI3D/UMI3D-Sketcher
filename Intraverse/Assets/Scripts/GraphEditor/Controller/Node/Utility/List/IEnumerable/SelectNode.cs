namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/Select")]
    public class SelectNode : IEnumerableNode
    {
        protected Linker elementlinker;
        int newElementId;

        public SelectNode(IGraphController controller) : base(controller)
        { }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();
            this.newElementId = this.InternalInputs.Count;
            this.elementlinker = new ElementLinker(this, this.newElementId, null);

            this.InternalInputs.Add(CreateValueInAnchor("New Element", typeof(object))
                    .Tooltip("Element to replace the current element with. This need to be set before the Step input is triggered")
                    .CanLink(this.elementlinker.CanLink)
                    .OnLinkCreate(this.elementlinker.OnLinkCreated)
                    .OnLinkDeleted(this.elementlinker.OnLinkDeleted)
                .Build());

            this.elementlinker.anchorSetters.Add(new ListAnchorSetter(this, this.InternalOutputs[1]));

            this.linker.anchorSetters.Clear();
            this.linker.anchorSetters.Add(new AnchorSetter(this, this.InternalOutputs[3]));
        }

        protected override object Cast(object obj) => this.Inputs[this.newElementId].Value;
        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Project each element of a list to a new form.";
        }
    }
}