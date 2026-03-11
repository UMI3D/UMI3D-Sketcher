#if UNITY_REFERENCES
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.GenericUIElement.CustomElement
{
    public class GenericColorField : VisualElement, IMultiValueField<Color>, ILabelElement
    {
        #region Field

        /// <summary>
        /// Display current color.
        /// </summary>
        private VisualElement colorDisplayerContainer, colorDisplayer = null;

        private GenericColorFieldPopUp popUp = null;

        public Color Value { get; private set; } = Color.black;

        public bool IsValueDefined { get; private set; } = true;

        public VisualElement LabelElement { get; private set; }

        public string Label
        {
            get => (this.LabelElement as Label).text;
            set
            {
                (this.LabelElement as Label).text = value;

                if (string.IsNullOrEmpty(value))
                    this.LabelElement.RemoveFromHierarchy();
                else
                    Insert(0, this.LabelElement);
            }
        }

        public event Action<Color> OnValueChanged;

        #endregion

        public GenericColorField()
        {
            AddToClassList(InputFieldFactory.USS_CLASS_NAME);

            this.LabelElement = new Label();
            this.LabelElement.AddToClassList(InputFieldFactory.USS_LABEL_CLASS_NAME);

            this.AddToClassList(BaseField<Color>.ussClassName);
            this.AddToClassList("color-field");

            this.colorDisplayerContainer = new TransparentGrid { name = "color-displayer__container" };
            this.colorDisplayerContainer.AddToClassList("color-field__container");
            this.colorDisplayerContainer.AddToClassList(BaseField<Color>.inputUssClassName);
            Add(this.colorDisplayerContainer);

            this.colorDisplayer = new VisualElement { name = "color-displayer" };
            this.colorDisplayer.AddToClassList("color-field__container__displayer");
            this.colorDisplayer.RegisterCallback<MouseDownEvent>(e =>
            {
                if (e.clickCount == 1 && e.button == (int)MouseButton.LeftMouse)
                {
                    e.StopPropagation();
                    this.popUp.Open(this.colorDisplayer.worldBound.position);
                }
            });
            this.colorDisplayer.AddToClassList(InputFieldFactory.USS_INPUT_CLASS_NAME);

            this.colorDisplayerContainer.Add(this.colorDisplayer);

            this.popUp = new GenericColorFieldPopUp(this);
        }

        public void SetValueWithoutNotify(Color newValue)
        {
            this.Value = newValue;
            this.colorDisplayer.style.backgroundColor = newValue;
            this.IsValueDefined = true;
        }

        public void SetValueWithoutNotify(IEnumerable<Color> values)
        {
            if (values == null)
                throw new NullValuesException();

            int n = values.Count();

            Color first = values.FirstOrDefault();

            if (n == 1 || !values.Any(c => c != first))
            {
                SetValueWithoutNotify(first);
            }
            else
            {
                this.colorDisplayer.style.backgroundColor = new Color(0, 0, 0, 0);

                this.IsValueDefined = false;
            }
        }

        public void SetValue(Color newValue)
        {
            if (this.Value != newValue)
            {
                SetValueWithoutNotify(newValue);

                OnValueChanged?.Invoke(this.Value);
            }
        }

        private class TransparentGrid : VisualElement
        {
            private int gridCellSize = 10;

            public TransparentGrid()
            {
                this.generateVisualContent += GenerateVisualContent;
            }

            private void GenerateVisualContent(MeshGenerationContext mgc)
            {
                try
                {
                    List<Vertex> vertices = new();
                    List<ushort> indices = new();

                    ushort tmp = 0;

                    Color c = Color.white;

                    for (int i = 0; i * this.gridCellSize < this.localBound.width; i++)
                    {
                        for (int j = 0; j * this.gridCellSize < this.localBound.height; j++)
                        {
                            vertices.Add(new Vertex { position = new Vector3(i * this.gridCellSize, j * this.gridCellSize, Vertex.nearZ), tint = c });
                            vertices.Add(new Vertex { position = new Vector3((i + 1) * this.gridCellSize, j * this.gridCellSize, Vertex.nearZ), tint = c });
                            vertices.Add(new Vertex { position = new Vector3((i + 1) * this.gridCellSize, (j + 1) * this.gridCellSize, Vertex.nearZ), tint = c });
                            vertices.Add(new Vertex { position = new Vector3(i * this.gridCellSize, j * this.gridCellSize, Vertex.nearZ), tint = c });
                            vertices.Add(new Vertex { position = new Vector3((i + 1) * this.gridCellSize, (j + 1) * this.gridCellSize, Vertex.nearZ), tint = c });
                            vertices.Add(new Vertex { position = new Vector3(i * this.gridCellSize, (j + 1) * this.gridCellSize, Vertex.nearZ), tint = c });

                            for (ushort k = 0; k < 6; k++)
                            {
                                indices.Add(tmp);
                                tmp++;
                            }

                            c = c == Color.white ? Color.grey : Color.white;
                        }

                        c = c == Color.white ? Color.grey : Color.white;
                    }

                    MeshWriteData m = mgc.Allocate(vertices.Count, indices.Count);
                    m.SetAllVertices(vertices.ToArray());
                    m.SetAllIndices(indices.ToArray());
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }
        }
    }
}
#endif