using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Utility/List/List Operations")]
    public class ListOperationNode : AbstractNodeController
    {
        public const string UNION_LABEL = "A ∪ B";
        public const string ADDITION_LABEL = "A + B";
        public const string SUBSTRACTION_LABEL = "A - B";
        public const string COMPLEMENT_LABEL = "A ~ B";
        public const string INTERSECTION_LABEL = "A ∩ B";

        public enum ListOperationMode { Union, Addition, Subtraction, Complement, Intersection }

        #region Fields

        private GraphAnchor listAInAnchor, listBInAnchor;

        private GraphAnchor triggerOutAnchor, resultOutAnchor;

        #endregion

        #region Methods

        public ListOperationNode(IGraphController controller) : base(controller)
        {
            Invariant();
        }

        protected ListOperationMode CurrentOperationMode => GraphObjectConverter.TryConvert<ListOperationMode>(this.Inputs[1].Value);

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.defaultColor;
            this.Node.Tooltip = "Perform operations for two lists (Union, Addition, Subtraction, Difference and Intersection).\nDo not modify the input list. Check Mode tooltip for more information.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Compute)
                    .Build(),
                CreateValueInAnchor("Mode", typeof(ListOperationMode))
                    .ValueInteractable()
                    .Tooltip("Merging two lists while keeping the uniqueness of each element.")
                    .DefaultValue(ListOperationMode.Union)
                    .OnTrigger(SetMode)
                    .Build(),
                CreateValueInAnchor("List A",  typeof(IEnumerable<object>))
                    .DefaultValue(new List<object>())
                    .CanLink(CanLink)
                    .OnLinkCreate(OnLinkCreated)
                    .OnLinkDeleted(OnLinkDeleted)
                    .Build(out this.listAInAnchor),
                CreateValueInAnchor("List B", typeof(IEnumerable<object>))
                    .DefaultValue(new List<object>())
                    .CanLink(CanLink)
                    .OnLinkCreate(OnLinkCreated)
                    .OnLinkDeleted(OnLinkDeleted)
                    .Build(out this.listBInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("A ∪ B", typeof(IEnumerable<object>))
                    .DefaultValue(new List<object>())
                    .Build(out this.resultOutAnchor),
            };
        }

        private string GetModeTooltip()
        {
            return this.CurrentOperationMode switch
            {
                ListOperationMode.Union => "Merging two lists while keeping the uniqueness of each element.",
                ListOperationMode.Addition => "Concatenating two lists.",
                ListOperationMode.Subtraction => "Removing from the first list each item of the second list.",
                ListOperationMode.Complement => "Returning from the first list everything that is not in the second list.",
                ListOperationMode.Intersection => "Returning the list of common elements between two lists.",
                _ => "",
            };
        }

        public static Type FindCommonBaseClass(Type type1, Type type2)
        {
            if (type1 == null || type2 == null)
                return null;

            while (type1 != null)
            {
                if (type1.IsAssignableFrom(type2))
                    return type1;

                type1 = type1.BaseType;
            }

            return null;
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<ListOperationMode>(value);

            switch (this.CurrentOperationMode)
            {
                case ListOperationMode.Union:
                    this.resultOutAnchor.Name = UNION_LABEL;
                    break;
                case ListOperationMode.Addition:
                    this.resultOutAnchor.Name = ADDITION_LABEL;
                    break;
                case ListOperationMode.Subtraction:
                    this.resultOutAnchor.Name = SUBSTRACTION_LABEL;
                    break;
                case ListOperationMode.Complement:
                    this.resultOutAnchor.Name = COMPLEMENT_LABEL;
                    break;
                case ListOperationMode.Intersection:
                    this.resultOutAnchor.Name = INTERSECTION_LABEL;
                    break;
            }

            this.Inputs[1].Tooltip = GetModeTooltip();

            NotifyViewSetEntity(this.Inputs[1]);
            NotifyViewSetEntity(this.listAInAnchor);
            NotifyViewSetEntity(this.listBInAnchor);
            NotifyViewSetEntity(this.resultOutAnchor);

            Invariant();
        }

        private bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            if (!Type.GetType(from.Type).IsGenericType)
                return false;

            string typeToCompare = string.Empty;

            if (to == this.listAInAnchor)
            {
                typeToCompare = this.listBInAnchor.Type;
            }
            else if (to == this.listBInAnchor)
            {
                typeToCompare = this.listAInAnchor.Type;
            }

            return GraphObjectConverter.AreTypesCompatible(from.Type, typeToCompare);
        }

        private void OnLinkCreated(GraphAnchor anchor, GraphLink link)
        {
            GraphAnchor otherAnchor = anchor == this.listAInAnchor ? this.listBInAnchor : this.listAInAnchor;

            GraphAnchor from = this.GraphController.Entities.GetEntity<GraphAnchor>(link.From);
            Type genericType;

            if (otherAnchor.Links.Count == 0)
            {
                genericType = Type.GetType(from.Type).GetGenericArguments()[0];
                otherAnchor.Value = GraphObjectConverter.CreateListFromType(genericType);
            }
            else
            {
                Type toType = Type.GetType(from.Type).GetGenericArguments()[0];
                genericType = FindCommonBaseClass(toType, Type.GetType(otherAnchor.Type).GetGenericArguments()[0]);
                anchor.Value = GraphObjectConverter.CreateListFromType(toType);
            }

            Type expectedType = GraphObjectConverter.CreateIEnumerableTypeFromType(genericType);
            this.listAInAnchor.Type = this.listBInAnchor.Type = this.resultOutAnchor.Type = expectedType.AssemblyQualifiedName;
            this.resultOutAnchor.Value = GraphObjectConverter.CreateListFromType(genericType);

            ulong graphId = this.GraphController.Graph.Id;
            NotifyViewSetEntity(this.listAInAnchor);
            NotifyViewSetEntity(this.listBInAnchor);
            NotifyViewSetEntity(this.resultOutAnchor);

            this.listAInAnchor.Value ??= GraphObjectConverter.CreateListFromType(genericType);
            this.listBInAnchor.Value ??= GraphObjectConverter.CreateListFromType(genericType);

            Invariant();
        }

        private void OnLinkDeleted(GraphAnchor anchor)
        {
            GraphAnchor otherAnchor = anchor == this.listAInAnchor ? this.listBInAnchor : anchor;

            Type genericType;

            if (otherAnchor.Links.Count == 0)
            {
                genericType = typeof(object);
                this.listAInAnchor.Value = new List<object>();
                this.listBInAnchor.Value = new List<object>();
            }
            else
            {
                Type otherType = otherAnchor.Value.GetType().GetGenericArguments()[0];
                anchor.Value = GraphObjectConverter.CreateListFromType(otherType);
                genericType = otherType;
            }

            Type expectedType = GraphObjectConverter.CreateIEnumerableTypeFromType(genericType);
            this.listAInAnchor.Type = this.listBInAnchor.Type = this.resultOutAnchor.Type = expectedType.AssemblyQualifiedName;
            this.resultOutAnchor.Value = GraphObjectConverter.CreateListFromType(genericType);

            NotifyViewSetEntity(this.listAInAnchor);
            NotifyViewSetEntity(this.listBInAnchor);
            NotifyViewSetEntity(this.resultOutAnchor);

            Invariant();
        }

        public virtual void Compute(GraphAnchor anchor, object value)
        {
            IList refList;
            IList result = this.resultOutAnchor.Value as IList;
            result.Clear();

            EnsureAnchorValueIsIList(this.listAInAnchor);
            EnsureAnchorValueIsIList(this.listBInAnchor);

            switch (this.CurrentOperationMode)
            {
                case ListOperationMode.Union:

                    refList = (IList)this.listAInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        if (!result.Contains(refList[i]))
                            result.Add(refList[i]);
                    }

                    refList = (IList)this.listBInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        if (!result.Contains(refList[i]))
                            result.Add(refList[i]);
                    }

                    break;
                case ListOperationMode.Addition:

                    refList = (IList)this.listAInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        result.Add(refList[i]);
                    }

                    refList = (IList)this.listBInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        result.Add(refList[i]);
                    }

                    break;
                case ListOperationMode.Subtraction:

                    refList = (IList)this.listAInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        result.Add(refList[i]);
                    }

                    refList = (IList)this.listBInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        result.Remove(refList[i]);
                    }

                    break;
                case ListOperationMode.Complement:

                    refList = (IList)this.listAInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        result.Add(refList[i]);
                    }

                    refList = (IList)this.listBInAnchor.Value;
                    for (int i = 0; i < refList.Count; i++)
                    {
                        while (result.Contains(refList[i]))
                            result.Remove(refList[i]);
                    }

                    break;
                case ListOperationMode.Intersection:

                    refList = (IList)this.listAInAnchor.Value;
                    for (int i = 0; (i < refList.Count); i++)
                    {
                        if (((IList)this.listBInAnchor.Value).Contains(refList[i]))
                            result.Add(refList[i]);
                    }

                    break;
            }

            this.resultOutAnchor.TriggerObservers();
            this.triggerOutAnchor.TriggerObservers();

            Invariant();
        }

        private static void EnsureAnchorValueIsIList(GraphAnchor anchor)
        {
            if (anchor.Value is not IList)
            {
                List<object> tmp = new();

                foreach (object elt in anchor.Value as IEnumerable)
                {
                    tmp.Add(elt);
                }

                anchor.Value = tmp;
            }
        }

        private void Invariant()
        {
            if (this.listAInAnchor.Value == null || this.listBInAnchor.Value == null)
            {
                throw new Exception($"Invariant exception list inputs values should not be null {this.listAInAnchor.Value}, {this.listBInAnchor.Value}.");
            }

            if (this.resultOutAnchor.Value == null)
            {
                throw new Exception($"Invariant exception result should not be null.");
            }
        }

        #endregion
    }
}