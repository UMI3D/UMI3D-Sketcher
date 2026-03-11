using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    /// <summary>
    /// A base node to create a node that creates a, AbstractInteraction
    /// </summary>
    /// <typeparam name="ParameterType">Type of value returned by the interaction</typeparam>
    public abstract class AbstractCreateParameterInteractionNode<ParameterType> : AbstractUMI3DNodeController
    {
        private GameObject eventGameObject = null;

        public AbstractCreateParameterInteractionNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create an interaction that can be added to " + GraphEditorName.umi3dNodeName + " or tool.\n"
                + GetSpecificTooltip() + "\n"
                + GraphEditorName.nodeOnlyWorkWhenServerLaunched;

            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected abstract string GetSpecificTooltip();

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Name of the interaction. Displayed for users")
                    .DefaultValue("Interact")
                    .Build(),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(),
                CreateValueOutAnchor("Interaction", typeof(AbstractInteraction))
                    .Tooltip("Interaction created")
                    .Build(),
                CreateTriggerOutAnchor("On Value Changed")
                    .Tooltip("Called when user starts interacting with the object")
                    .Build(),
                CreateValueOutAnchor("User", typeof(UMI3DUser))
                    .Tooltip("User who interacted")
                    .Build(),
               CreateValueOutAnchor("Value", typeof(ParameterType))
                    .Tooltip("New Value")
                    .Build(),
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            CreateInteraction();

            this.Outputs[0].TriggerObservers();
        }

        /// <summary>
        /// Creates the interaction.
        /// </summary>
        private void CreateInteraction()
        {
            if (this.GraphController.Context is null)
                return;

            this.eventGameObject = new GameObject("CreateStringInteractionNode-" + this.Inputs[1].Value?.ToString() + "-" + (this.GraphController.Context as MonoBehaviour)?.name);
            UMI3DScene scene = Object.FindAnyObjectByType<UMI3DScene>();
            this.eventGameObject.transform.SetParent(scene.transform);

            AbstractInteraction interaction = CreateAndRegisterInteraction(this.eventGameObject, this.Outputs[2], this.Outputs[4], this.Outputs[3]);
            interaction.Display.name = GraphObjectConverter.TryConvert<string>(this.Inputs[1].Value);

            this.TransactionDispatcher.AddIfNotNull(interaction.GetLoadEntity(), true);

            this.Outputs[1].Value = interaction;
        }

        /// <summary>
        /// Creates the AbstractParameter and registers to its modification.
        /// </summary>
        /// <param name="go"></param>
        /// <param name="triggerOutAnchor"></param>
        /// <param name="valueOutAnchor"></param>
        /// <param name="userOutAnchor"></param>
        /// <returns></returns>
        protected abstract AbstractInteraction CreateAndRegisterInteraction(GameObject go, GraphAnchor triggerOutAnchor, GraphAnchor valueOutAnchor, GraphAnchor userOutAnchor);

        public override void OnDelete()
        {
            if (this.eventGameObject is null || !UMI3DEnvironment.Exists)
                return;

            foreach (UMI3DLoadableEntity item in this.eventGameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            {
                this.TransactionDispatcher.AddIfNotNull(item.GetDeleteEntity(), true);

                if (Application.isPlaying)
                {
                    if (item is MonoBehaviour mono)
                        Object.Destroy(mono);
                }
                else
                {
                    if (item is MonoBehaviour mono)
                        Object.DestroyImmediate(mono);
                }
            }

            if (Application.isPlaying)
                Object.Destroy(this.eventGameObject);
            else
                Object.DestroyImmediate(this.eventGameObject);
        }
    }
}

