using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    public abstract class AbstractListNode : AbstractNodeController
    {
        protected GraphAnchor listInputAnchor;

        protected GraphAnchor outputAnchor;

        public AbstractListNode(IGraphController controller) : base(controller)
        {
        }

        protected abstract override void DefineNode();

        protected abstract string GetActionName();

        protected abstract string GetActionTooltip();

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor(GetActionName())
                    .OnTrigger((_, _) => Action())
                    .Tooltip(GetActionTooltip())
                    .Build(),
                CreateValueInAnchor("List", typeof(object))
                    .OnTrigger((a, v) => SetList(a, v))
                    .OnLinkDeleted(OnListLinkRemoved)
                    .Build(out this.listInputAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.outputAnchor),
            };
        }

        protected abstract void Action();

        private void OnListLinkRemoved(GraphAnchor anchor)
        {
            this.listInputAnchor.Type = typeof(object).AssemblyQualifiedName;
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[1]);
        }

        protected bool SetList(GraphAnchor anchor, object newValue)
        {
            anchor.Value = newValue;

            if (newValue is not null)
            {
                Type valueType = newValue.GetType();

                if (typeof(IEnumerable).IsAssignableFrom(valueType) && valueType.IsGenericType)
                {
                    Type listGenericType = valueType.GetGenericArguments()[0];

                    this.listInputAnchor.Type = valueType.AssemblyQualifiedName;

                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.listInputAnchor);

                    SetListInternal(valueType, listGenericType);

                    return true;
                }
            }
            else
            {
                Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.listInputAnchor);
            }

            SetListInternal(typeof(object), typeof(object));

            this.Inputs[1].Type = typeof(object).AssemblyQualifiedName;

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.listInputAnchor);

            return false;
        }

        protected abstract void SetListInternal(Type listType, Type genericType);
    }
}