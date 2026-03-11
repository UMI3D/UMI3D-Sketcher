using System;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Contains")]
    public class ListContainsNode : AbstractListNode
    {
        public ListContainsNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Check if List contains Value.";

        protected override string GetActionName() => "";

        protected override string GetActionTooltip() => this.Node.Tooltip;

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(
                CreateValueInAnchor("Value", typeof(object))
                    .Build()
            );

            this.InternalOutputs.Add(
                CreateValueOutAnchor("Contains", typeof(bool))
                    .Tooltip("Return true if List contains Value, otherwise false")
                    .DefaultValue(false)
                    .Build());
            this.InternalOutputs.Add(
                CreateValueOutAnchor("Index", typeof(int))
                    .Tooltip("If list contains value, return its index inside the list, otherwise -1")
                    .DefaultValue(-1)
                    .Build());
        }

        protected override void Action()
        {
            try
            {
                Type type = Type.GetType(this.Inputs[1].Type);

                bool isValid = type is not null;

                if (isValid)
                    isValid = this.Inputs[1].Value is IList && type.IsGenericType;

                if (isValid)
                    isValid = type.GetGenericArguments()[0].IsAssignableFrom(this.Inputs[2].Value?.GetType());

                if (isValid)
                {
                    this.Outputs[1].Value = (this.Inputs[1].Value as IList).Contains(this.Inputs[2].Value);
                    this.Outputs[2].Value = (this.Inputs[1].Value as IList).IndexOf(this.Inputs[2].Value);
                }
                else
                {
                    this.Outputs[1].Value = false;
                    this.Outputs[2].Value = -1;
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        protected override void SetListInternal(Type listType, Type genericType)
        {
            this.Inputs[2].Type = listType.AssemblyQualifiedName;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
        }
    }
}
