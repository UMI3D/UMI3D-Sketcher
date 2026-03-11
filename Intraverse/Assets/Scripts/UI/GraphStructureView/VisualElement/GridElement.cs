using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.visualelement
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
            generateVisualContent += OnGenerateVisualContent;
        }

        /// <summary>
        /// Constrcutor to create a grid VisualElement
        /// </summary>
        /// <param name="lineSpace">space between 2 lines</param>
        /// <param name="nbOfLinesByCase">number of lines to create a block</param>
        /// <param name="lineColor">color for line</param>
        /// <param name="caseColor">color for block</param>
        public GridElement(int lineSpace, int nbOfLinesByCase, Color lineColor, Color caseColor)
        {
            this.style.transformOrigin = new StyleTransformOrigin { value = new TransformOrigin { x = 0, y = 0, z = 0 } };

            generateVisualContent += OnGenerateVisualContent;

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
            Rect r = contentRect;
            if (r.width < 0.01f || r.height < 0.01f)
                return; // Skip rendering when too small.


            float width = layout.width;
            float height = layout.height;

            int nbOfHorizontalLines = (int)height / lineSpace;

            for (int i = 0; i < nbOfHorizontalLines; i++)
            {
                var a = new Vector3(0, lineSpace * i, 0);
                var b = new Vector3(width, lineSpace * i, 0);

                if (i % nbOfLinesByCase != 0)
                {
                    ConnectionElement.DrawCable(new Vector3[] { a, b }, 1, lineColor, mgc);
                }
            }

            int nbOfVerticalLines = (int)width / lineSpace;

            for (int i = 0; i < nbOfVerticalLines; i++)
            {
                var a = new Vector3(lineSpace * i, 0, 0);
                var b = new Vector3(lineSpace * i, height, 0);

                if (i % nbOfLinesByCase != 0)
                {
                    ConnectionElement.DrawCable(new Vector3[] { a, b }, 1, lineColor, mgc);
                }
            }

            // Bigger subdivision draw
            for (int i = 0; i < nbOfHorizontalLines; i++)
            {
                var a = new Vector3(0, lineSpace * i, 0);
                var b = new Vector3(width, lineSpace * i, 0);

                if (i % nbOfLinesByCase == 0)
                {
                    ConnectionElement.DrawCable(new Vector3[] { a, b }, 1, caseColor, mgc);
                }
            }

            for (int i = 0; i < nbOfVerticalLines; i++)
            {
                var a = new Vector3(lineSpace * i, 0, 0);
                var b = new Vector3(lineSpace * i, height, 0);

                if (i % nbOfLinesByCase == 0)
                {
                    ConnectionElement.DrawCable(new Vector3[] { a, b }, 1, caseColor, mgc);
                }
            }
        }
    }
}
