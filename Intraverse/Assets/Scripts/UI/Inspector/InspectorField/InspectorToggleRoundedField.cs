using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{

    public class InspectorToggleRoundedField : AbstractInspectorField<bool>
    {
        #region UIBuilder

        public static readonly string ussClassName = "inspector-toggle-rounded-field";
        public static readonly string ussContainerClassName = "inspector-toggle-rounded-field__container";
        public static readonly string ussContainerSphereClassName = "inspector-toggle-rounded-field__container__sphere";

        public new class UxmlFactory : UxmlFactory<InspectorToggleRoundedField, UxmlTraits> { }

        public new class UxmlTraits : AbstractInspectorNumberField<bool>.UxmlTraits
        {
            UxmlBoolAttributeDescription valueBoolAttr =
                new UxmlBoolAttributeDescription { name = "value", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorToggleRoundedField;

                ate.SetValue(valueBoolAttr.GetValueFromBag(bag, cc));
            }
        }

        #endregion

        #region Fields

        Label labelElt;

        VisualElement container, sphere;

        #endregion

        #region Methods

        public InspectorToggleRoundedField() : this(string.Empty)
        {

        }

        public InspectorToggleRoundedField(string label) : base()
        {
            AddToClassList(ussClassName);

            labelElt = new Label();
            labelElt.text = label;

            Label = label;

            container = new VisualElement();
            container.AddToClassList(ussContainerClassName);
            Add(container);

            sphere = new VisualElement();
            sphere.AddToClassList(ussContainerSphereClassName);
            container.Add(sphere);

            container.RegisterCallback<MouseDownEvent>(ev => SetValue(!Value));
        }


        protected override void NotifyLabelChanged(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                labelElt.RemoveFromHierarchy();
            } else
            {
                if (labelElt.parent == null)
                    Insert(0, labelElt);
                labelElt.text = label;
            }
        }

        bool currentValueDisplayed = false;

        protected override void NotifyValueChanged(bool newValue)
        {
            if (currentValueDisplayed != newValue)
            {
                currentValueDisplayed = newValue;

                if (newValue)
                    sphere.experimental.animation.Position(new Vector3(36, 0, 0), 200);
                else
                    sphere.experimental.animation.Position(new Vector3(0, 0, 0), 200);
            }
        }

        protected override void NotifyValueUnkown()
        {
            sphere.experimental.animation.Position(new Vector3(18, 0, 0), 200);
        }

        #endregion
    }
}