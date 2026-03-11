using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View
{
    /// <summary>
    /// Visual element to display a grid.
    /// </summary>
    public class GridElement : VisualElement
    {
        #region Fields

        /// <summary>
        /// Space between two lines.
        /// </summary>
        private int lineSpace = 50;

        /// <summary>
        /// Number of lines to create a block.
        /// </summary>
        private int nbOfLinesByCase = 5;

        /// <summary>
        /// Color used to display a line.
        /// </summary>
        private Color lineColor;

        /// <summary>
        /// Color used to display a block line.
        /// </summary>
        private Color caseColor;

        #endregion

        public new class UxmlFactory : UxmlFactory<GridElement, UxmlTraits> { }
        public new class UxmlTraits : VisualElement.UxmlTraits { }

        public GridElement()
        {
            this.generateVisualContent += OnGenerateVisualContent;
        }

        /// <summary>
        /// Constructor to create a grid VisualElement
        /// </summary>
        /// <param name="lineSpace">space between 2 lines</param>
        /// <param name="nbOfLinesByCase">number of lines to create a block</param>
        /// <param name="lineColor">color for line</param>
        /// <param name="caseColor">color for block</param>
        public GridElement(int lineSpace, int nbOfLinesByCase, Color lineColor, Color caseColor)
        {
            this.style.transformOrigin = new StyleTransformOrigin { value = new TransformOrigin { x = 0, y = 0, z = 0 } };

            this.generateVisualContent += OnGenerateVisualContent;

            Set(lineSpace, nbOfLinesByCase, lineColor, caseColor);
        }

        /// <summary>
        /// Modfies grid's properties.
        /// </summary>
        /// <param name="lineSpace"></param>
        /// <param name="nbOfLinesByCase"></param>
        /// <param name="lineColor"></param>
        /// <param name="caseColor"></param>
        public void Set(int lineSpace, int nbOfLinesByCase, Color lineColor, Color caseColor)
        {
            this.lineSpace = lineSpace;
            this.lineColor = lineColor;
            this.nbOfLinesByCase = nbOfLinesByCase;
            this.caseColor = caseColor;

            MarkDirtyRepaint();
        }

        /// <summary>
        /// Generates the VisualElement.
        /// </summary>
        /// <param name="mgc"></param>
        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            Rect r = this.contentRect;
            if (r.width < 0.01f || r.height < 0.01f)
                return; // Skip rendering when too small.

            float width = this.layout.width;
            float height = this.layout.height;

            int nbOfHorizontalLines = (int)height / this.lineSpace;

            Vector2 a, b;

            for (int i = 0; i < nbOfHorizontalLines; i++)
            {
                a = new Vector2(0, this.lineSpace * i);
                b = new Vector2(width, this.lineSpace * i);

                if (i % this.nbOfLinesByCase != 0)
                {
                    DrawLine(mgc.painter2D, a, b, this.lineColor, 1);
                }
            }

            int nbOfVerticalLines = (int)width / this.lineSpace;

            for (int i = 0; i < nbOfVerticalLines; i++)
            {
                a = new Vector2(this.lineSpace * i, 0);
                b = new Vector2(this.lineSpace * i, height);

                if (i % this.nbOfLinesByCase != 0)
                {
                    DrawLine(mgc.painter2D, a, b, this.lineColor, 1);
                }
            }

            // Bigger subdivision draw
            for (int i = 0; i < nbOfHorizontalLines; i++)
            {
                a = new Vector2(0, this.lineSpace * i);
                b = new Vector2(width, this.lineSpace * i);

                if (i % this.nbOfLinesByCase == 0)
                {
                    DrawLine(mgc.painter2D, a, b, this.caseColor, 1);
                }
            }

            for (int i = 0; i < nbOfVerticalLines; i++)
            {
                a = new Vector2(this.lineSpace * i, 0);
                b = new Vector2(this.lineSpace * i, height);

                if (i % this.nbOfLinesByCase == 0)
                {
                    DrawLine(mgc.painter2D, a, b, this.caseColor, 1);
                }
            }
        }

        private void DrawLine(Painter2D painter, Vector2 start, Vector2 end, Color color, int thickness)
        {
            painter.BeginPath();
            painter.MoveTo(start);
            painter.LineTo(end);
            painter.lineWidth = thickness;
            painter.strokeColor = color;
            painter.Stroke();
        }
    }
}
