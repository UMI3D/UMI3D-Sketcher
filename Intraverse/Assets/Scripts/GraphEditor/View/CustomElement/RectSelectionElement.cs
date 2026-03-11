using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class RectSelectionElement : VisualElement
    {

        #region Fields

        private readonly int lineThickness = 1;

        private readonly int lineLenght = 7;

        #endregion

        #region Method

        public RectSelectionElement()
        {
            this.style.position = Position.Absolute;
            this.generateVisualContent += this.OnGenerateVisualContent;
            this.MarkDirtyRepaint();
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            //Draw all rectangle with a backgroung with 25% of opacity
            this.DrawSquare(new Vector2(0, 0), this.layout.width, this.layout.height, new Color(.25f, .25f, .25f, .25f), mgc);

            //Draw all edges
            this.DrawSquare(new Vector2(0, 0), this.layout.width, this.lineThickness, Color.black, mgc);
            this.DrawSquare(new Vector2(0, this.layout.height - this.lineThickness), this.layout.width, this.lineThickness, Color.black, mgc);
            this.DrawSquare(new Vector2(this.layout.width - this.lineThickness, 0), this.lineThickness, this.layout.height, Color.black, mgc);
            this.DrawSquare(new Vector2(0, 0), this.lineThickness, this.layout.height, Color.black, mgc);

            //Draw dotted lines for all edges
            int n = (int)this.layout.width / (2 * this.lineLenght);

            for (int i = 0; i < n; i++)
            {
                this.DrawSquare(new Vector2(2 * i * this.lineLenght, 0), this.lineLenght, this.lineThickness, Color.white, mgc);
                this.DrawSquare(new Vector2(2 * i * this.lineLenght, this.layout.height - this.lineThickness), this.lineLenght, this.lineThickness, Color.white, mgc);
            }

            float res = this.layout.width - (n * 2 * this.lineLenght);
            if (res > 0)
            {
                this.DrawSquare(new Vector2(this.layout.width - res, 0), res, this.lineThickness, Color.white, mgc);
                this.DrawSquare(new Vector2(this.layout.width - res, this.layout.height - this.lineThickness), res, this.lineThickness, Color.white, mgc);
            }

            int m = (int)this.layout.height / (2 * this.lineLenght);
            for (int i = 0; i < m; i++)
            {
                var start = new Vector2(this.layout.width - this.lineThickness, 0);
                this.DrawSquare(start + new Vector2(0, 2 * i * this.lineLenght), this.lineThickness, this.lineLenght, Color.white, mgc);
                start.x = 0;
                this.DrawSquare(start + new Vector2(0, 2 * i * this.lineLenght), this.lineThickness, this.lineLenght, Color.white, mgc);
            }

            res = this.layout.height - (m * 2 * this.lineLenght);
            if (res > 0)
            {
                var start = new Vector2(this.layout.width - this.lineThickness, 0);
                this.DrawSquare(start + new Vector2(0, this.layout.height - res), this.lineThickness, res, Color.white, mgc);
                this.DrawSquare(new Vector2(0, this.layout.height - res), this.lineThickness, res, Color.white, mgc);
            }
        }

        private void DrawSquare(Vector2 start, float width, float height, Color color, MeshGenerationContext mgc)
        {
            var vertices = new Vertex[]
            {
            new()
            {
                position = new Vector3(start.x, start.y, Vertex.nearZ),
                tint = color
            },
            new()
            {
                position = new Vector3(start.x + width, start.y + height, Vertex.nearZ),
                tint = color,
            },
            new()
            {
                position = new Vector3(start.x , start.y + height, Vertex.nearZ),
                tint = color,
            },
            new()
            {
                position = new Vector3(start.x, start.y, Vertex.nearZ),
                tint = color
            },
            new()
            {
                position = new Vector3(start.x + width, start.y, Vertex.nearZ),
                tint = color,
            },
            new()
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

        #endregion
    }
}

