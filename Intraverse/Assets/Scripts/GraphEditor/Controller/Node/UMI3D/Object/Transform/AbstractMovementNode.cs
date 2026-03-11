using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    public abstract class AbstractMovementNode<ValueType> : AbstractNodeController
    {
        private const float DELAY_BETWEEN_RELIABLE_TRANSACTION = .5f;

        private Dictionary<UMI3DNode, float> lastReliableTransactionTime = new();

        protected AbstractMovementNode(IGraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = GetNodeTooltip() + "\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected abstract string GetNodeTooltip();

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .Tooltip("3D object to modify")
                    .Build(),
                CreateValueInAnchor("Value", typeof(ValueType))
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Space", typeof(Space))
                    .ValueInteractable()
                    .Tooltip("Frame of reference used to change transform")
                    .DefaultValue(Space.World)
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
            if (this.GraphController.Context is null)
                return;

            try
            {
                UMI3DNode node = this.Inputs[1].TryConvertValue<UMI3DNode>();
                IEnumerable<UMI3DUser> users = this.Inputs[4].TryConvertValue<IEnumerable<UMI3DUser>>();
                ValueType value = this.Inputs[2].TryConvertValue<ValueType>();
                Space space = this.Inputs[3].TryConvertValue<Space>();

                if (node is null)
                {
                    UnityEngine.Debug.Log(GetType().Name + " : object null");
                }
                else
                {
                    bool isReliable = false;

                    if (this.lastReliableTransactionTime.TryGetValue(node, out float time))
                    {
                        if (Time.time > time + DELAY_BETWEEN_RELIABLE_TRANSACTION)
                        {
                            isReliable = true;
                            this.lastReliableTransactionTime[node] = Time.time;
                        }
                    }
                    else
                    {
                        isReliable = true;
                        this.lastReliableTransactionTime.Add(node, Time.time);
                    }

                    Transaction transaction = new() { reliable = isReliable };
                    transaction.AddIfNotNull(Perform(node, space, value, users));
                    transaction.Dispatch();
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"{GetType().Name}.Perform exception : {ex.Message}");
            }

            this.Outputs[0].TriggerObservers();
        }

        protected abstract IEnumerable<Operation> Perform(UMI3DNode node, Space space, ValueType value, IEnumerable<UMI3DUser> users);
    }
}
