using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Get Element At")]
    [NodeFilters(NodeFilters.CORE)]
    public class ListGetElementAtNode : AbstractNodeController
    {
        private GraphAnchor resOutAnchor;

        public ListGetElementAtNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Returns the element at a specified index in a list.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("List", typeof(object))
                    .Tooltip("List")
                    .OnTrigger(SetList)
                    .Build(),
                CreateValueInAnchor("Index", typeof(int))
                    .Tooltip("Index in a the list")
                    .OnTrigger(SetIndex)
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Element", typeof(object))
                    .Tooltip("Element found")
                    .Build(out this.resOutAnchor)
            };
        }

        private void SetList(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            if (value is null)
            {
                this.resOutAnchor.Type = typeof(object).AssemblyQualifiedName;
                NotifyViewSetEntity(this.resOutAnchor);
                return;
            }

            Type valueType = value.GetType();

            if (typeof(IEnumerable).IsAssignableFrom(valueType) && valueType.IsGenericType)
            {
                this.resOutAnchor.Type = valueType.GetGenericArguments()[0].AssemblyQualifiedName;
            }
            else if (valueType.IsArray)
            {
                this.resOutAnchor.Type = valueType.GetElementType().AssemblyQualifiedName;
            }
            else
            {
                this.resOutAnchor.Type = valueType.AssemblyQualifiedName;
                this.GraphController.Logger.LogError($"[List : Get Element At] object linked is not a list : {valueType}");
            }

            NotifyViewSetEntity(this.resOutAnchor);

            GetElementAt();
        }

        private void SetIndex(GraphAnchor anchor, object value)
        {
            int index = GraphObjectConverter.TryConvert<int>(value);
            anchor.Value = index;

            GetElementAt();
        }

        private void GetElementAt()
        {
            IEnumerable enumerable = this.Inputs[0].TryConvertValue<IEnumerable>();
            int index = this.Inputs[1].TryConvertValue<int>();

            if (enumerable is null || index < 0)
            {
                this.resOutAnchor.Value = null;
                return;
            }

            int i = 0;

            object found = null;

            foreach (object item in enumerable)
            {
                if (i == index)
                {
                    found = item;
                    break;
                }

                i++;
            }

            this.resOutAnchor.Value = found;
        }
    }
}