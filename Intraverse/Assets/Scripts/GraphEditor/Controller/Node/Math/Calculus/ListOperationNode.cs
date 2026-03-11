using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Intraverse.GraphEditor.Controller.Node.Math.Calculus
{
    [NodeLabel("Utility/List/List Operations")]
    public class ListOperationNode : AbstractNodeController
    {
        public ListOperationNode(GraphController controller) : base(controller)
        {
        }

        public enum ListOperationMode { Union, Addition, Substraction, Complement, Intersection }

        protected ListOperationMode CurrentOperationMode => GraphObjectConverter.TryConvert<ListOperationMode>(this.Inputs[1].Value);

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.defaultColor;
            this.Node.Tooltip = "Perform operations for two lists (Union, Addition, Substraction, Difference and Intersection).\nDo not modify the input list. Check Mode tooltip for more information.";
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
                CreateValueInAnchor("List A",  typeof(IEnumerable))
                    .ValueInteractable()
                    .OnTrigger(SetInput)
                    .Build(),
                CreateValueInAnchor("List B", typeof(IEnumerable))
                    .ValueInteractable()
                    .OnTrigger(SetInput)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("A ∪ B", typeof(IEnumerable))
                    .DefaultValue(new List<object>())
                    .Build(),
            };
        }

        private string GetModeTooltip()
        {
            if (this.InternalInputs.Count == 0)
                return "";

            return this.CurrentOperationMode switch
            {
                ListOperationMode.Union => "Merging two lists while keeping the uniqueness of each element.",
                ListOperationMode.Addition => "Concatenating two lists.",
                ListOperationMode.Substraction => "Removing from the first list each item of the second list.",
                ListOperationMode.Complement => "Returning from the first list everything that is not in the second list.",
                ListOperationMode.Intersection => "Returning the list of common elements between two lists.",
                _ => "",
            };
        }

        private void SetInput(GraphAnchor anchor, object value)
        {
            if (anchor.Links.Count != 0 && value != null)
            {
                anchor.Value = new List<object>(value as IEnumerable<object>);

                if ((anchor == this.Inputs[2] && this.Inputs[3].Links.Count == 0) || (anchor == this.Inputs[3] && this.Inputs[2].Links.Count == 0))
                {
                    this.Inputs[3].Type = this.Inputs[2].Type = this.Outputs[1].Type = value.GetType().AssemblyQualifiedName;

                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[3]);
                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[1]);

                    this.Outputs[1].Value = GraphObjectConverter.CreateListFromType(value.GetType().GetGenericArguments()[0]);
                }
            }
            else
            {
                anchor.Value = new List<object>();

                if ((anchor == this.Inputs[2] && this.Inputs[3].Links.Count == 0) || (anchor == this.Inputs[3] && this.Inputs[2].Links.Count == 0))
                {
                    this.Inputs[3].Type = this.Inputs[2].Type = this.Outputs[1].Type = typeof(List<object>).AssemblyQualifiedName;

                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[3]);
                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[1]);

                    this.Outputs[1].Value = GraphObjectConverter.CreateListFromType(typeof(object));
                }
            }
        }

        private void SetMode(GraphAnchor anchor, object value)
        {
            anchor.Value = GraphObjectConverter.TryConvert<ListOperationMode>(value);

            switch (this.CurrentOperationMode)
            {
                case ListOperationMode.Union:
                    this.Outputs[1].Name = "A ∪ B";
                    break;
                case ListOperationMode.Addition:
                    this.Outputs[1].Name = "A + B";
                    break;
                case ListOperationMode.Substraction:
                    this.Outputs[1].Name = "A - B";
                    break;
                case ListOperationMode.Complement:
                    this.Outputs[1].Name = "A ~ B";
                    break;
                case ListOperationMode.Intersection:
                    this.Outputs[1].Name = "A ∩ B";
                    break;
                default:
                    break;
            }

            this.Inputs[1].Tooltip = this.GetModeTooltip();

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[1]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[3]);
            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Outputs[1]);
        }

        private bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            if (!Type.GetType(from.Type).IsGenericType)
                return false;

            if (this.Inputs[2].Links.Count == 0 && this.Inputs[3].Links.Count == 0)
                return typeof(IEnumerable).IsAssignableFrom(Type.GetType(from.Type));

            if (to == this.Inputs[2])
                return (this.Inputs[3].Links.Count != 0 && Type.GetType(this.Inputs[3].Type).IsAssignableFrom(Type.GetType(from.Type))) || (this.Inputs[3].Links.Count == 0 && typeof(IEnumerable).IsAssignableFrom(Type.GetType(from.Type)));

            if (to == this.Inputs[3])
                return (this.Inputs[2].Links.Count != 0 && Type.GetType(this.Inputs[2].Type).IsAssignableFrom(Type.GetType(from.Type))) || (this.Inputs[2].Links.Count == 0 && typeof(IEnumerable).IsAssignableFrom(Type.GetType(from.Type)));

            return false;
        }

        public virtual void Compute(GraphAnchor anchor, object value)
        {
            if (this.Outputs[1].Value == null)
                this.Outputs[1].Value = new List<object>();

            (this.Outputs[1].Value as IList).Clear();

            if (this.Inputs[2].Value == null && this.Inputs[3].Value == null)
                return;

            IList refList;

            switch (this.CurrentOperationMode)
            {
                case ListOperationMode.Union:

                    if (this.Inputs[2].Value != null)
                    {
                        refList = (IList)this.Inputs[2].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            if (!(this.Outputs[1].Value as IList).Contains(refList[i]))
                                (this.Outputs[1].Value as IList).Add(refList[i]);
                        }
                    }

                    if (this.Inputs[3].Value != null)
                    {
                        refList = (IList)this.Inputs[3].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            if (!(this.Outputs[1].Value as IList).Contains(refList[i]))
                                (this.Outputs[1].Value as IList).Add(refList[i]);
                        }
                    }

                    break;
                case ListOperationMode.Addition:

                    if (this.Inputs[2].Value != null)
                    {
                        refList = (IList)this.Inputs[2].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            (this.Outputs[1].Value as IList).Add(refList[i]);
                        }
                    }

                    if (this.Inputs[3].Value != null)
                    {
                        refList = (IList)this.Inputs[3].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            (this.Outputs[1].Value as IList).Add(refList[i]);
                        }
                    }

                    break;
                case ListOperationMode.Substraction:

                    if (this.Inputs[2].Value != null)
                    {
                        refList = (IList)this.Inputs[2].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            (this.Outputs[1].Value as IList).Add(refList[i]);
                        }

                        if (this.Inputs[3].Value != null)
                        {
                            refList = (IList)this.Inputs[3].Value;
                            for (int i = 0; i < refList.Count; i++)
                            {
                                (this.Outputs[1].Value as IList).Remove(refList[i]);
                            }
                        }
                    }

                    break;
                case ListOperationMode.Complement:

                    if (this.Inputs[2].Value != null)
                    {
                        refList = (IList)this.Inputs[2].Value;
                        for (int i = 0; i < refList.Count; i++)
                        {
                            (this.Outputs[1].Value as IList).Add(refList[i]);
                        }

                        if (this.Inputs[3].Value != null)
                        {
                            refList = (IList)this.Inputs[3].Value;
                            for (int i = 0; i < refList.Count; i++)
                            {
                                while ((this.Outputs[1].Value as IList).Contains(refList[i]))
                                    (this.Outputs[1].Value as IList).Remove(refList[i]);
                            }
                        }
                    }

                    break;
                case ListOperationMode.Intersection:

                    if (this.Inputs[2].Value != null && this.Inputs[3].Value != null)
                    {
                        refList = (IList)this.Inputs[2].Value;
                        for (int i = 0; (i < refList.Count); i++)
                        {
                            if (((IList)this.Inputs[3].Value).Contains(refList[i]))
                                (this.Outputs[1].Value as IList).Add(refList[i]);
                        }
                    }

                    break;
                default:

                    break;
            }

            this.Outputs[0].TriggerObservers();
        }
    }
}