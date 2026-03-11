using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Clear")]
    public class ListClearNode : AbstractListNode
    {
        private GraphAnchor listOutAnchor;

        public ListClearNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalOutputs.Add(CreateValueOutAnchor("Empty list", typeof(IEnumerable)).Build(out this.listOutAnchor));
        }

        protected override void Action()
        {
            try
            {
                Type type = Type.GetType(this.listInputAnchor.Type);

                bool isValid = type is not null;

                if (type == typeof(object))
                    type = typeof(IEnumerable<object>);

                if (isValid && this.listInputAnchor.Value != null)
                    isValid = this.listInputAnchor.Value is IEnumerable && type.IsGenericType;

                if (isValid)
                {
                    this.listOutAnchor.Value = GraphObjectConverter.CreateListFromType(type.GetGenericArguments()[0]);
                }
                else
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogError($"{GetType().Name} Don't {GetActionName()} because input is not a list, it's a {type}");
#endif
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

        protected override void DefineNode() { }

        protected override string GetActionName() => "Clear";

        protected override string GetActionTooltip() => "Return an empty list from an input list";

        protected override void SetListInternal(Type listType, Type genericType)
        {
            this.listOutAnchor.Type = listType.AssemblyQualifiedName;

            if (this.listOutAnchor.Value is null)
                this.listOutAnchor.Value = GraphObjectConverter.CreateListFromType(genericType);

            NotifyViewSetEntity(this.listOutAnchor);
        }
    }
}