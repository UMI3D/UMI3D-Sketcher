using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement.GenericInput
{
    public class RuntimeColorField : VisualElement
    {
        #region Field

        /// <summary>
        /// Display current color.
        /// </summary>
        private VisualElement colorDisplayerContainer, colorDisplayer = null;

        private RuntimeColorFieldPopUp popUp = null;

        public Color Value { get; private set; } = Color.black;

        public event Action<Color> OnValueChanged;

        #endregion

        public RuntimeColorField()
        {
            this.AddToClassList("color-field");

            this.colorDisplayerContainer = new TransparentGrid { name = "color-displayer__container" };
            this.colorDisplayerContainer.AddToClassList("color-field__container");
            this.Add(this.colorDisplayerContainer);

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

            this.colorDisplayerContainer.Add(this.colorDisplayer);

            this.popUp = new RuntimeColorFieldPopUp(this);
        }

        public void SetValueWithoutNotify(Color newValue)
        {
            this.Value = newValue;
            this.colorDisplayer.style.backgroundColor = newValue;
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

