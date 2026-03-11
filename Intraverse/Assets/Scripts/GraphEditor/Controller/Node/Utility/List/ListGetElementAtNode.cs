using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Get Element At")]
    public class ListGetElementAtNode : AbstractNodeController
    {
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
                    .Build()
            };
        }

        private void SetList(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            if (value is null)
            {
                this.Outputs[0].Type = typeof(object).AssemblyQualifiedName;
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);
                return;
            }

            Type valueType = value.GetType();

            if (typeof(IEnumerable).IsAssignableFrom(valueType) && valueType.IsGenericType)
            {
                this.Outputs[0].Type = valueType.AssemblyQualifiedName;
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[0]);
            }
            else
            {
                UnityEngine.Debug.Log($"[List : Get Element At] object linked is not a list : {valueType}");
            }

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
                this.Outputs[0].Value = null;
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

            this.Outputs[0].Value = found;
        }
    }
}