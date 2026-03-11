using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// Input for DropdownType
    /// </summary>
    public class DropdownTypeField : DropdownField
    {
        public List<string> labels = new();
        public Dictionary<string, int> realLabels = new();

        public DropdownTypeField()
        {
            AddToClassList("object-dropdown");

            UpdateChoices(new(), -1);
        }

        /// <summary>
        /// Updates choices with all current variable possibilities.
        /// </summary>
        public void UpdateChoices(List<string> labels, int index)
        {
            this.realLabels.Clear();
            this.labels.Clear();

            foreach (string label in labels)
            {
                if (!this.realLabels.ContainsKey(label))
                {
                    this.realLabels.Add(label, 0);
                    this.labels.Add(label);
                }
                else
                {
                    this.labels.Add(label + " " + this.realLabels[label]++.ToString());
                }
            }

            this.choices = this.labels;

            if (index >= 0 && index < this.labels.Count)
                SetValueWithoutNotify(index);
            else
                base.SetValueWithoutNotify(default);
        }

        /// <summary>
        /// Returns (graphId, variableId) associated to current index.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public string GetValue(int index) => index >= 0 && index < this.labels.Count ? this.labels[index] : default;

        public void SetValueWithoutNotify(int newIndex)
        {
            if (newIndex >= 0 && newIndex < this.labels.Count)
            {
                SetValueWithoutNotify(this.labels[newIndex]);
            }
            else
            {
                SetValueWithoutNotify(string.Empty);
            }
        }
    }
}
