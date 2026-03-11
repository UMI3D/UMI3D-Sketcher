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
                new()
                { name = "value", defaultValue = false };

            public override IEnumerable<UxmlChildElementDescription> uxmlChildElementsDescription
            {
                get { yield break; }
            }

            public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
            {
                base.Init(ve, bag, cc);
                var ate = ve as InspectorToggleRoundedField;

                ate.SetValue(this.valueBoolAttr.GetValueFromBag(bag, cc));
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

            this.labelElt = new Label();
            this.labelElt.text = label;

            this.Label = label;

            this.container = new VisualElement();
            this.container.AddToClassList(ussContainerClassName);
            Add(this.container);

            this.sphere = new VisualElement();
            this.sphere.AddToClassList(ussContainerSphereClassName);
            this.container.Add(this.sphere);

            this.container.RegisterCallback<MouseDownEvent>(ev => SetValue(!this.Value));
        }

        protected override void NotifyLabelChanged(string label)
        {
            if (string.IsNullOrEmpty(label))
            {
                this.labelElt.RemoveFromHierarchy();
            }
            else
            {
                if (this.labelElt.parent == null)
                    Insert(0, this.labelElt);
                this.labelElt.text = label;
            }
        }

        bool currentValueDisplayed = false;

        protected override void NotifyValueChanged(bool newValue)
        {
            if (this.currentValueDisplayed != newValue)
            {
                this.currentValueDisplayed = newValue;

                if (newValue)
                    this.sphere.experimental.animation.Position(new Vector3(36, 0, 0), 200);
                else
                    this.sphere.experimental.animation.Position(new Vector3(0, 0, 0), 200);
            }
        }

        protected override void NotifyValueUnkown()
        {
            this.sphere.experimental.animation.Position(new Vector3(18, 0, 0), 200);
        }

        #endregion
    }
}