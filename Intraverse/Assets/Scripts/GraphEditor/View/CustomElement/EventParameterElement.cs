using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class EventParameterElement : BaseGraphVariableElement
    {
        public const string USS_CLASS_NAME = "event-parameter-element";

        public Type type;
        public string nameValue;
        public IntraverseEvent intraverseEvent;
        public bool IsList => this.isListField.value;

        public event Action<Type, string> OnUpdate;
        public event Action OnDelete;

        public EventParameterElement(IGraphWindow window, Type type, string name, IntraverseEvent intraverseEvent) : base(window, (type, name, intraverseEvent))
        {
            AddToClassList(USS_CLASS_NAME);
        }

        protected override IEnumerable<string> GetChoices() => choices.Where(kp => kp.Value.filter == "").Select(kp => kp.Key);

        protected override void Init(object data)
        {
            if (data is not (Type type, string name, IntraverseEvent intraverseEvent))
                return;

            this.type = type;
            this.nameValue = name;
            this.intraverseEvent = intraverseEvent;
        }

        protected override void InternalDelete() => OnDelete?.Invoke();

        protected override void SetData()
        {
            SetData(this.type, this.nameValue, "", readOnly: !this.intraverseEvent.canBeModifiedByUser);
        }

        protected override void SetIsList(ChangeEvent<bool> e)
        {
            if (this.intraverseEvent.canBeModifiedByUser)
            {
                Update();
            }
        }

        protected override void SetName(FocusOutEvent e)
        {
            if (this.intraverseEvent.canBeModifiedByUser)
            {
                this.nameValue = this.nameField.value;
                Update();
            }
            else
            {
                this.nameField.value = this.nameValue;
            }
        }

        protected override void SetType(ChangeEvent<string> e)
        {
            if (this.intraverseEvent.canBeModifiedByUser)
            {
                if (choices.ContainsKey(e.newValue))
                {
                    this.type = Type.GetType(choices[e.newValue].type);
                    Update();
                }
            }
        }

        private void Update()
        {
            if (this.intraverseEvent.canBeModifiedByUser)
            {
                Type newType = this.IsList ? ListType(this.type) : SimpleType(this.type);
                OnUpdate?.Invoke(newType, this.nameValue);
            }
        }

        Type SimpleType(Type type)
        {
            if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
                return type.GetGenericArguments().FirstOrDefault() ?? type;
            return type;
        }

        Type ListType(Type type)
        {
            if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
                return type;
            return GraphObjectConverter.CreateListTypeFromType(type);
        }
    }
}
