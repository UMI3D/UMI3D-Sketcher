using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class LinkElement : VisualElement
    {
        /// <summary>
        /// Default line offset when the element is displayed as a line.
        /// </summary>
        private static readonly Vector2 lineOffset = new(15, 0);

        #region Fields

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
        /// Should end point follows mouse position ?
        /// </summary>
        private readonly bool followMouse = false;

        /// <summary>
        /// Points used to render the element.
        /// </summary>
        private readonly List<Vector2> points;

        /// <summary>
        /// Element to display a flow feedback along the link.
        /// </summary>
        private VisualElement flowFeedback;

        /// <summary>
        /// Duration (ms) of the flow animation.
        /// </summary>
        private int feedbackAnimationDurationMs = 500;

        /// <summary>
        /// Getter/setter for <see cref="startPoint"/>.
        /// </summary>
        public Vector2 StartPoint
        {
            get => this.startPoint;
            set
            {
                this.startPoint = value;
                UpdateBounds();
            }
        }

        /// <summary>
        /// Getter/setter for <see cref="endPoint"/>.
        /// </summary>
        public Vector2 EndPoint
        {
            get => this.endPoint;
            set
            {
                this.endPoint = value;
                UpdateBounds();
            }
        }

        Color defaultColor;
        public Color DefaultColor
        {
            get => this.defaultColor;
            set
            {
                this.defaultColor = value;
                this.style.color = this.defaultColor;
            }
        }

        Color hoverColor;
        public Color HoverColor
        {
            get => this.hoverColor;
            set
            {
                this.hoverColor = value;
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
            get => this.displayStraight;
            set
            {
                this.displayStraight = value;
                MarkDirtyRepaint();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Constructs a new Connection VisualElement.
        /// </summary>
        /// <param name="numberOfPoints"></param>
        /// <param name="thickness"></param>
        /// <param name="followMouse"></param>
        public LinkElement(int numberOfPoints, bool followMouse = false)
        {
            AddToClassList("graph-link");

            this.generateVisualContent += OnGenerateVisualContent;

            this.numberOfPoints = numberOfPoints;
            this.followMouse = followMouse;
            this.usageHints = UsageHints.DynamicTransform;
            this.style.position = Position.Absolute;

            this.points = new List<Vector2>();

            this.defaultColor = new Color(0.5f, 0.5f, 0.5f);
            this.style.color = this.DefaultColor;
            this.HoverColor = Color.white;

            RegisterCallback<MouseEnterEvent>(e => this.style.color = this.HoverColor);
            RegisterCallback<MouseOutEvent>(e => this.style.color = this.DefaultColor);

            this.flowFeedback = new VisualElement();
            this.flowFeedback.AddToClassList("graph-link__flow-feedback");
            this.flowFeedback.style.position = Position.Absolute;

        }

        private void UpdateBounds()
        {
            var min = Vector2.Min(this.startPoint, this.endPoint);
            var max = Vector2.Max(this.startPoint, this.endPoint);

            this.style.width = max.x - min.x;
            this.style.height = Mathf.Max(max.y - min.y, 2);

            this.style.top = 0;
            this.style.left = 0;

            this.transform.position = min;

            MarkDirtyRepaint();
        }

        private bool isLine = false;

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            Vector2 relA = this.startPoint - (Vector2)this.transform.position;
            Vector2 relB = this.endPoint - (Vector2)this.transform.position;

            float middle = Mathf.Abs(relA.x - relB.x) / 2;

            Vector2 relAControlPoint;
            Vector2 relBControlPoint;

            if (this.followMouse)
            {
                relAControlPoint = relA + (((this.endPoint.x > this.startPoint.x) ? 1 : -1) * (Vector2.right * middle));
                relBControlPoint = relB - (((this.endPoint.x > this.startPoint.x) ? 1 : -1) * (Vector2.right * middle));
            }
            else
            {
                relAControlPoint = relA + (Vector2.right * middle);
                relBControlPoint = relB - (Vector2.right * middle);
            }

            this.points.Clear();

            if (Mathf.Abs(relA.y - relB.y) < 5 || this.displayStraight)
            {
                DrawLine(relA, relB, GetColor(), mgc);

                this.points.Add(relA);
                this.points.Add(relA + lineOffset);
                this.points.Add(relB - lineOffset);
                this.points.Add(relB);

                this.isLine = true;
            }
            else
            {
                this.isLine = false;
                float increment = 1 / (float)this.numberOfPoints;

                // Points are computed for ContainsPoint method.
                for (int i = 0; i < this.numberOfPoints; i += 1)
                {
                    float t1 = increment * i;
                    float t2 = increment * (i + 1);

                    Vector3 p1 = GetBezier(relA, relAControlPoint, relBControlPoint, relB, t1);
                    Vector3 p2 = GetBezier(relA, relAControlPoint, relBControlPoint, relB, t2);

                    if (i != this.numberOfPoints - 1)
                    {
                        this.points.Add(p1);
                    }
                    else
                    {
                        this.points.Add(p1);
                        this.points.Add(p2);
                    }
                }

                DrawCurve(relA, relAControlPoint, relBControlPoint, relB, GetColor(), mgc);
            }
        }

        /// <summary>
        /// Returns start and end link color. If not equals a gradient will be displayed.
        /// </summary>
        /// <param name="progress">In range [0; 1]</param>
        /// <returns></returns>
        protected virtual (Color start, Color end) GetColor() => (this.resolvedStyle.color, this.resolvedStyle.color);

        private void DrawLine(Vector2 start, Vector2 end, (Color start, Color end) colors, MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;

            painter.BeginPath();
            painter.MoveTo(start);
            painter.LineTo(start + lineOffset);
            painter.LineTo(end - lineOffset);
            painter.LineTo(end);

            if (colors.start == colors.end)
                painter.strokeColor = colors.start;
            else
                painter.strokeGradient = GetGradient(colors.start, colors.end);
            painter.lineWidth = GetThickness();
            painter.lineJoin = LineJoin.Bevel;
            painter.Stroke();
        }

        /// <summary>
        /// Draw a bezier curve from <paramref name="start"/> to <paramref name="end"/>.
        /// </summary>
        /// <param name="start"></param>
        /// <param name="p1">Control point associated to start</param>
        /// <param name="p2">Control point associated to end</param>
        /// <param name="end"></param>
        /// <param name="startColor"></param>
        /// <param name="color"></param>
        /// <param name="endColor"></param>
        private void DrawCurve(Vector2 start, Vector2 p1, Vector2 p2, Vector2 end, (Color start, Color end) colors, MeshGenerationContext context)
        {
            Painter2D painter = context.painter2D;

            painter.BeginPath();
            painter.MoveTo(start);
            painter.BezierCurveTo(p1, p2, end);

            if (colors.start == colors.end)
                painter.strokeColor = colors.start;
            else
                painter.strokeGradient = GetGradient(colors.start, colors.end);

            painter.lineWidth = GetThickness();
            painter.Stroke();
        }

        /// <summary>
        /// Returns a gradient from start to grey to end. 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        private Gradient GetGradient(Color start, Color end)
        {
            Gradient gradient = new();
            GradientColorKey[] colorKeys = new GradientColorKey[3];
            colorKeys[0] = new(start, 0f);
            colorKeys[1] = new(Color.grey, .5f);
            colorKeys[2] = new(end, 1f);

            GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];
            alphaKeys[0] = alphaKeys[1] = alphaKeys[2] = new(1f, 1f);
            gradient.SetKeys(colorKeys, alphaKeys);

            return gradient;
        }

        private Vector3 GetBezier(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, float t)
        {
            Vector3 p;
            float a1 = Mathf.Pow(1 - t, 3);
            float a2 = Mathf.Pow(1 - t, 2) * 3 * t;
            float a3 = 3 * t * t * (1 - t);
            float a4 = t * t * t;
            p.x = (a1 * p1.x) + (a2 * p2.x) + (a3 * p3.x) + (a4 * p4.x);
            p.y = (a1 * p1.y) + (a2 * p2.y) + (a3 * p3.y) + (a4 * p4.y);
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
            else if (!this.isLine)
            {
                int count = this.points.Count;
                for (int i = 0; i < count - 2; i++)
                {
                    if (Vector2.Distance(this.points[i], localPoint) + Vector2.Distance(this.points[i + 1], localPoint) <= Vector2.Distance(this.points[i], this.points[i + 1]) + this.detectionEpsilon)
                        return true;
                }

                return false;
            }
            else
            {
                Vector2 v = new Vector2(this.EndPoint.x - this.StartPoint.x, this.EndPoint.y - this.StartPoint.y).normalized;
                Vector3 diagonalNormal = Quaternion.Euler(0, 0, 90) * v;

                float coeff = v.y / v.x;

                if (coeff < 0)
                {
                    localPoint.y = this.localBound.height - localPoint.y;
                    diagonalNormal.x *= -1;
                }

                float distance = Mathf.Abs(Vector3.Dot(diagonalNormal, localPoint));

                return distance < this.detectionEpsilon;
            }
        }

        private float GetThickness() => this.resolvedStyle.borderTopWidth <= 0f ? 1 : this.resolvedStyle.borderTopWidth;

        private bool isAnimationRunning = false;

        /// <summary>
        /// Draws an animation to display a feedback showing a value is passed along the link.
        /// </summary>
        public void DisplayFlowFeedback()
        {
            if (this.isAnimationRunning) return;

            List<Vector2> currentPoints = new(this.points);

            this.isAnimationRunning = true;

            this.flowFeedback.style.backgroundColor = GetColor().start;

            Add(this.flowFeedback);

            if (currentPoints.Count == 3)
            {
                this.flowFeedback.experimental.animation.Start(currentPoints[0], currentPoints[^1], this.feedbackAnimationDurationMs, (elt, pos) =>
                {
                    elt.transform.position = pos - (Vector2.up * 5);
                }).OnCompleted(() =>
                {
                    this.flowFeedback.RemoveFromHierarchy();
                    this.isAnimationRunning = false;
                });
            }
            else if (currentPoints.Count > 1)
            {
                int startIndex, stopIndex, count = currentPoints.Count - 1;

                this.flowFeedback.experimental.animation.Start(0, count, this.feedbackAnimationDurationMs, (elt, index) =>
                {
                    startIndex = Mathf.Clamp((int)index, 0, count);
                    stopIndex = Mathf.Clamp(startIndex + 1, 0, count);

                    elt.transform.position = Vector2.Lerp(currentPoints[startIndex], currentPoints[stopIndex], index - startIndex) - (Vector2.up * 5);
                }).OnCompleted(() =>
                {
                    this.flowFeedback.RemoveFromHierarchy();
                    this.isAnimationRunning = false;
                });
            }
        }

        #endregion
    }
}
