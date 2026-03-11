using DigitalTwinMaker.ComponentInspector;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Dreamtime.ComponentInspector
{
    /// <summary>
    /// Inspector for a <see cref="Subcomponent"/>.
    /// </summary>
    public abstract class AbstractSubcomponentInspector
    {
        /// <summary>
        /// Unique ID of the subcomponent within its parent component.
        /// </summary>
        protected string ID;
        protected AbstractModifierInspector parentInspector;

        protected AbstractSubcomponentInspector(AbstractModifierInspector parentInspector, string iD)
        {
            this.parentInspector = parentInspector;
            this.ID = iD;
        }

        /// <summary>
        /// Same as <see cref="AbstractModifierInspector.BindUI"/>.
        /// </summary>
        /// <param name="subComponentContainer">Root of the subcomponent.</param>
        public abstract void BindUI(VisualElement subComponentContainer);

        /// <summary>
        /// Same as <see cref="AbstractModifierInspector.UpdateUI"/>.
        /// </summary>
        public abstract void UpdateUI(IEnumerable<AbstractComponentMessage> parentComponents, IEnumerable<AbstractSubcomponentMessage> subcomponents);

        public virtual void Display(VisualElement parent)
        { }

        public virtual void Hide()
        { }
    }
}