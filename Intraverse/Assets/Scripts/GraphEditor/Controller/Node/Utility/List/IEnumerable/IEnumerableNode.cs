using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Intraverse.GraphEditor.Controller.Node.UtilityList
{
    [NodeFilters(NodeFilters.CORE)]
    public abstract class IEnumerableNode : AbstractNodeController
    {
        protected Linker linker;

        public IEnumerableNode(IGraphController controller) : base(controller)
        { }

        protected override void DefineInputsAndOutputs()
        {
            this.linker = CreateListLinker();

            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Compute").OnTrigger(OnTrigger).Build(),
                CreateValueInAnchor("List",typeof(IEnumerable))
                    .Tooltip("List to be handle")
                    .CanLink(this.linker.CanLink)
                    .OnLinkCreate(this.linker.OnLinkCreated)
                    .OnLinkDeleted(this.linker.OnLinkDeleted)
                    .Build(),
                CreateTriggerInAnchor("Step").Tooltip("Need to be triggered at the end of each step").OnTrigger(OnTriggerEndStep).Separator().Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Tooltip("Triggered when all the step are completed and the List Output is computed")
                    .Build(),
                CreateValueOutAnchor("List",typeof(IEnumerable<Task>))
                    .Tooltip("Computed List")
                    .Build(),
                CreateTriggerOutAnchor("Step")
                    .Tooltip("Is triggered each step after the setting of the Element and the Index anchor")
                    .Separator()
                    .Build(),
                CreateValueOutAnchor("Element", typeof(object))
                    .Tooltip("Element to be handle at this step")
                    .Build(),
                CreateValueOutAnchor("Index", typeof(int))
                    .Tooltip("index of the Element to be handle at this step")
                    .Build()
            };

            this.linker.anchorSetters.Add(new AnchorSetter(this, this.InternalOutputs[3]));
            this.linker.anchorSetters.Add(new ListAnchorSetter(this, this.InternalOutputs[1]));
        }

        protected virtual void OnTriggerEndStep(GraphAnchor anchor, object arg2)
        {
            this.wait = false;
        }

        protected async virtual void OnTrigger(GraphAnchor anchor, object arg2)
        {
            IEnumerable list = this.Inputs[1].TryConvertValue<IEnumerable>();
            if (list is not null)
                this.Outputs[1].Value = await IConvert(list);
            else
                this.Outputs[1].Value = null;

            this.Outputs[0].TriggerObservers();
        }

        bool wait = false;

        protected virtual async Task<IEnumerable<object>> IConvert(IEnumerable ie)
        {
            if (ie is null)
                return null;

            int i = 0;

            List<object> list = new();

            foreach (object obj in ie)
            {
                object result = await ConvertToTask(obj, i);
                if (Predicate(result))
                    list.Add(result);
                i++;
            }

            return list;
        }

        protected virtual bool Predicate(object obj) => true;

        protected virtual object Cast(object obj) => obj;

        protected async Task<object> ConvertToTask(object element, int index)
        {
            await ComputeElement(element, index);
            return Cast(element);
        }

        protected async Task ComputeElement(object element, int index)
        {
            this.wait = true;
            this.Outputs[3].Value = element;
            this.Outputs[4].Value = index;

            this.Outputs[2].TriggerObservers();

            while (this.wait)
                await Task.Yield();

        }

        protected virtual Linker CreateListLinker()
        {
            return new ListLinker(this, 1, null);
        }
    }
}