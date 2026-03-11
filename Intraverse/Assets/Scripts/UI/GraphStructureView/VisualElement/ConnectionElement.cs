using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

namespace dtm.graphview.visualelement
{
    public class ConnectionElement : VisualElement
    {
        /// <summary>
        /// Point where the connection starts.
        /// </summary>
        private Vector2 startPoint;

        /// <summary>
        /// Point where the connection ends.
        /// </summary>
        private Vector2 endPoint;

        /// <summary>
        /// Number of points which composed the element.
        /// </summary>
        private readonly int numberOfPoints;

        /// <summary>
        /// Thickness of the element.
        /// </summary>
        private readonly float thickness;

        /// <summary>
        /// Should end point follows mouse position ?
        /// </summary>
        private readonly bool followMouse = false;

        /// <summary>
        /// Points used to render the element.
        /// </summary>
        private readonly List<Vector2> points;

        /// <summary>
        /// Getter/setter for <see cref="startPoint"/>.
        /// </summary>
        public Vector2 StartPoint
        {
            get => startPoint;
            set
            {
                startPoint = value;
                UpdateBounds();
            }
        }

        /// <summary>
        /// Getter/setter for <see cref="endPoint"/>.
        /// </summary>
        public Vector2 EndPoint
        {
            get => endPoint;
            set
            {
                endPoint = value;
                UpdateBounds();
            }
        }

        /// <summary>
        /// Is the connection displayed straight instead of a curve ?
        /// </summary>
        private bool displayStraight = false;

        /// <summary>
        /// Getter/setter for <see cref="displayStraight"/>;
        /// </summary>
        public bool DisplayStraight
        {
            get => displayStraight;
            set
            {
                displayStraight = value;
                MarkDirtyRepaint();
            }
        }

        /// <summary>
        /// Constructs a new Connection VisualElement.
        /// </summary>
        /// <param name="numberOfPoints"></param>
        /// <param name="thickness"></param>
        /// <param name="followMouse"></param>
        public ConnectionElement(int numberOfPoints, float thickness, bool followMouse = false)
        {
            generateVisualContent += OnGenerateVisualContent;

            this.numberOfPoints = numberOfPoints;
            this.thickness = thickness;
            this.followMouse = followMouse;

            points = new List<Vector2>();

            var defaultColor = new Color(0.5f, 0.5f, 0.5f);
            style.color = defaultColor;

            RegisterCallback<MouseEnterEvent>(e => style.color = Color.white);
            RegisterCallback<MouseOutEvent>(e => style.color = defaultColor);
        }

        private void UpdateBounds()
        {
            var min = Vector2.Min(startPoint, endPoint);
            var max = Vector2.Max(startPoint, endPoint);

            style.left = min.x;
            style.top = min.y;
            style.width = max.x - min.x;
            style.height = Mathf.Max(max.y - min.y, 2);

            MarkDirtyRepaint();
        }

        private bool isLine = false;

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            Rect r = contentRect;

            Color color = resolvedStyle.color;

            var min = Vector2.Min(startPoint, endPoint);
            Vector2 relA = startPoint - min;
            Vector2 relB = endPoint - min;
            float middle = Mathf.Abs(relA.x - relB.x) / 2;

            Vector2 relAControlPoint;
            Vector2 relBControlPoint;

            if (followMouse)
            {
                relAControlPoint = relA + ((endPoint.x > startPoint.x) ? 1 : -1) * Vector2.right * middle;
                relBControlPoint = relB - ((endPoint.x > startPoint.x) ? 1 : -1) * Vector2.right * middle;
            }
            else
            {
                relAControlPoint = relA + Vector2.right * middle;
                relBControlPoint = relB - Vector2.right * middle;
            }

            points.Clear();

