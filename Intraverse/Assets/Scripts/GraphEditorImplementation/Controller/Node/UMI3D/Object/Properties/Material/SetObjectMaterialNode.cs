using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties.Material
{
    [NodeLabel("Object/Properties/Material/Set Material")]
    public class SetObjectMaterialNode : AbstractUMI3DNodeController
    {
        private AbstractRenderedNode node;

        private GraphAnchor materialInAnchor, nodeInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor;

        public SetObjectMaterialNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode() => this.Node.Tooltip = "Apply a material to a 3D Object.\n" + GraphEditorName.umi3dNodeName + "\n" + GraphEditorName.nodeModificationsNotSaved;

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Material", typeof(MaterialSO))
                    .Tooltip("Material to apply. If null will reset materials to default object materials.")
                    .Build(out this.materialInAnchor),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .Build(out this.nodeInAnchor),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(out this.usersInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(out this.triggerOutAnchor)
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            try
            {
                MaterialSO mat = this.materialInAnchor.TryConvertValue<MaterialSO>();
                this.node = this.nodeInAnchor.TryConvertValue<UMI3DNode>() as AbstractRenderedNode;
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();

                if (this.node == null)
                    return;

                bool val = mat != null;
                List<MaterialOverrider> overriders = new();

                if (val)
                {
                    MaterialOverrider overrider = new()
                    {
                        newMaterial = mat,
                        overrideAllMaterial = true
                    };

                    overriders.Add(overrider);
                }

                if (users is null)
                {
                    this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialsOverrided.Sync(), true);
                    this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialOverriders.Sync(), true);

                    this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialsOverrided.SetValue(val), true);
                    this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialOverriders.SetValue(overriders), true);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                    {
                        this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialsOverrided.SetValue(user, val), true);
                        this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialOverriders.SetValue(user, overriders), true);
                    }
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.triggerOutAnchor.TriggerObservers();
        }

        public override void OnDelete()
        {
            if (this.node == null)
                return;

            this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialsOverrided?.Sync(), true);
            this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialOverriders?.Sync(), true);

            this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialsOverrided?.SetValue(false), true);
            this.TransactionDispatcher.AddIfNotNull(this.node.objectMaterialOverriders?.SetValue(new()), true);
        }
    }
}