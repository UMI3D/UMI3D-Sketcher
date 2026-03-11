using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    public abstract class AbstractMovementNode<ValueType> : AbstractUMI3DNodeController
    {
        private const float DELAY_BETWEEN_RELIABLE_TRANSACTION = .5f;

        private readonly Dictionary<UMI3DNode, float> lastReliableTransactionTime = new();

        private GraphAnchor objectInAnchor, valueInAnchor, spaceInAnchor, usersInAnchor;

        private GraphAnchor triggerOutAnchor;

        protected AbstractMovementNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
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
                    .Build(out this.objectInAnchor),
                CreateValueInAnchor("Value", typeof(ValueType))
                    .ValueInteractable()
                    .Build(out this.valueInAnchor),
                CreateValueInAnchor("Space", typeof(Space))
                    .ValueInteractable()
                    .Tooltip("Frame of reference used to change transform")
                    .DefaultValue(Space.World)
                    .Build(out this.spaceInAnchor),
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
                UMI3DNode node = this.objectInAnchor.TryConvertValue<UMI3DNode>();
                IEnumerable<UMI3DUser> users = this.usersInAnchor.TryConvertValue<IEnumerable<UMI3DUser>>();
                ValueType value = this.valueInAnchor.TryConvertValue<ValueType>();
                Space space = this.spaceInAnchor.TryConvertValue<Space>();

                if (node == null)
                {
                    this.GraphController.Logger.LogError(GetType().Name + " : object null");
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

                    this.TransactionDispatcher.AddIfNotNull(Perform(node, space, value, users), isReliable);
                }
            }
            catch (System.Exception ex)
            {
                UnityEngine.Debug.LogError($"{GetType().Name}.Perform exception : {ex.Message}");
            }

            this.triggerOutAnchor.TriggerObservers();
        }

        protected abstract IEnumerable<Operation> Perform(UMI3DNode node, Space space, ValueType value, IEnumerable<UMI3DUser> users);
    }
}
