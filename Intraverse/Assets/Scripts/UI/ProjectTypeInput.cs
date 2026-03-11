using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.UI
{
    public class ProjectTypeInput
    {
        private readonly VisualElement root;

        private readonly List<(string, ProjectType)> idAndType = new List<(string, ProjectType)>()
        {
            ("VR", ProjectType.VR),
            ("XRStories", ProjectType.XRStories)
        };

        private readonly Dictionary<Button, ProjectType> typeByVisualElement = new Dictionary<Button, ProjectType>();

        private readonly ProjectType defaultType = ProjectType.VR;
        private readonly Button defaultTypeElement;

        private Button currentChoice = null;


        public delegate void OnValueChangedDelegate(ProjectType type);
        public event OnValueChangedDelegate OnValueChanged;

        public ProjectTypeInput(VisualElement root)
        {
            if (root == null)
                throw new System.ArgumentException("Visual Element given to create a ProjectTypeInput is null");

            this.root = root;

            foreach ((string, ProjectType) pair in idAndType)
            {
                Button ve = root.Q<Button>(pair.Item1);
                typeByVisualElement.Add(ve, pair.Item2);

                if (pair.Item2 == defaultType)
                {
                    defaultTypeElement = ve;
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
            if (currentChoice != null)
            {
                currentChoice.pickingMode = PickingMode.Position;

                currentChoice.RemoveFromClassList("action-btn-side-chosen");
            }

            currentChoice = button;

            currentChoice.pickingMode = PickingMode.Ignore;

            currentChoice.AddToClassList("action-btn-side-chosen");
        }

        public ProjectType GetSelectedType()
        {
            return typeByVisualElement[currentChoice];
        }

        public void SetDefaultValueWithoutNotify()
        {
            Select(defaultTypeElement);
        }

        public void SetDefaultValue()
        {
            Select(defaultTypeElement);

            OnValueChanged?.Invoke(GetSelectedType());
        }
    }
}