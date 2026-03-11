using Intraverse.GraphEditor.Common;
using System;
using System.Collections;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public abstract class AbstractModifyListNode : AbstractListNode
    {

        protected AbstractModifyListNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(
                CreateValueInAnchor("Value", typeof(object))
                    .Tooltip(GetValueTooltip())
                    .Build()
            );

            this.InternalOutputs.Add(
                CreateValueOutAnchor("Result", typeof(IEnumerable))
                    .Tooltip(GetResultValueTooltip())
                    .Build()
            );
        }

        protected abstract string GetValueTooltip();

        protected abstract string GetResultValueTooltip();

        protected override void Action()
        {
            try
            {
                Type type = Type.GetType(this.listInputAnchor.Type);

                bool isValid = type is not null;

                if (isValid)
                    isValid = this.listInputAnchor.Value is IEnumerable && type.IsGenericType;

                if (isValid)
                    isValid = type.GetGenericArguments()[0].IsAssignableFrom(this.Inputs[2].Value?.GetType());

                if (isValid || this.Inputs[2].Value is null)
                {
                    // 1. Create a new list
                    IList list = GraphObjectConverter.CreateListFromType(type.GetGenericArguments()[0]);

                    // 2. Copy all existing value
                    foreach (object item in this.Inputs[1].Value as IEnumerable)
                        list.Add(item);

                    // 3. Modify
                    if (this.Inputs[2].Value is not null)
                        ActionInternal(list, this.Inputs[2].Value);

                    this.Outputs[1].Value = list;
                }
                else
                {
                    UnityEngine.Debug.LogError($"{GetType().Name} Don't {GetActionName()} because input is not a list, it's a {type} and {this.Inputs[2].Value?.GetType()} vs {type.GetGenericArguments().FirstOrDefault()}");
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        /// <summary>
        /// Modifies list with value.
        /// </summary>
        /// <param name="list"></param>
        /// <param name="value"></param>
        protected abstract void ActionInternal(IList list, object value);

        protected override void SetListInternal(Type listType, Type genericType)
        {
            this.Inputs[2].Type = genericType.AssemblyQualifiedName;
            this.Outputs[1].Type = listType.AssemblyQualifiedName;

            if (this.Outputs[1].Value is null)
                this.Outputs[1].Value = GraphObjectConverter.CreateListFromType(genericType);

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[1]);
        }
    }
}