            if (Mathf.Abs(relA.y - relB.y) < 5 || displayStraight)
            {
                DrawCable(new Vector3[] { relA, relB }, thickness, color, mgc);
                points.Add(relA);
                points.Add(relB);
                isLine = true;
            }
            else
            {
                isLine = false;
                float increment = 1 / (float)numberOfPoints;
                for (int i = 0; i < numberOfPoints; i += 1)
                {
                    float t1 = increment * i;
                    float t2 = increment * (i + 1);

                    Vector3 p1 = GetBezier(relA, relAControlPoint, relBControlPoint, relB, t1);
                    Vector3 p2 = GetBezier(relA, relAControlPoint, relBControlPoint, relB, t2);
                    DrawCable(new Vector3[] { p1, p2 }, thickness, color, mgc);

                    if (i != numberOfPoints - 1)
                        points.Add(p1);
                    else
                    {
                        points.Add(p1);
                        points.Add(p2);
                    }
                }
            }
        }

        public static void DrawCable(Vector3[] points, float thickness, Color color, MeshGenerationContext context)
        {
            var vertices = new List<Vertex>();
            var indices = new List<ushort>();

            for (int i = 0; i < points.Length - 1; i++)
            {
                Vector3 pointA = points[i];
                Vector3 pointB = points[i + 1];

                float angle = Mathf.Atan2(pointB.y - pointA.y, pointB.x - pointA.x);
                float offsetX = thickness / 2 * Mathf.Sin(angle);
                float offsetY = thickness / 2 * Mathf.Cos(angle);

                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointA.x + offsetX, pointA.y - offsetY, Vertex.nearZ),
                    tint = color
                });
                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointB.x + offsetX, pointB.y - offsetY, Vertex.nearZ),
                    tint = color
                });
                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointB.x - offsetX, pointB.y + offsetY, Vertex.nearZ),
                    tint = color
                });
                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointB.x - offsetX, pointB.y + offsetY, Vertex.nearZ),
                    tint = color
                });
                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointA.x - offsetX, pointA.y + offsetY, Vertex.nearZ),
                    tint = color
                });
                vertices.Add(new Vertex()
                {
                    position = new Vector3(pointA.x + offsetX, pointA.y - offsetY, Vertex.nearZ),
                    tint = color
                });

                ushort indexOffset(int value)
                {
                    return (ushort)(value + (i * 6));
                }

                indices.Add(indexOffset(0));
                indices.Add(indexOffset(1));
                indices.Add(indexOffset(2));
                indices.Add(indexOffset(3));
                indices.Add(indexOffset(4));
                indices.Add(indexOffset(5));
            }

            MeshWriteData mesh = context.Allocate(vertices.Count, indices.Count);
            mesh.SetAllVertices(vertices.ToArray());
            mesh.SetAllIndices(indices.ToArray());
        }

        private Vector3 GetBezier(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t)
        {
            Vector3 p;
            float a1 = Mathf.Pow((1 - t), 3);
            float a2 = Mathf.Pow((1 - t), 2) * 3 * t;
            float a3 = 3 * t * t * (1 - t);
            float a4 = t * t * t;
            p.x = a1 * p1.x + a2 * p2.x + a3 * p3.x + a4 * p4.x;
            p.y = a1 * p1.y + a2 * p2.y + a3 * p3.y + a4 * p4.y;
            p.z = Vertex.nearZ;
            return p;
        }

        private readonly float detectionEpsilon = 5;

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        /// <param name="localPoint"></param>
        /// <returns></returns>
        public override bool ContainsPoint(Vector2 localPoint)
        {
            if (this.followMouse)
                return false;

            bool containsPoint = base.ContainsPoint(localPoint);

            if (!containsPoint)
            {
                return false;
            }
            else if (!isLine)
            {
                for (int i = 0; i < numberOfPoints - 1; i++)
                {
                    if (Vector2.Distance(points[i], localPoint) + Vector2.Distance(points[i + 1], localPoint) <= Vector2.Distance(points[i], points[i + 1]) + detectionEpsilon)
                        return true;
                }

                return false;
            }
            else
            {
                Vector2 v = new Vector2(EndPoint.x - StartPoint.x, EndPoint.y - StartPoint.y).normalized;
                Vector3 diagonalNormal = Quaternion.Euler(0, 0, 90) * v;

                float coeff = (v.y / v.x);

                if (coeff < 0)
                {
                    localPoint.y = localBound.height - localPoint.y;
                    diagonalNormal.x *= -1;
                }

                float distance = Mathf.Abs(Vector3.Dot(diagonalNormal, localPoint));

                return distance < detectionEpsilon;
            }
        }
    }
}
