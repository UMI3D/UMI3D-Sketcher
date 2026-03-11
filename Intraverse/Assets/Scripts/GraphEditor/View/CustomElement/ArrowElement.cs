using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class ArrowElement : VisualElement
    {
        private ushort[] indexes;

        public ArrowElement()
        {
            this.generateVisualContent += this.OnGenerateVisualContent;

            this.indexes = new ushort[3] { 0, 1, 2 };
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            var vertices = new Vertex[3];

            Rect rect = this.contentRect;

            Color color = this.resolvedStyle.color;
            color.a = 1;

            vertices[0] = new Vertex { position = new Vector3(0, 0, Vertex.nearZ), tint = color };
            vertices[1] = new Vertex { position = new Vector3(rect.width, rect.height / 2f, Vertex.nearZ), tint = color };
            vertices[2] = new Vertex { position = new Vector3(0, rect.height, Vertex.nearZ), tint = color };

            MeshWriteData mesh = mgc.Allocate(3, 3);
            mesh.SetAllVertices(vertices);
            mesh.SetAllIndices(this.indexes);
        }
    }
}