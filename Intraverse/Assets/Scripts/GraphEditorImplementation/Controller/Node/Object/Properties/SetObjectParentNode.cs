using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d;
using Intraverse.GraphEditor.Controller.Node.Umi3d.Properties;
using System;
using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Object.Properties
{
    [NodeLabel("Object/Properties/Set Object Parent")]
    public class SetObjectParentNode : AbstractSetObjectPropertyNode<UMI3DNode>
    {
        private static Dictionary<Transform, Transform> originalParents = new();

        public SetObjectParentNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
            this.InternalInputs[2].Name = "Parent";

            if (this.GraphController.Context is null && UMI3DCollaborationServer.Exists)
                UMI3DCollaborationServer.Instance.OnServerStop.AddListener(OnServerStop);
        }

        public override void OnDelete()
        {
            base.OnDelete();

            if (this.GraphController.Context is null && UMI3DCollaborationServer.Exists)
                UMI3DCollaborationServer.Instance.OnServerStop.AddListener(OnServerStop);
        }

        private void OnServerStop()
        {
            foreach ((Transform node, Transform originalParent) in originalParents)
            {
                node.SetParent(originalParent);
            }

            originalParents.Clear();
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Set object parent.\n Modifications are not visible in hierarchy" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override IEnumerable<Operation> ModifyProperty(UMI3DNode node, IEnumerable<UMI3DUser> users, UMI3DNode p)
        {
            UMI3DAbstractNode parent = p;
            List<Operation> ops = new();

            try
            {
                if (!originalParents.ContainsKey(node.transform))
                    originalParents[node.transform] = node.GetComponent<AbstractAsset>().GetParent().transform;

                if (parent == null)
                    parent = TwinPlayer.Instance.root.GetComponent<UMI3DScene>();

                UnityEngine.Debug.Assert(parent != null);

                if (users is null)
                {
                    ops.Add(node.objectParentId.SetValue(parent));

                    if (node.objectParentId.Sync() is SetEntityProperty sync)
                        ops.Add(sync);

                    node.transform.SetParent(parent.transform);
                }
                else
                {
                    foreach (UMI3DUser user in users)
                        ops.Add(node.objectParentId.SetValue(user, parent));
                }
            }
            catch (Exception ex)
            {
                DigitalTwinMaker.Console.Log($"SetObjectParent error", LOG_SEVERITY.High);
                UnityEngine.Debug.LogException(ex);
                ops.Clear();
            }

            return ops;
        }

        protected override string GetPropertyTooltip() => "Parent, if null object will be set a s child of scene root.";
    }
}