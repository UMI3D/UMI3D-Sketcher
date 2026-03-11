using Intraverse.GraphEditor.Common;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.Editor
{
    public class GraphColorWindow : EditorWindow
    {
        private static Dictionary<string, (Color bck, Color hoverColor)> additionalColors = new()
        {
#if UNITY_REFERENCES
            {"UMI3DUser",   GraphEditorColor.userColor},
            {"UMI3DNode",   GraphEditorColor.objectColor},
            {"ResourceInformation",   GraphEditorColor.resourceInformationColor},
            {"Event",   GraphEditorColor.eventColor},
            {"Interaction",   GraphEditorColor.interactionColor},
            {"PoseAnimation",   GraphEditorColor.poseAnimationColor},
#endif
        };

        [MenuItem("Sketcher/Graph Editor/Graph Color Preview")]
        public static void ShowExample()
        {
            GraphColorWindow wnd = GetWindow<GraphColorWindow>();
            wnd.titleContent = new GUIContent("GraphColorWindow");
        }

        public void CreateGUI()
        {
            VisualElement root = this.rootVisualElement;

            root.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Scripts/GraphEditor/UXML/graph-editor-color.uss"));

            ScrollView container = new();
            container.style.flexGrow = 1;
            root.Add(container);

            container.contentContainer.style.paddingBottom = container.contentContainer.style.paddingTop = container.contentContainer.style.paddingRight = container.contentContainer.style.paddingLeft = 10;

            VisualElement title = new Label("Graph Color Preview");
            title.style.fontSize = 16;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginBottom = 10;
            container.Add(title);

            string subTitle = "This class display the different colors used by the Graph Editor by node headers and anchors (you can hover previews).\n\n";
            subTitle += "<i>If a color is not directly set in GraphEditorColor.colorByTypes; please add the preview manually in GraphColorWindow.additionalColors.</i>";

            VisualElement subTitleLabel = new Label(subTitle);
            subTitleLabel.style.whiteSpace = WhiteSpace.Normal;
            subTitleLabel.style.marginBottom = 10;
            container.Add(subTitleLabel);

            VisualElement colorChart = new();
            container.Add(colorChart);
            colorChart.style.alignSelf = Align.Center;
            colorChart.style.borderTopWidth = colorChart.style.borderLeftWidth = colorChart.style.borderRightWidth = 1;
            colorChart.style.borderTopColor = colorChart.style.borderLeftColor = colorChart.style.borderRightColor = Color.grey;
            colorChart.style.width = new Length(80, LengthUnit.Percent);

            VisualElement colorChartHeader = new();
            colorChartHeader.style.flexDirection = FlexDirection.Row;
            colorChartHeader.style.height = 30;
            colorChartHeader.style.borderBottomWidth = 2;
            colorChartHeader.style.borderBottomColor = Color.grey;

            colorChart.Add(colorChartHeader);
            VisualElement colorChartHeaderType = new Label("<b>Type</b>");
            colorChartHeaderType.style.width = new Length(50, LengthUnit.Percent);
            colorChartHeaderType.style.unityTextAlign = TextAnchor.MiddleCenter;
            colorChartHeaderType.style.borderRightWidth = 1;
            colorChartHeaderType.style.borderRightColor = Color.grey;
            colorChartHeader.Add(colorChartHeaderType);
            VisualElement colorChartHeaderColor = new Label("<b>Preview</b>");
            colorChartHeaderColor.style.width = new Length(50, LengthUnit.Percent);
            colorChartHeaderColor.style.unityTextAlign = TextAnchor.MiddleCenter;
            colorChartHeader.Add(colorChartHeaderColor);
#if UNITY_REFERENCES
            colorChart.Add(CreatePreview("Default", GraphEditorColor.defaultColor));

            foreach ((Type type, (Color, Color) color) in GraphEditorColor.ColorByTypes)
            {
                colorChart.Add(this.CreatePreview(type.Name, color));
            }

            foreach ((string name, (Color, Color) color) in additionalColors)
            {
                colorChart.Add(this.CreatePreview(name, color));
            }

            colorChart.Add(CreatePreview("Enum", GraphEditorColor.enumColor));
#endif
        }

        private VisualElement CreatePreview(string name, (Color bck, Color hover) color)
        {
            VisualElement chartEntry = new();
            chartEntry.style.flexDirection = FlexDirection.Row;
            chartEntry.style.height = 30;
            chartEntry.style.borderBottomWidth = 1;
            chartEntry.style.borderBottomColor = Color.grey;

            VisualElement chartEntryName = new Label(name);
            chartEntryName.style.width = new Length(50, LengthUnit.Percent);
            chartEntryName.style.unityTextAlign = TextAnchor.MiddleCenter;
            chartEntryName.style.borderRightWidth = 1;
            chartEntryName.style.borderRightColor = Color.grey;
            chartEntry.Add(chartEntryName);

            VisualElement chartEntryColorContainer = new();
            chartEntryColorContainer.style.width = new Length(50, LengthUnit.Percent);
            chartEntryColorContainer.style.alignItems = Align.Center;
            chartEntryColorContainer.style.justifyContent = Justify.Center;
            chartEntry.Add(chartEntryColorContainer);

            VisualElement preview = new();
            preview.style.width = new Length(60, LengthUnit.Percent);
            preview.style.height = new Length(75, LengthUnit.Percent);
            preview.style.backgroundColor = color.bck;
            preview.RegisterCallback<MouseEnterEvent>(e => preview.style.backgroundColor = color.hover);
            preview.RegisterCallback<MouseLeaveEvent>(e => preview.style.backgroundColor = color.bck);
            chartEntryColorContainer.Add(preview);

            return chartEntry;
        }
    }
}

