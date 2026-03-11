using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class ProjectTypeInput
    {
        private readonly VisualElement root;

        private readonly List<(string, ProjectType)> idAndType = new()
        {
            ("VR", ProjectType.VR),
            ("XRStories", ProjectType.XRStories)
        };

        private readonly Dictionary<Button, ProjectType> typeByVisualElement = new();

        private readonly ProjectType defaultType = ProjectType.VR;
        private readonly Button defaultTypeElement;

        private Button currentChoice = null;

        public delegate void OnValueChangedDelegate(ProjectType type);
        public event OnValueChangedDelegate OnValueChanged;

        public ProjectTypeInput(VisualElement root)
        {
            this.root = root ?? throw new System.ArgumentException("Visual Element given to create a ProjectTypeInput is null");

            foreach ((string, ProjectType) pair in this.idAndType)
            {
                Button ve = root.Q<Button>(pair.Item1);
                this.typeByVisualElement.Add(ve, pair.Item2);

                if (pair.Item2 == this.defaultType)
                {
                    this.defaultTypeElement = ve;
                    Select(ve);
                }

                ve.clicked += () =>
                {
                    Select(ve);
                    OnValueChanged?.Invoke(GetSelectedType());
                };
            }
        }

        public void Select(Button button)
        {
            if (this.currentChoice != null)
            {
                this.currentChoice.pickingMode = PickingMode.Position;

                this.currentChoice.RemoveFromClassList("action-btn-side-chosen");
            }

            this.currentChoice = button;

            this.currentChoice.pickingMode = PickingMode.Ignore;

            this.currentChoice.AddToClassList("action-btn-side-chosen");
        }

        public ProjectType GetSelectedType()
        {
            return this.typeByVisualElement[this.currentChoice];
        }

        public void SetDefaultValueWithoutNotify()
        {
            Select(this.defaultTypeElement);
        }

        public void SetDefaultValue()
        {
            Select(this.defaultTypeElement);

            OnValueChanged?.Invoke(GetSelectedType());
        }
    }
}