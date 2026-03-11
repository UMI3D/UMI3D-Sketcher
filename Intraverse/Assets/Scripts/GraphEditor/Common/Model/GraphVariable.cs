using Intraverse.GraphEditor.Common.Interface;

namespace Intraverse.GraphEditor.Common.Model
{
    public class GraphVariable : GraphNamedEntity
    {
        public GraphVariableType GraphVariableType { get; set; }

        /// <summary>
        /// If true, can be deleted or edited.
        /// </summary>
        public bool Editable { get; set; } = true;

        /// <summary>
        /// If true, it value can be set when the application is launched.
        /// </summary>
        public bool IsLaunchParameter { get; set; } = false;

        public GraphVariable() { }

        public GraphVariable(GraphVariable copy) : base(copy)
        {
        }

        public override bool ContentEquals(GraphEntity other)
        {
            if (other is not GraphVariable otherVariable)
                return false;

            if (base.ContentEquals(other))
            {
                if (this.GraphVariableType != otherVariable.GraphVariableType)
                    return false;
                else if (this.Editable != otherVariable.Editable)
                    return false;
                else if (this.IsLaunchParameter != otherVariable.IsLaunchParameter)
                    return false;

                return true;
            }
            else
                return false;
        }

        public override void SetFrom(GraphNamedEntity other)
        {
            base.SetFrom(other);

            if (other is not GraphVariable otherVariable)
                return;

            this.GraphVariableType = otherVariable.GraphVariableType;
            this.Editable = otherVariable.Editable;
            this.IsLaunchParameter = otherVariable.IsLaunchParameter;
        }
    }
}

