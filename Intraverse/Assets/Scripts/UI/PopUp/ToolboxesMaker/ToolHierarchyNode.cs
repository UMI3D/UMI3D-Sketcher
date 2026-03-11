using DigitalTwinMaker.ToolInspector;
using DigitalTwinMaker.UI;
using System;

namespace DigitalTwinMaker.PopUp.ToolBoxesMaker
{
    /// <summary>
    /// Represents a node within the toolboxes hierarchy for a tool.
    /// </summary>
    public class ToolHierarchyNode : ToolboxesHierarchyNode
    {
        private InformationEditionTool _toolInformation = new InformationEditionTool();

        private InformationEditionTool toolInformation
        {
            get => _toolInformation;
            set => _toolInformation = value;
        }

        public override int id { get => _toolInformation.id; protected set => _toolInformation.id = value; }

        /// <summary>
        /// Constructor used when a new empty tool is created in the pop up.
        /// </summary>
        /// <param name="hierarchy"></param>
        /// <param name="name"></param>
        public ToolHierarchyNode(CustomHierarchy hierarchy, string name) : base(hierarchy, name, -1)
        {
            toolInformation.label = name;
        }

        /// <summary>
        /// Constructor used when a new specific tool is created in the pop up.
        /// </summary>
        /// <param name="hierarchy"></param>
        /// <param name="name"></param>
        public ToolHierarchyNode(CustomHierarchy hierarchy, string name, string toolType) : base(hierarchy, name, -1)
        {
            toolInformation.label = name;
            SetTool(toolType);
        }

        /// <summary>
        /// Constructor used when a new specific tool is created from the PlayAPI.
        /// </summary>
        /// <param name="hierarchy"></param>
        /// <param name="name"></param>
        public ToolHierarchyNode(CustomHierarchy hierarchy, InformationEditionTool toolInfo) : base(hierarchy, toolInfo.label, toolInfo.id)
        {
            toolInformation = toolInfo;
        }

        /// <summary>
        /// Sets the toolType + sets the type of InformationEditionTool (a inherited type of InformationEditionTool)
        /// </summary>
        /// <param name="toolType"></param>
        /// <param name="resetId"></param>
        public void SetTool(string toolType, bool resetId = false)
        {
            toolInformation.type = toolType;

            try
            {
                Type type = ToolboxesMakerPopUp.GetInspectorType(toolType);
                Type toolInformationType = ((AbstractToolInspector)Activator.CreateInstance(type, this)).GetEditionToolInformationType();
                SetProperties((InformationEditionTool)Activator.CreateInstance(toolInformationType));
            }
            catch
            {
                UnityEngine.Debug.LogError("No inspector found for this tool : " + GetName() + " " + toolType);
            }

            if (resetId)
                id = -1;
        }

        public override void SetName(string name)
        {
            base.SetName(name);
            toolInformation.label = name;
        }

        /// <summary>
        /// Sets the properties for toolInformation without modifying tye values stored by default by a InformationEditionTool instance.
        /// </summary>
        /// <param name="info"></param>
        public void SetProperties(InformationEditionTool info)
        {
            info.id = toolInformation.id;
            info.label = toolInformation.label;
            info.isDefault = toolInformation.isDefault;
            info.type = toolInformation.type;

            toolInformation = info;
        }

        public InformationEditionTool GetInformation()
        {
            return toolInformation;
        }
    }

}
