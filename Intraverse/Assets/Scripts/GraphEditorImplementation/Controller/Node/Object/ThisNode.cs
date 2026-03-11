using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.This
{
    [NodeLabel("Object/This")]
    public class ThisNode : AbstractNodeController
    {
        #region Methods

        public ThisNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Get data associated to the object which has this graph.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>();

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateValueOutAnchor(GraphEditorName.abstractAssetName, typeof(AbstractAsset))
                    .Tooltip("Object Asset on which this graph is attached")
                    .Build(),
            };

            this.GraphController.OnContextChanged += OnContextChanged;
            this.OnContextChanged(this.GraphController.Context);
        }

        public override void OnDelete() => this.GraphController.OnContextChanged -= OnContextChanged;

        public void OnContextChanged(object context)
        {
            if (context is AbstractAsset asset)
                this.Outputs[0].Value = asset;
        }

        #endregion
    }
}