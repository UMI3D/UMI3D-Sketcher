using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.Interaction
{

    [NodeLabel("Object/Interaction/Create Drawing Interaction")]
    public class CreateDrawingInteractionNode : AbstractUMI3DNodeController
    {
        GraphAnchor name, lineTemplate, mesh, spaceDrawing;
        GraphAnchor interaction, onTrigger, onRelease, onDrawing, onDrawingEnd;
        GraphAnchor user, boneType, bonePosition, boneRotation, line, surface, drawingID;

        private GameObject eventGameObject;
        private UMI3DDrawingInteraction drawer;

        public CreateDrawingInteractionNode(IGraphController controller, ITransactionDispatcher transactionDispatcher)
            : base(controller, transactionDispatcher)
        {
            CreateInteraction();
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Create a drawing interaction that can be added to " + GraphEditorName.umi3dNodeName + " or tool.\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched;
            this.Node.Color = GraphEditorColor.interactionColor;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateValueInAnchor("Name", typeof(string))
                    .ValueInteractable()
                    .Tooltip("Name of the interaction. Displayed for users")
                    .DefaultValue("Interact")
                    .OnTrigger(UpdateName)
                    .Build(out this.name),
                CreateValueInAnchor("Line", typeof(UMI3DLineRenderer))
                    .ValueInteractable()
                    .Tooltip("line to use during the drawing")
                    .DefaultValue(null)
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.lineTemplate),
                CreateValueInAnchor(GraphEditorName.abstractAssetName, typeof(IEnumerable<UMI3DNode>))
                    .ValueInteractable()
                    .Tooltip("3D Objects to draw on if given")
                    .DefaultValue(null)
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.mesh),
                CreateValueInAnchor("3D Drawing", typeof(bool))
                    .ValueInteractable()
                    .Tooltip("Can the user draw in space")
                    .DefaultValue(true)
                    .OnTrigger(ApplyMaterialProperties)
                    .Build(out this.spaceDrawing)
            };

            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Interaction", typeof(AbstractInteraction))
                    .Tooltip("Interaction created")
                    .Build(out this.interaction),
                CreateTriggerOutAnchor("On Trigger")
                    .Tooltip("Called when user starts interacting with the object")
                    .Build(out this.onTrigger),
                CreateTriggerOutAnchor("On Release")
                    .Tooltip("Called when user stops interacting with the object")
                    .Build(out this.onRelease),
                CreateTriggerOutAnchor("On Drawing")
                    .Tooltip("Called when user is currently drawing")
                    .Build(out this.onDrawing),
                CreateTriggerOutAnchor("On Drawing End")
                    .Tooltip("Called when user stops drawing")
                    .Build(out this.onDrawingEnd),
                CreateValueOutAnchor("User", typeof(UMI3DUser))
                    .Tooltip("User who interacted")
                    .Build(out this.user),
               CreateValueOutAnchor("Bone Type", typeof(uint))
                    .Tooltip("User avatar bone used to interact")
                    .Build(out this.boneType),
               CreateValueOutAnchor("Bone Position", typeof(Vector3))
                    .Tooltip("World position of bone used to interact")
                    .Build(out this.bonePosition),
               CreateValueOutAnchor("Bone Rotation", typeof(Quaternion))
                    .Tooltip("World rotation of bone used to interact")
                    .Build(out this.boneRotation),
               CreateValueOutAnchor("Line", typeof(UMI3DLineRenderer))
                    .Tooltip("Line drew by the user")
                    .Build(out this.line),
               CreateValueOutAnchor("Surface", typeof(UMI3DNode))
                    .Tooltip("3D Objects drawn on by the user.")
                    .Build(out this.surface),
               CreateValueOutAnchor("Drawing Id", typeof(ulong))
                    .Tooltip("ID of a user drawing.\nThis ID is unique for each drawing by the same user, but different users can use the same ID.")
                    .Build(out this.drawingID)
            };
        }

        private void UpdateName(GraphAnchor anchor, object arg2)
        {
            anchor.Value = arg2;

            if (this.drawer != null)
            {
                this.drawer.Display.name = GraphObjectConverter.TryConvert<string>(this.name.Value);
            }
        }

        private void ApplyMaterialProperties(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            if (this.GraphController.Context is null)
                return;

            this.TransactionDispatcher.AddIfNotNull(this.drawer.Line.SetValue(this.lineTemplate.TryConvertValue<UMI3DLineRenderer>()), true);
            this.TransactionDispatcher.AddIfNotNull(this.drawer.Mesh.SetValue(this.mesh.TryConvertValue<IEnumerable<AbstractRenderedNode>>()?.ToList()), true);
            this.TransactionDispatcher.AddIfNotNull(this.drawer.CanDrawInTheAir.SetValue(this.spaceDrawing.TryConvertValue<bool>()), true);
        }

        private void CreateInteraction()
        {
            if (this.GraphController.Context is null)
                return;

            this.eventGameObject = new GameObject("CreateDrawingInteractionNode-" + this.Inputs[1].Value?.ToString() + "-" + (this.GraphController.Context as MonoBehaviour)?.name);
            UMI3DScene scene = UnityEngine.Object.FindAnyObjectByType<UMI3DScene>();
            this.eventGameObject.transform.SetParent(scene.transform);

            // 1. Create interaction

            this.drawer = this.eventGameObject.AddComponent<UMI3DDrawingInteraction>();

            this.drawer.CanDrawInTheAir.SetValue(GraphObjectConverter.TryConvert<bool>(this.spaceDrawing.Value));

            UMI3DLineRenderer line = GraphObjectConverter.TryConvert<UMI3DLineRenderer>(this.lineTemplate.Value);
            if (line != null)
                this.drawer.Line.SetValue(line);

            IEnumerable<AbstractRenderedNode> mesh = GraphObjectConverter.TryConvert<IEnumerable<AbstractRenderedNode>>(this.mesh.Value);

            if (mesh != null)
                this.drawer.Mesh.SetValue(mesh.ToList());

            this.drawer.Display.name = GraphObjectConverter.TryConvert<string>(this.name.Value);

            UnityEngine.Events.UnityAction<T> OnDrawingCalled<T>(GraphAnchor TriggerOutput) where T : UMI3DDrawingInteraction.InteractionEventContent
            {
                void Call(T context)
                {
                    try
                    {
                        this.user.Value = context.user;
                        this.boneType.Value = context.boneType;
                        this.bonePosition.Value = context.bonePosition.Struct();
                        this.boneRotation.Value = context.boneRotation.Quaternion();
                        if (context is UMI3DDrawingInteraction.DrawingEventContent drawContext)
                        {
                            this.line.Value = drawContext.line;
#if UNITY_REFERENCES
                            if (drawContext.line != null && !GraphEditorController.globalAssetsCreated.Contains(drawContext.line.gameObject))
                                GraphEditorController.globalAssetsCreated.Insert(0, drawContext.line.gameObject);
#endif
                            this.surface.Value = drawContext.node;
                            this.drawingID.Value = drawContext.clientDrawingId;
                        }

                        TriggerOutput.TriggerObservers();
                    }
                    catch (System.Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }
                }

                return Call;
            };

            this.drawer.onTrigger.AddListener(OnDrawingCalled<UMI3DDrawingInteraction.InteractionEventContent>(this.onTrigger));
            this.drawer.onRelease.AddListener(OnDrawingCalled<UMI3DDrawingInteraction.InteractionEventContent>(this.onRelease));

            this.drawer.onDrawing.AddListener(OnDrawingCalled<UMI3DDrawingInteraction.DrawingEventContent>(this.onDrawing));
            this.drawer.onDrawingEnd.AddListener(OnDrawingCalled<UMI3DDrawingInteraction.DrawingEventContent>(this.onDrawingEnd));

            this.TransactionDispatcher.AddIfNotNull(this.drawer.GetLoadEntity(), true);
#if UNITY_REFERENCES
            GraphEditorController.globalAssetsCreated.Insert(0, this.eventGameObject);
#endif
            this.interaction.Value = this.drawer;
        }

        public override void OnDelete()
        {
            if (UMI3DEnvironment.Exists)
            {
                foreach (UMI3DLoadableEntity item in this.eventGameObject.GetComponentsInChildren<UMI3DLoadableEntity>())
                {
                    this.TransactionDispatcher.AddIfNotNull(item.GetDeleteEntity(), true);

                    if (Application.isPlaying)
                    {
                        if (item is MonoBehaviour mono)
                            UnityEngine.Object.Destroy(mono);
                    }
                    else
                    {
                        if (item is MonoBehaviour mono)
                            UnityEngine.Object.DestroyImmediate(mono);
                    }
                }
            }

            if (this.eventGameObject)
            {
                if (Application.isPlaying)
                    GameObject.Destroy(this.eventGameObject);
                else
                    GameObject.DestroyImmediate(this.eventGameObject);
            }
        }
    }
}