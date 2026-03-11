using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Utility
{
    public abstract class AbstractFindObjectInChildrenByNameNode<T> : AbstractNodeController
    {
        protected enum FindStrategy
        {
            ExactMatch,
            Contains,
            StartWith,
            EndWith
        }

        private GraphAnchor assetAnchor, strategyAnchor, includeSelfAnchor, ignoreCaseAnchor, nameAnchor; 

        private GraphAnchor triggerOutAnchor, resultAnchor; 

        public AbstractFindObjectInChildrenByNameNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = GetTooltip() + "\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched; // "Gets references to all object matching query among children of this object.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Search)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .Tooltip("Root object to search in children")
                    .Build(out this.assetAnchor),
                CreateValueInAnchor("Method", typeof(FindStrategy))
                    .ValueInteractable()
                    .Tooltip("Strategy used to find children")
                    .DefaultValue(FindStrategy.ExactMatch)
                    .Build(out this.strategyAnchor),
                CreateValueInAnchor("Include Self", typeof(bool))
                    .DefaultValue(false)
                    .Tooltip("If true, root 3D Object will be included to the search")
                    .ValueInteractable()
                    .Build(out this.includeSelfAnchor),
                CreateValueInAnchor("Ignore Case", typeof(bool))
                    .DefaultValue(true)
                    .ValueInteractable()
                    .Build(out this.ignoreCaseAnchor),
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .DefaultValue(string.Empty)
                    .Tooltip("Name use to search in children")
                    .Build(out this.nameAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Result", typeof(T))
                    .DefaultValue(GetDefaultValue())
                    .Build(out this.resultAnchor)
            };
        }

        private void Search(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            AbstractAsset root = this.assetAnchor.TryConvertValue<AbstractAsset>();
            FindStrategy strategy = this.strategyAnchor.TryConvertValue<FindStrategy>();
            string name = this.nameAnchor.TryConvertValue<string>();
            bool ignoreCase = this.ignoreCaseAnchor.TryConvertValue<bool>();
            bool includeSelf = this.includeSelfAnchor.TryConvertValue<bool>();

            if (root is not null)
                this.resultAnchor.Value = SearchInternal(root, strategy, name, ignoreCase, includeSelf);
            else
                this.resultAnchor.Value = GetDefaultValue();

            this.triggerOutAnchor.TriggerObservers();
        }

        protected abstract string GetTooltip();

        protected abstract T GetDefaultValue();

        protected abstract T SearchInternal(AbstractAsset root, FindStrategy strategy, string name, bool ignoreCase, bool includeSelf);

        protected bool Match(string strA, string query, FindStrategy strategy)
        {
            return strategy switch
            {
                FindStrategy.ExactMatch => strA == query,
                FindStrategy.Contains => strA.Contains(query),
                FindStrategy.StartWith => strA.StartsWith(query),
                FindStrategy.EndWith => strA.EndsWith(query),
                _ => false,
            };
        }
    }
}

