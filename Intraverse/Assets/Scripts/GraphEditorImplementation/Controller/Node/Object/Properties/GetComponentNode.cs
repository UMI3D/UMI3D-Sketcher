using DigitalTwinMaker.Scene;
using DigitalTwinMaker;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System.Collections.Generic;
using System.Linq;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common;
using System;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.This
{
    [NodeLabel("Object/Properties/Get Component")]
    public class GetComponentNode : AbstractNodeController
    {
        public GetComponentNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Try to get a component on object which has this graph attached to an object.\nTry to get component at server start.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .ValueInteractable()
                    .OnTrigger((GraphAnchor anchor, object value) =>
                    {
                        anchor.Value = value;

                        GetComponent();
                    })
                    .Build(),
                CreateValueInAnchor("Type", typeof(Type))
                    .ValueInteractable()
                    .Tooltip("Component Type")
                    .Filter(typeof(AbstractComponent).AssemblyQualifiedName)
                    .OnTrigger(SetType)
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Component", typeof(AbstractComponent))
                    .Build()
            };
        }

        private void SetType(GraphAnchor anchor, object value)
        {
            anchor.Value = value;
            GetComponent();
        }

        private void GetComponent()
        {
            if (this.GraphController.Context is null)
                return;

            AbstractAsset asset = GraphObjectConverter.TryConvert<AbstractAsset>(this.Inputs[0].Value);
            Type type = GraphObjectConverter.TryConvert<Type>(this.Inputs[1].Value);

            if (asset is not null && type is not null && typeof(AbstractComponent).IsAssignableFrom(type))
            {
                this.Outputs[0].Value = asset.Components.ToList().Find(c => c.GetType() == type);
            }
            else
            {
                this.Outputs[0].Value = null;
            }
        }
    }
}