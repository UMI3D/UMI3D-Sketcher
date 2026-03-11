using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.GraphEditor.Controller.Node.UtilityString
{
    [NodeLabel("Utility/Try Cast")]
    [NodeFilters(NodeFilters.CORE)]
    public class TryCastNode : AbstractNodeController
    {
        private GraphAnchor typeInAnchor, valueInAnchor;
        private GraphAnchor triggerOutAnchor, valueOutAnchor, errorOutAnchor;

        public static readonly Dictionary<string, string> availableTypes = new()
        {
            {"Graph", "Intraverse.GraphEditor.Common.Model.Graph, Intraverse.GraphEditor.Common, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null" },
            {"Graph Instance", "Intraverse.GraphEditor.Controller.IGraphController, Intraverse.GraphEditor.Controller, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null" },
            {"String", "System.String, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"},
            {"Int", "System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"},
            {"Float", "System.Single, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"},
            {"Bool", "System.Boolean, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"},
            {"Vector 2", "UnityEngine.Vector2, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Vector 3", "UnityEngine.Vector3, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Vector 4", "UnityEngine.Vector4, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Quaternion", "UnityEngine.Quaternion, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Any", "System.Object, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"},
            {"3D Object", "DigitalTwinMaker.Scene.AbstractAsset, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"UMI3D Object", "umi3d.edk.UMI3DNode, UMI3D.EDK.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Resource Asset", "DigitalTwinMaker.Connector.ResourceInformation, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Event", "Intraverse.EventModule.Common.IntraverseEvent, Intraverse.EventModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Operation", "Intraverse.GraphEditor.Implementation.Controller.ProcessOperationEvent, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Material", "umi3d.edk.MaterialSO, UMI3D.EDK.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Component", "DigitalTwinMaker.Scene.AbstractComponent, Dreamtime, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Color", "UnityEngine.Color, UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"User", "umi3d.edk.UMI3DUser, UMI3D.EDK.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Interaction", "umi3d.edk.interaction.AbstractInteraction, UMI3D.EDK.InteractionSystem, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Tool", "umi3d.edk.interaction.AbstractTool, UMI3D.EDK.InteractionSystem, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
            {"Binding", "umi3d.edk.userCapture.binding.BoneBinding, UMI3D.EDK.UserCapture, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"},
        };

        public TryCastNode(IGraphController controller) : base(controller)
        {
            this.Inputs[1].Trigger("String"); // Default type
        }

        protected override void DefineNode()
        {
            this.Node.Tooltip = "Tries to convert any value to a certain type.\nIf conversion is not successful, the result output will be null";
        }

        protected override void DefineInputsAndOutputs()
        {
            string filter = string.Join(";", availableTypes.Keys);

            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(TryCast)
                    .Build(),
                CreateValueInAnchor("Type", typeof(string))
#if UNITY_REFERENCES
                    .Filter(Intraverse.Common.GenericUIElement.InputFieldFactory.OPTIONS_FILTER + filter)
#endif
                    .OnTrigger(SetType)
                    .Tooltip("Type to which the input value should be converted")
                    .ValueInteractable()
                    .Build(out this.typeInAnchor),
                CreateValueInAnchor("Value", typeof(object))
                    .Tooltip("Value to convert")
                    .Build(out this.valueInAnchor)
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
                CreateValueOutAnchor("Result", typeof(object))
                    .Build(out this.valueOutAnchor),
                CreateTriggerOutAnchor("Error")
                    .Build(out this.errorOutAnchor)
            };
        }

        private void SetType(GraphAnchor anchor, object value)
        {
            anchor.Value = value;

            string oldType = this.valueOutAnchor.Type;
            System.Type targetType = typeof(object);
            if (availableTypes.TryGetValue(value as string ?? string.Empty, out string targetTypeStr))
            {
                targetType = System.Type.GetType(targetTypeStr) ?? typeof(object);
            }

            this.valueOutAnchor.Type = targetType.AssemblyQualifiedName;

            NotifyViewSetEntity(this.valueOutAnchor);

            if (!GraphObjectConverter.AreTypesCompatible(oldType, value as string))
            {
                foreach (GraphLink link in this.valueOutAnchor.Links.ToList())
                {
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                }
            }
        }

        private void TryCast(GraphAnchor anchor, object value)
        {
            string targetTypeStr = this.typeInAnchor.Value as string ?? string.Empty;

            if (!availableTypes.TryGetValue(targetTypeStr, out string targetType))
            {
                this.GraphController.Logger.LogError($"TryCastNode: Type '{targetTypeStr}' not found in available types.");
                this.valueOutAnchor.Value = null;
                this.errorOutAnchor.TriggerObservers();
                return;
            }

            object inputValue = GraphObjectConverter.TryConvertFromType(System.Type.GetType(targetType), this.valueInAnchor.Value);

            if (inputValue != null)
            {
                this.valueOutAnchor.Value = inputValue;
                this.triggerOutAnchor.TriggerObservers();
            }
            else
            {
                this.valueOutAnchor.Value = null;
                this.errorOutAnchor.TriggerObservers();
            }
        }
    }
}