#if UNITY_REFERENCES
using Intraverse.Common.GenericUIElement;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

namespace Intraverse.GraphEditor.Controller.Node.Debug
{
    [NodeLabel("Debug/Test")]
    [NodeDocumentation("Test  : <i> this node shows most of possible outputs and inputs </i>")]
    [DebugNode]
    [NodeFilters(NodeFilters.CORE)]
    [ExcludeFromCoverage]
    public class TestNode : AbstractNodeController
    {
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
                CreateValueInAnchor("String dropdown", typeof(string))
                    .ValueInteractable()
                    .Filter(InputFieldFactory.GetOptionsFilter("Pomme", "Poire","Fraise"))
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
                CreateValueInAnchor("Color", typeof(Color))
                    .ValueInteractable()
                    .DefaultValue(Color.red)
                    .Build(),
                CreateValueInAnchor("Type", typeof(Type))
                    .Filter(typeof(GameObject).AssemblyQualifiedName)
                    .ValueInteractable()
                    .DefaultValue(false)
                    .Build(),
                CreateValueInAnchor("Variable", typeof(GraphVariable))
                    .ValueInteractable()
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
               CreateValueOutAnchor("Type", typeof(Type))
                    .Filter(typeof(GameObject).AssemblyQualifiedName)
                    .DefaultValue(false)
                    .Build(),
               CreateValueOutAnchor("Variable", typeof(GraphVariable))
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
                CreateValueOutAnchor("Vector3 CanLink", typeof(Vector3))
                    .DefaultValue(Vector3.zero)
                    .CanLink(CanLink)
                    .Build(),
                CreateValueOutAnchor("Int CanLink", typeof(int))
                    .DefaultValue(0)
                    .CanLink(CanLink)
                    .Build(),
            };

            this.GraphController.Logger.LogError("Test node created !");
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

            NotifyViewSetEntity(this.Inputs[2]);
        }
    }
}
#endif