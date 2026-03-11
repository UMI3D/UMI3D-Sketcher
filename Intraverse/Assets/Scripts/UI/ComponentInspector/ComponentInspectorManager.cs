using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.ComponentInspector
{
    public class ComponentInspectorManager : inetum.unityUtils.SingleBehaviour<ComponentInspectorManager>
    {
        public List<ComponentsUI> componentsUI;

        [field: SerializeField]
        public List<ComponentsUI> AddonComponentsUI { get; set; } = new List<ComponentsUI>();

        [Space]

        public List<ToolUI> toolsUI;

        [Space]

        public VisualTreeAsset emptyToolUI;

        [Space]

        public VisualTreeAsset componentMaterialUI;

        public ComponentsUI FindComponentsUI(string componentName)
        {
            ComponentsUI res = this.componentsUI.Find(c => c.componentUIName == componentName);
            if (res.inspectorUI == null)
                res = this.AddonComponentsUI.Find(c => c.componentUIName == componentName);
            return res;
        }

        public ToolUI FindToolUI(string toolType)
        {
            return this.toolsUI.Find(t => t.toolType == toolType);
        }

        [System.Serializable]
        public struct ComponentsUI
        {
            public string componentUIName;
            public VisualTreeAsset inspectorUI;
            public Texture2D componentIcon;
        }

        [System.Serializable]
        public struct ToolUI
        {
            public string toolType;
            public VisualTreeAsset inspectorUI;
            public string description;
            public Sprite icon;
        }
    }
}

