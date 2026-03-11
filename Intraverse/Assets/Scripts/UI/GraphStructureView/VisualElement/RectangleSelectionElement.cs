using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.visualelement
{
    public class RectangleSelectionElement : VisualElement
    {
        private readonly int lineThickness = 1;

        private readonly int lineLenght = 7;

        public RectangleSelectionElement()
        {
            style.position = Position.Absolute;
            generateVisualContent += OnGenerateVisualContent;
            MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            //Draw all rectangle with a backgroung with 25% of opacity
            DrawSquare(new Vector2(0, 0), layout.width, layout.height, new Color(.25f, .25f, .25f, .25f), mgc);

            //Draw all edges
            DrawSquare(new Vector2(0, 0), layout.width, lineThickness, Color.black, mgc);
            DrawSquare(new Vector2(0, layout.height - lineThickness), layout.width, lineThickness, Color.black, mgc);
            DrawSquare(new Vector2(layout.width - lineThickness, 0), lineThickness, layout.height, Color.black, mgc);
            DrawSquare(new Vector2(0, 0), lineThickness, layout.height, Color.black, mgc);

            //Draw dotted lines for all edges
            int n = (int)layout.width / (2 * lineLenght);

            for (int i = 0; i < n; i++)
            {
                DrawSquare(new Vector2(2 * i * lineLenght, 0), lineLenght, lineThickness, Color.white, mgc);
                DrawSquare(new Vector2(2 * i * lineLenght, layout.height - lineThickness), lineLenght, lineThickness, Color.white, mgc);
            }

            float res = layout.width - n * 2 * lineLenght;
            if (res > 0)
            {
                DrawSquare(new Vector2(layout.width - res, 0), res, lineThickness, Color.white, mgc);
                DrawSquare(new Vector2(layout.width - res, layout.height - lineThickness), res, lineThickness, Color.white, mgc);
            }

            int m = (int)layout.height / (2 * lineLenght);
            for (int i = 0; i < m; i++)
            {
                var start = new Vector2(layout.width - lineThickness, 0);
                DrawSquare(start + new Vector2(0, 2 * i * lineLenght), lineThickness, lineLenght, Color.white, mgc);
                start.x = 0;
                DrawSquare(start + new Vector2(0, 2 * i * lineLenght), lineThickness, lineLenght, Color.white, mgc);
            }

            res = layout.height - m * 2 * lineLenght;
            if (res > 0)
            {
                var start = new Vector2(layout.width - lineThickness, 0);
                DrawSquare(start + new Vector2(0, layout.height - res), lineThickness, res, Color.white, mgc);
                DrawSquare(new Vector2(0, layout.height - res), lineThickness, res, Color.white, mgc);
            }
        }

        private void DrawSquare(Vector2 start, float width, float height, Color color, MeshGenerationContext mgc)
        {
            var vertices = new Vertex[]
            {
            new Vertex()
            {
                position = new Vector3(start.x, start.y, Vertex.nearZ),
                tint = color
            },
            new Vertex()
            {
                position = new Vector3(start.x + width, start.y + height, Vertex.nearZ),
                tint = color,
            },
            new Vertex()
            {
                position = new Vector3(start.x , start.y + height, Vertex.nearZ),
                tint = color,
            },
            new Vertex()
            {
                position = new Vector3(start.x, start.y, Vertex.nearZ),
                tint = color
            },
            new Vertex()
            {
                position = new Vector3(start.x + width, start.y, Vertex.nearZ),
                tint = color,
            },
            new Vertex()
            {
                position = new Vector3(start.x + width, start.y + height, Vertex.nearZ),
                tint = color,
            }
            };

            ushort[] indices = new ushort[] { 0, 1, 2, 3, 4, 5 };

            MeshWriteData mesh = mgc.Allocate(vertices.Length, indices.Length);
            mesh.SetAllVertices(vertices);
            mesh.SetAllIndices(indices);
        }
    }
}
