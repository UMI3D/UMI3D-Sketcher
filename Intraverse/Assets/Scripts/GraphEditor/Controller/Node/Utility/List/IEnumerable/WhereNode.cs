namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{

    [NodeLabel("Utility/List/Where")]
    public class WhereNode : IEnumerableNode
    {
        int acceptId;

        public WhereNode(IGraphController controller) : base(controller)
        { }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.acceptId = this.InternalInputs.Count;

            this.InternalInputs.Add(CreateValueInAnchor("Accept", typeof(bool))
                .Tooltip("State if the current element should be added to the computed list. This need to be set before the Step input is triggered")
                .Build());
        }

        protected override void DefineNode()
        {
            base.DefineNode();
            this.Node.Tooltip = "Filters a sequence of values based on a predicate.";
        }

        protected override bool Predicate(object obj) => this.Inputs[this.acceptId].TryConvertValue<bool>();

    }
}