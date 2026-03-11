using System;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Common.Model
{
    public class GraphFunction : GraphNamedEntity
    {
        public List<(Type valueType, string name)> awaitedInputValues;
        public List<(Type valueType, string name)> awaitedOutputValues;

        public GraphFunction()
        {
            this.awaitedInputValues = new List<(Type valueType, string name)>();
            this.awaitedOutputValues = new List<(Type valueType, string name)>();
        }

        public GraphFunction(GraphFunction copy) : base(copy)
        {
        }

        /// <inheritdoc/>
        public override bool ContentEquals(GraphEntity other)
        {
            if (other is not GraphFunction otherFunction)
                return false;

            if (base.ContentEquals(other))
            {
                if (!ContentEqualsList(this.awaitedInputValues, otherFunction.awaitedInputValues))
                    return false;

                if (!ContentEqualsList(this.awaitedOutputValues, otherFunction.awaitedOutputValues))
                    return false;

                return true;
            }
            else
                return false;
        }

        /// <summary>
        /// Sub method to compare to lists of (Type valueType, string name)
        /// <returns></returns>
        bool ContentEqualsList(List<(Type valueType, string name)> a, List<(Type valueType, string name)> b)
        {
            if (a.Count != b.Count)
                return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i].valueType != b[i].valueType || a[i].name != b[i].name)
                    return false;
            }

            return true;
        }

        public override void SetFrom(GraphNamedEntity other)
        {
            base.SetFrom(other);

            if (other is not GraphFunction otherVariable)
                return;

            this.awaitedInputValues = new List<(Type valueType, string name)>(otherVariable.awaitedInputValues);
            this.awaitedOutputValues = new List<(Type valueType, string name)>(otherVariable.awaitedOutputValues);
        }
    }
}

