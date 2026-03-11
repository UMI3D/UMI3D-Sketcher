using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Debug/Test")]
    [NodeDocumentation("Test  : <i> this node shows most of possible outputs and inputs </i>")]
    [DebugNode]
    public class TestNode : AbstractNodeController
    {
        private DropdownType dropdownType;

        public TestNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Node only for internal development purposes.";

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Object", typeof(object))
                    .ValueInteractable()
                    .DefaultValue(null)
                    .Build(),
                CreateValueInAnchor("String", typeof(string))
                    .ValueInteractable()
                    .DefaultValue("Fraise")
                    .Build(),
                CreateValueInAnchor("Int", typeof(int))
                    .ValueInteractable()
                    .DefaultValue(0)
                    .Build(),
                CreateValueInAnchor("Float", typeof(float))
                    .ValueInteractable()
                    .DefaultValue(0f)
                    .Build(),
                CreateValueInAnchor("Bool", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(),
                CreateValueInAnchor("Vector2", typeof(Vector2))
                    .ValueInteractable()
                    .DefaultValue(Vector2.zero)
                    .Build(),
                CreateValueInAnchor("Vector3", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueInAnchor("Vector4", typeof(Vector4))
                    .ValueInteractable()
                    .DefaultValue(Vector4.zero)
                    .Build(),
                CreateValueInAnchor("Quaternion", typeof(Quaternion))
                    .ValueInteractable()
                    .DefaultValue(Quaternion.identity)
                    .Build(),
                CreateValueInAnchor("Event", typeof(DropdownType))
                    .ValueInteractable()
                    .DefaultValue(this.dropdownType)
                    .OnTrigger(SetDropdown)
                    .Build(),
               CreateValueInAnchor("CanLink HasValue", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(),
               CreateValueInAnchor("CanLink Value", typeof(bool))
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(),
               CreateValueInAnchor("Vector3 CanLink", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .CanLink(CanLink)
                    .Build(),
                CreateValueInAnchor("Int CanLink", typeof(int))
                    .ValueInteractable()
                    .DefaultValue(0)
                    .CanLink(CanLink)
                    .Build(),
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Object", typeof(object))
                    .DefaultValue(null)
                    .Build(),
                CreateValueOutAnchor("String", typeof(string))
                    .DefaultValue("Fraise")
                    .Tooltip("This output is always set to Fraise.")
                    .Build(),
                CreateValueOutAnchor("Int", typeof(int))
                    .DefaultValue(0)
                    .Build(),
                CreateValueOutAnchor("Float", typeof(float))
                    .DefaultValue(0f)
                    .Build(),
                CreateValueOutAnchor("Bool", typeof(bool))
                    .DefaultValue(false)
                    .Build(),
                CreateValueOutAnchor("Vector2", typeof(Vector2))
                    .DefaultValue(Vector2.zero)
                    .Build(),
                CreateValueOutAnchor("Vector3", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueOutAnchor("Vector4", typeof(Vector4))
                    .DefaultValue(Vector4.zero)
                    .Build(),
                CreateValueOutAnchor("Quaternion", typeof(Quaternion))
                    .DefaultValue(Quaternion.identity)
                    .Build(),
                CreateValueOutAnchor("Event", typeof(DropdownType))
                    .DefaultValue(this.dropdownType)
                    .Build(),
                CreateValueOutAnchor("Vector3 CanLink", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .CanLink(CanLink)
                    .Build(),
                CreateValueOutAnchor("Int CanLink", typeof(int))
                    .DefaultValue(0)
                    .CanLink(CanLink)
                    .Build(),
            };

            this.dropdownType = new DropdownType() { Choices = new() { "Pomme", "Poire", "Kiwi", "Durian" } };
        }

        private bool? CanLink(GraphAnchor anchor1, GraphAnchor anchor2)
        {
            bool hasvalue = GraphObjectConverter.TryConvert<bool>(this.Inputs[11].Value);
            bool value = GraphObjectConverter.TryConvert<bool>(this.Inputs[12].Value);

            if (!hasvalue)
                return null;
            return value;
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            // 1. Update an anchor.

            this.Inputs[2].ValueInteractable = false;
            this.Inputs[2].ValueDisplayed = false;
            this.Inputs[2].Type = typeof(int).ToString();
            this.Inputs[2].Name = "Int";

            // 2. Node responsibility to delete this.Inputs[2].Links if required

            // 3. Notify view

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Inputs[2]);
        }

        private void SetDropdown(GraphAnchor anchor, object value)
        {
            DropdownType dropdown = GraphObjectConverter.TryConvert<DropdownType>(value);

            if (dropdown is null)
                return;

            this.dropdownType.Index = dropdown.Index;
            this.dropdownType.Choices = dropdown.Choices;

            anchor.Value = this.dropdownType;

            this.dropdownType.Index = (value as DropdownType)?.Index ?? -2;
            anchor.Value = this.dropdownType;

            this.Outputs[^1].TriggerObservers();
        }
    }
}