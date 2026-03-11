using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeLabel("Utility/List/List : Remove At")]
    public class ListRemoveAtNode : AbstractListNode
    {
        private GraphAnchor indexInputAnchor;

        private GraphAnchor resultOutputAnchor;

        public ListRemoveAtNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Return list created from input List without element at Index. Do not modify the input list.";
        }

        protected override string GetActionName() => "Remove At";

        protected override string GetActionTooltip() => "Remove element at index";

        protected override void DefineInputsAndOutputs()
        {
            base.DefineInputsAndOutputs();

            this.InternalInputs.Add(CreateValueInAnchor("Index", typeof(int))
                    .Tooltip("Index to remove. Must be in range [0, list length [")
                    .ValueInteractable()
                    .Build(out this.indexInputAnchor));

            this.InternalOutputs.Add(
                CreateValueOutAnchor("Result", typeof(IEnumerable))
                    .Tooltip("List without element at index")
                    .Build(out this.resultOutputAnchor)
            );
        }

        protected override void Action()
        {
            try
            {
                Type type = Type.GetType(this.listInputAnchor.Type);

                bool isValid = type is not null;

                if (isValid)
                    isValid = this.listInputAnchor.Value is IEnumerable && type.IsGenericType;

                int index = GraphObjectConverter.TryConvert<int>(this.indexInputAnchor.Value);

                if (isValid)
                {
                    // 1. Create a new list
                    IList list = GraphObjectConverter.CreateListFromType(type.GetGenericArguments()[0]);

                    // 2. Copy all existing value
                    foreach (object item in this.listInputAnchor.Value as IEnumerable)
                        list.Add(item);

                    // 3. Modify
                    if (index >= 0 && index < list.Count)
                    {
                        list.RemoveAt(index);
                    }
                    else
                    {
                        this.GraphController.Logger.LogError($"[List : Remove At] : index out of range {index}");
                    }

                    this.resultOutputAnchor.Value = list;
                }
                else
                {
#if UNITY_REFERENCES
                    UnityEngine.Debug.LogError($"{GetType().Name} Don't {GetActionName()} because input is not a list, it's a {type} and  {this.Inputs[2].Value?.GetType()} vs {type.GetGenericArguments()[0]}");
#endif
                }
            }
            catch (Exception ex)
            {
#if UNITY_REFERENCES
                UnityEngine.Debug.LogError(ex);
#endif
            }

            this.outputAnchor.TriggerObservers();
        }

        protected override void SetListInternal(Type listType, Type genericType)
        {
            this.resultOutputAnchor.Type = listType.AssemblyQualifiedName;

            if (this.resultOutputAnchor.Value is null)
                this.resultOutputAnchor.Value = GraphObjectConverter.CreateListFromType(genericType);
        }
    }
}