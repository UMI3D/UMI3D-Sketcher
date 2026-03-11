using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{
    [NodeLabel("Object/Interaction/Create Interaction")]
    public class CreateInteractionNode : AbstractNodeController
    {
        private enum InteractionType { TRIGGER, HOLD };

        private GameObject eventGameObject;

        public CreateInteractionNode(GraphController controller) : base(controller)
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
                    .Build(),
                CreateValueInAnchor("Type", typeof(InteractionType))
                    .DefaultValue(InteractionType.TRIGGER)
                    .Tooltip("Trigger = simple interaction detected. Hold : start and end of interaction detected")
                    .OnTrigger(SetInteractionType)
                    .ValueInteractable()
                    .Build(),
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

            Transaction transaction = new() { reliable = true };

            // 1. Create interaction

            UMI3DEvent interaction = this.eventGameObject.AddComponent<UMI3DEvent>();
            interaction.Display.name = GraphObjectConverter.TryConvert<string>(this.Inputs[1].Value);
            interaction.Hold = GraphObjectConverter.TryConvert<InteractionType>(this.Inputs[2].Value) == InteractionType.HOLD;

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

            Transaction t = new() { reliable = true };
            t.AddIfNotNull(interaction.GetLoadEntity());
            t.Dispatch();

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
                        Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                    }

                    this.GraphController.Unregister(this.Outputs[3].Id);
                    this.InternalOutputs.RemoveAt(3);

                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);

                    break;
                case InteractionType.HOLD:

                    if (this.Outputs.Count == 8)
                        return;

                    GraphAnchor onReleaseAnchor = CreateTriggerOutAnchor("On Release")
                        .Tooltip("Called when user stops interacting with the object")
                        .Build();

                    onReleaseAnchor.Id = this.GraphController.RegisterEntity(onReleaseAnchor);
                    this.InternalOutputs.Insert(3, onReleaseAnchor);

                    Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);

                    break;
                default:
                    break;
            }
        }

        public override void OnDelete()
        {
            if (this.eventGameObject is null || !UMI3DEnvironment.Exists)
                return;

            Transaction t = new() { reliable = true };

            foreach (UMI3DLoadableEntity item in this.eventGameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
            {
                t.AddIfNotNull(item.GetDeleteEntity());

                if (item is MonoBehaviour mono)
                    Object.Destroy(mono);
            }

            Object.Destroy(this.eventGameObject);

            t.Dispatch();
        }
    }
}
