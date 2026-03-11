using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    /// <summary>
    /// A version of <see cref="DropdownField"/> for generic object.
    /// </summary>
    public class ObjectDropdownField : DropdownField
    {
        #region Fields

        /// <summary>
        /// List of all possibles values.
        /// </summary>
        private List<object> values = new();

        /// <summary>
        /// List of all labels associated to <see cref="values"/>.
        /// </summary>
        private List<string> labels = new();

        /// <summary>
        /// Callback to update choices. First list if list of possible values, their second their labels. Both list must have the same length.
        /// </summary>
        private Action<List<object>, List<string>, string> updateChoicesCallback;

        private string filter;

        #endregion

        public ObjectDropdownField(Action<List<object>, List<string>, string> updateChoicesCallback, List<Action<Action>> subscriptionToEventToUpdateChoices, List<Action<Action>> unSubscriptionToEventToUpdateChoices, string filter = "")
        {
            this.AddToClassList("object-dropdown");

            this.updateChoicesCallback = updateChoicesCallback;
            this.filter = filter;

            this.RegisterCallback<AttachToPanelEvent>(e =>
            {
                if (subscriptionToEventToUpdateChoices is null)
                    return;

                foreach (Action<Action> register in subscriptionToEventToUpdateChoices)
                {
                    register?.Invoke(UpdateChoices);
                }
            });

            this.RegisterCallback<DetachFromPanelEvent>(e =>
            {
                if (unSubscriptionToEventToUpdateChoices is null)
                    return;

                foreach (Action<Action> register in unSubscriptionToEventToUpdateChoices)
                {
                    register?.Invoke(UpdateChoices);
                }
            });

            UpdateChoices();
        }

        /// <summary>
        /// Updates choices with all current variable possibilities.
        /// </summary>
        private void UpdateChoices()
        {
            object oldValue = GetValue(this.choices.IndexOf(this.value));

            this.values.Clear();
            this.labels.Clear();

            this.updateChoicesCallback?.Invoke(this.values, this.labels, this.filter);
            UnityEngine.Debug.Assert(this.values.Count == this.labels.Count, "ObjectDropdownField.UpdateChoices error : values and labels must have the same length.");

            this.labels = new(MakeLabelsUnique(this.labels));

            this.choices = this.labels;

            SetValueWithoutNotifyFromObject(oldValue);
        }

        private IEnumerable<string> MakeLabelsUnique(List<string> labels)
        {
            HashSet<string> uniqueLabels = new();

            foreach (string label in labels)
            {
                if (uniqueLabels.Contains(label))
                {
                    int i = 1;

                    string tmp = label + "(" + i.ToString() + ")";

                    while (uniqueLabels.Contains(tmp))
                    {
                        i++;
                        tmp = label + "(" + i.ToString() + ")";
                    }

                    uniqueLabels.Add(tmp);
                }
                else
                {
                    uniqueLabels.Add(label);
                }
            }

            return uniqueLabels;
        }

        /// <summary>
        /// Returns object associated to current index.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public object GetValue(int index) => index >= 0 && index < this.values.Count ? this.values[index] : null;

        public void SetValueWithoutNotifyFromObject(object newValue)
        {
            int index = this.values.IndexOf(newValue);

            if (index >= 0 && index < this.labels.Count)
            {
                SetValueWithoutNotify(this.labels[index]);
            }
            else
            {
                SetValueWithoutNotify(string.Empty);
            }
        }

        public void SetValueFromObject(object newValue, bool setNullIfNotValid = true)
        {
            int index = this.values.IndexOf(newValue);

            if (index >= 0 && index < this.labels.Count)
            {
                this.value = this.labels[index];
            }
            else if (setNullIfNotValid)
            {
                this.value = string.Empty;
            }
        }
    }
}
