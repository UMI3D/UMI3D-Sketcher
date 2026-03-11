using UnityEngine;

namespace Dreamtime.Gizmos
{
    /// <summary>
    /// Utility methods to draw gizmos that represents icons.
    /// </summary>
    public static class PicturalGizmo
    {
        /// <summary>
        /// Draw an anchor icon as a gizmo.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="direction"></param>
        /// <param name="normal"></param>
        /// <param name="size"></param>
        public static void DrawAnchor(Vector3 center, Vector3 direction, Vector3 normal, float size, Color color = default)
        {
            GizmoDrawer.ModifiableMaterial.SetPass(0);

            GL.PushMatrix();

            var m = Matrix4x4.TRS(center, Quaternion.LookRotation(direction, normal), Vector3.one);
            GL.MultMatrix(m);

            float unit = size / 8f;
            color = color == default ? Color.gray : color;
            GL.Begin(GL.LINES);
            {
                GL.Color(color);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * 2 * Vector3.right);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * 2 * Vector3.left);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * 2 * Vector3.up);

                GL.Vertex(unit * 2 * Vector3.up);
                GL.Vertex(unit * (Vector3.up * 3 + Vector3.left));

                GL.Vertex(unit * (Vector3.up * 3 + Vector3.left));
                GL.Vertex(unit * 4 * Vector3.up);

                GL.Vertex(unit * 4 * Vector3.up);
                GL.Vertex(unit * (Vector3.up * 3 + Vector3.right));

                GL.Vertex(unit * (Vector3.up * 3 + Vector3.right));
                GL.Vertex(unit * 2 * Vector3.up);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * 4 * Vector3.down);

                GL.Vertex(unit * 4 * Vector3.down);
                GL.Vertex(unit * (2 * Vector3.down + 2 * Vector3.left));

                GL.Vertex(unit * 4 * Vector3.down);
                GL.Vertex(unit * (2 * Vector3.down + 2 * Vector3.right));
            }

            GL.End();

            GL.PopMatrix();
        }

        /// <summary>
        /// Draw a chain icon as a gizmo.
        /// </summary>
        /// <param name="center"></param>
        /// <param name="direction"></param>
        /// <param name="normal"></param>
        /// <param name="size"></param>
        public static void DrawChain(Vector3 center, Vector3 direction, Vector3 normal, float size, Color color = default)
        {
            GizmoDrawer.ModifiableMaterial.SetPass(0);

            GL.PushMatrix();

            var m = Matrix4x4.TRS(center, Quaternion.LookRotation(direction, normal), Vector3.one);
            GL.MultMatrix(m);

            float unit = size / 8f;
            color = color == default ? Color.gray : color;

            GL.Begin(GL.LINES);
            {
                GL.Color(color);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * (Vector3.right + Vector3.up));

                GL.Vertex(unit * (Vector3.right + Vector3.up));
                GL.Vertex(unit * (2 * Vector3.right + Vector3.up));

                GL.Vertex(unit * (2 * Vector3.right + Vector3.up));
                GL.Vertex(unit * (3 * Vector3.right));

                GL.Vertex(unit * (3 * Vector3.right));
                GL.Vertex(unit * (2 * Vector3.right - Vector3.up));

                GL.Vertex(unit * (2 * Vector3.right - Vector3.up));
                GL.Vertex(unit * (Vector3.right - Vector3.up));

                GL.Vertex(unit * (Vector3.right - Vector3.up));
                GL.Vertex(Vector3.zero);

                GL.Vertex(Vector3.zero);
                GL.Vertex(unit * (Vector3.left + Vector3.up));

                GL.Vertex(unit * (Vector3.left + Vector3.up));
                GL.Vertex(unit * (2 * Vector3.left + Vector3.up));

                GL.Vertex(unit * (2 * Vector3.left + Vector3.up));
                GL.Vertex(unit * (3 * Vector3.left));

                GL.Vertex(unit * (3 * Vector3.left));
                GL.Vertex(unit * (2 * Vector3.left - Vector3.up));

                GL.Vertex(unit * (2 * Vector3.left - Vector3.up));
                GL.Vertex(unit * (Vector3.left - Vector3.up));

                GL.Vertex(unit * (Vector3.left - Vector3.up));
                GL.Vertex(Vector3.zero);
            }

            GL.End();

            GL.PopMatrix();
        }
    }
}
