using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Properties.Material
{
    [NodeLabel("Object/Properties/Material/Set Material")]
    public class SetObjectMaterialNode : AbstractNodeController
    {
        private AbstractRenderedNode node;

        public SetObjectMaterialNode(GraphController controller) : base(controller)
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
                    .Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning || this.GraphController.Context is null)
                return;

            try
            {
                MaterialSO mat = GraphObjectConverter.TryConvert<MaterialSO>(this.Inputs[1].Value);
                this.node = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[2].Value) as AbstractRenderedNode;
                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[3].Value);

                if (this.node is null)
                    return;

                Transaction t = new() { reliable = true };

                bool val = mat is not null;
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
                    t.AddIfNotNull(this.node.objectMaterialsOverrided.Sync());
                    t.AddIfNotNull(this.node.objectMaterialOverriders.Sync());

                    t.AddIfNotNull(this.node.objectMaterialsOverrided.SetValue(val));
                    t.AddIfNotNull(this.node.objectMaterialOverriders.SetValue(overriders));
                }
                else
                {
                    foreach (UMI3DUser user in users)
                    {
                        t.AddIfNotNull(this.node.objectMaterialsOverrided.SetValue(user, val));
                        t.AddIfNotNull(this.node.objectMaterialOverriders.SetValue(user, overriders));
                    }
                }

                t.Dispatch();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }

            this.Outputs[0].TriggerObservers();
        }

        public override void OnDelete()
        {
            Transaction t = new() { reliable = true };

            t.AddIfNotNull(this.node?.objectMaterialsOverrided?.Sync());
            t.AddIfNotNull(this.node?.objectMaterialOverriders?.Sync());

            t.AddIfNotNull(this.node?.objectMaterialsOverrided?.SetValue(false));
            t.AddIfNotNull(this.node?.objectMaterialOverriders?.SetValue(new()));

            t.Dispatch();
        }
    }
}