using Intraverse.GraphEditor.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace Intraverse.GraphEditor.View.CustomElement
{
    public class GraphFunctionParameterElement : BaseGraphVariableElement
    {
        public const string USS_CLASS_NAME = "event-parameter-element";

        public Type type;
        public string nameValue;
        public Common.Model.GraphFunction graphFunction;
        public bool IsList => this.isListField.value;

        public event Action<Type, string> OnUpdate;
        public event Action OnDelete;

        public GraphFunctionParameterElement(IGraphWindow window, Type type, string name, Common.Model.GraphFunction graphFunction) : base(window, (type, name, graphFunction))
        {
            AddToClassList(USS_CLASS_NAME);
        }

        protected override IEnumerable<string> GetChoices() => choices.Where(kp => kp.Value.filter == "").Select(kp => kp.Key);

        protected override void Init(object data)
        {
            if (data is not (Type type, string name, Common.Model.GraphFunction intraverseEvent))
                return;

            this.type = type;
            this.nameValue = name;
            this.graphFunction = intraverseEvent;
        }

        protected override void InternalDelete() => OnDelete?.Invoke();

        protected override void SetData()
        {
            SetData(this.type, this.nameValue, "", readOnly: false);
        }

        protected override void SetIsList(ChangeEvent<bool> e)
        {
            Update();
        }

        protected override void SetName(FocusOutEvent e)
        {
            this.nameValue = this.nameField.value;
            Update();
        }

        protected override void SetType(ChangeEvent<string> e)
        {
            if (choices.ContainsKey(e.newValue))
            {
                this.type = Type.GetType(choices[e.newValue].type);
                Update();
            }
        }

        private void Update()
        {
            Type newType = this.IsList ? ListType(this.type) : SimpleType(this.type);
            OnUpdate?.Invoke(newType, this.nameValue);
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
