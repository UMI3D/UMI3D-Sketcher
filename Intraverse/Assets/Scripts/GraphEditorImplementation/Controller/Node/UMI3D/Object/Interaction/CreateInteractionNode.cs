using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Create Interaction")]
    public class CreateInteractionNode : AbstractUMI3DNodeController
    {
        public enum InteractionType { TRIGGER, HOLD };

        private GameObject eventGameObject;

        private GraphAnchor interactionNameInAnchor, interactionTypeInAnchor;

        public CreateInteractionNode(IGraphController controller, ITransactionDispatcher dispatcher) : base(controller, dispatcher)
        {
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create an interaction that can be added to " + GraphEditorName.umi3dNodeName + " or tool.";
            this.Node.Color = GraphEditorColor.interactionColor;
        }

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
                    .Build(out this.interactionNameInAnchor),
                CreateValueInAnchor("Type", typeof(InteractionType))
                    .DefaultValue(InteractionType.TRIGGER)
                    .Tooltip("Trigger = simple interaction detected. Hold : start and end of interaction detected")
                    .OnTrigger(SetInteractionType)
                    .ValueInteractable()
                    .Build(out this.interactionTypeInAnchor),
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build(),
                CreateValueOutAnchor("Interaction", typeof(AbstractInteraction))
                    .Tooltip("Interaction created")
                    .Build(),
                CreateTriggerOutAnchor("On Trigger")
                    .Tooltip("Called when user starts interacting with the object")
                    .Build(),
                CreateValueOutAnchor("User", typeof(UMI3DUser))
                    .Tooltip("User who interacted")
                    .Build(),
               CreateValueOutAnchor("Bone Type", typeof(uint))
                    .Tooltip("User avatar bone used to interact")
                    .Build(),
               CreateValueOutAnchor("Bone Position", typeof(Vector3))
                    .Tooltip("World position of bone used to interact")
                    .Build(),
               CreateValueOutAnchor("Bone Rotation", typeof(Quaternion))
                    .Tooltip("World rotation of bone used to interact")
                    .Build()
            };
        }

        private void Trigger(GraphAnchor anchor, object _)
        {
            if (this.GraphController.Context is null)
                return;

            CreateInteraction();

            this.Outputs[0].TriggerObservers();
        }

        private void CreateInteraction()
        {
            if (this.GraphController.Context is null)
                return;

            this.eventGameObject = new GameObject("CreateInteractionNode-" + this.Inputs[1].Value?.ToString() + "-" + (this.GraphController.Context as MonoBehaviour)?.name);
            UMI3DScene scene = Object.FindAnyObjectByType<UMI3DScene>();
            this.eventGameObject.transform.SetParent(scene.transform);

            // 1. Create interaction
            UMI3DEvent interaction = this.eventGameObject.AddComponent<UMI3DEvent>();
            interaction.Display.name = this.interactionNameInAnchor.TryConvertValue<string>();
            interaction.Hold = this.interactionTypeInAnchor.TryConvertValue<InteractionType>() == InteractionType.HOLD;

            // 2. Registers
            if (interaction.Hold)
            {
                interaction.onHold.AddListener(context =>
                {
                    this.Outputs[4].Value = context.user;
                    this.Outputs[5].Value = context.boneType;
                    this.Outputs[6].Value = context.bonePosition.Struct();
                    this.Outputs[7].Value = context.boneRotation.Quaternion();

                    this.Outputs[2].TriggerObservers();
                });

                interaction.onRelease.AddListener(context =>
                {
                    this.Outputs[4].Value = context.user;
                    this.Outputs[5].Value = context.boneType;
                    this.Outputs[6].Value = context.bonePosition.Struct();
                    this.Outputs[7].Value = context.boneRotation.Quaternion();

                    this.Outputs[3].TriggerObservers();

                });
            }
            else
            {
                interaction.onTrigger.AddListener(context =>
                {
                    this.Outputs[3].Value = context.user;
                    this.Outputs[4].Value = context.boneType;
                    this.Outputs[5].Value = context.bonePosition.Struct();
                    this.Outputs[6].Value = context.boneRotation.Quaternion();

                    this.Outputs[2].TriggerObservers();
                });
            }

            this.TransactionDispatcher.AddIfNotNull(interaction.GetLoadEntity(), true);

            this.Outputs[1].Value = interaction;
        }

        private void SetInteractionType(GraphAnchor anchor, object value)
        {
            InteractionType type = GraphObjectConverter.TryConvert<InteractionType>(value);
            anchor.Value = type;

            switch (type)
            {
                case InteractionType.TRIGGER:

                    if (this.Outputs.Count == 7)
                        return;

                    foreach (GraphLink link in this.Outputs[3].Links.ToArray())
                    {
                        this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id); // to get the undo/redo
                    }

                    this.GraphController.Unregister(this.Outputs[3].Id);
                    this.InternalOutputs.RemoveAt(3);

                    NotifyViewSetEntity(this.Node);

                    break;
                case InteractionType.HOLD:

                    if (this.Outputs.Count == 8)
                        return;

                    GraphAnchor onReleaseAnchor = CreateTriggerOutAnchor("On Release")
                        .Tooltip("Called when user stops interacting with the object")
                        .Build();

                    onReleaseAnchor.Id = this.GraphController.RegisterEntity(onReleaseAnchor);
                    this.InternalOutputs.Insert(3, onReleaseAnchor);

                    NotifyViewSetEntity(this.Node);

                    break;
            }
        }

        public override void OnDelete()
        {
            if (this.eventGameObject == null || !UMI3DEnvironment.Exists)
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
