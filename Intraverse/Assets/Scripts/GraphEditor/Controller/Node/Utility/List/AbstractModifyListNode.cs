using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public abstract class AbstractModifyListNode : AbstractListNode
    {

        private GraphAnchor valueInAnchor, resultOutAnchor;

        protected AbstractModifyListNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(
                CreateValueInAnchor("Value", typeof(object))
                    .Tooltip(GetValueTooltip())
                    .Build(out this.valueInAnchor)
            );

            this.InternalOutputs.Add(
                CreateValueOutAnchor("Result", typeof(IEnumerable))
                    .Tooltip(GetResultValueTooltip())
                    .Build(out this.resultOutAnchor)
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

                if (type == typeof(object))
                    type = typeof(IEnumerable<object>);

                if (isValid)
                    isValid = (this.listInputAnchor.Value is IEnumerable && type.IsGenericType) || this.listInputAnchor.Value == null;

                if (isValid && this.valueInAnchor.Value != null)
                {
                    isValid = GraphObjectConverter.AreTypesCompatible(this.valueInAnchor.Value.GetType(), type.GetGenericArguments()[0], true);
                }

                if (isValid || this.valueInAnchor.Value is null)
                {
                    // 1. Create a new list
                    IList list = GraphObjectConverter.CreateListFromType(type.GetGenericArguments()[0]);

                    // 2. Copy all existing value
                    if (this.Inputs[1].Value is IEnumerable enumerable)
                    {
                        foreach (object item in enumerable)
                            list.Add(item);
                    }

                    // 3. Modify
                    if (this.valueInAnchor.Value is not null)
                        ActionInternal(list, GraphObjectConverter.TryConvertFromType(type.GetGenericArguments()[0], this.valueInAnchor.Value));

                    this.resultOutAnchor.Value = list;
                }
                else
                {
                    string error = $"{GetType().Name} Don't {GetActionName().ToLower()} because input is not a list, it's a {type} or the value type : {this.valueInAnchor.Value?.GetType()} and the list value type {type.GetGenericArguments().FirstOrDefault()} are not compatible.";
                    this.GraphController.Logger.LogError(error, false);
                }
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogError(ex);
#endif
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
            Type previousOutputType = Type.GetType(this.Outputs[1].Type);

            this.valueInAnchor.Type = genericType.AssemblyQualifiedName;
            this.Outputs[1].Type = listType.AssemblyQualifiedName;

            if (this.Outputs[1].Value is null || previousOutputType != listType)
                this.Outputs[1].Value = GraphObjectConverter.CreateListFromType(genericType);

            NotifyViewSetEntity(this.valueInAnchor);
            NotifyViewSetEntity(this.Outputs[1]);
        }
    }
}