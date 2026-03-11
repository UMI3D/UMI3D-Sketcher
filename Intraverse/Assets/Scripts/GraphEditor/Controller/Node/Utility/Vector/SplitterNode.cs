#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.UtilityVector
{
    [NodeLabel("Utility/Vector/Splitter")]
    public class SplitterNode : AbstractNodeController
    {
        #region Fields

        public SplitterMode splitterModes;

        public SplitterMode last;

        #endregion

        #region Methods

        public SplitterNode(IGraphController controller) : base(controller)
        {
            this.splitterModes = new Vector2SplitterMode();
            this.splitterModes.Append(new Vector3SplitterMode());
            this.splitterModes.Append(new Vector4SplitterMode());
            this.splitterModes.Append(new QuaternionSplitterMode());
            this.splitterModes.Append(new ColorSplitterMode());
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Split a multidimensional value to each component.";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateValueInAnchor("Value", typeof(Vector2))
                    .CanLink(CanLink)
                    .DefaultValue(Vector3.zero)
                    .OnTrigger(Trigger)
                    .OnLinkDeleted(OnLinkDeleted)
                    .Build()
            };

            this.InternalOutputs = new();
        }

        private void OnLinkDeleted(GraphAnchor anchor)
        {
            Trigger(anchor, Vector2.zero);
        }

        private bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            return this.splitterModes?.CanHanlde(from.Type) ?? false;
        }

        private void Trigger(GraphAnchor anchor, object value)
        {
            if (value is null)
            {
                value = Vector2.zero;
            }

            var data = new SplitterModeData { last = this.last, node = this, value = value };
            SplitterMode val = this.splitterModes?.Handle(data);

            if (val != default)
            {
                anchor.Type = value.GetType().AssemblyQualifiedName;
                anchor.Value = value;
                (Type type, List<(Type, object, string)> outputs) = val.Compute(data);

                UpdateOutputs(type, outputs);

                this.last = val;
            }
        }

        public void UpdateOutputs(Type type, List<(Type, object, string)> outputs)
        {
            this.Inputs[0].Type = type.AssemblyQualifiedName;

            var newOutputs = new List<GraphAnchor>();
            int count = outputs?.Count ?? 0;
            for (int i = 0; i < count; i++)
            {
                (Type type, object value, string name) output = outputs[i];

                if (this.Outputs.Count > i)
                {
                    newOutputs.Add(this.Outputs[i]);

                    this.Outputs[i].Value = output.value;
                    this.Outputs[i].Type = output.type.ToString();
                    this.Outputs[i].Name = output.name;
                }
                else
                {
                    GraphAnchor newAnchor = CreateValueOutAnchor(output.name, output.type)
                        .ValueDisplayed()
                        .DefaultValue(output.value)
                        .Build();

                    newAnchor.Id = this.GraphController.RegisterEntity(newAnchor);
                    newOutputs.Add(newAnchor);
                }
            }

            for (int i = count; i < this.Outputs.Count; i++)
            {
                foreach (GraphLink link in this.Outputs[i].Links.ToList())
                    this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);

                if (this.Outputs[i].Id != 0)
                    this.GraphController.Unregister(this.Outputs[i].Id);
            }

            this.InternalOutputs = newOutputs;

            NotifyViewSetEntity(this.Node);
        }

        #endregion
    }

    public class SplitterModeData
    {
        public object value;
        public SplitterMode last;
        public SplitterNode node;
    }

    public class Vector3SplitterMode : SplitterMode
    {
        public override (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value)
        {
            if (value.value is not Vector3 v3)
                throw new Exception("Value is not of type value");

            Type type = typeof(Vector3);
            var outputs = new List<(Type, object, string)>()
            {
                (typeof(float),v3.x , "X"),
                (typeof(float),v3.y, "Y"),
                (typeof(float),v3.z, "Z")
            };

            return (type, outputs);
        }

        protected override bool PrivateCanHandle(string type) => type == typeof(Vector3).AssemblyQualifiedName;
        protected override bool PrivateHandle(SplitterModeData data) => data.value is Vector3;
    }

    public class Vector2SplitterMode : SplitterMode
    {
        public override (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value)
        {
            if (value.value is not Vector2 v2)
                throw new Exception("Value is not of type value");

            Type type = typeof(Vector2);
            var outputs = new List<(Type, object, string)>()
            {
                (typeof(float),v2.x , "X"),
                (typeof(float),v2.y, "Y")
            };

            return (type, outputs);
        }
        protected override bool PrivateCanHandle(string type) => type == typeof(Vector2).AssemblyQualifiedName;
        protected override bool PrivateHandle(SplitterModeData data) => data.value is Vector2;
    }

    public class Vector4SplitterMode : SplitterMode
    {
        public override (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value)
        {
            if (value.value is not Vector4 v4)
                throw new Exception("Value is not of type value");

            Type type = typeof(Vector4);
            var outputs = new List<(Type, object, string)>()
            {
                (typeof(float),v4.x, "X"),
                (typeof(float),v4.y, "Y"),
                (typeof(float),v4.z, "Z"),
                (typeof(float),v4.w, "W")
            };

            return (type, outputs);
        }
        protected override bool PrivateCanHandle(string type) => type == typeof(Vector4).AssemblyQualifiedName;
        protected override bool PrivateHandle(SplitterModeData data) => data.value is Vector4;
    }

    public class QuaternionSplitterMode : SplitterMode
    {
        public override (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value)
        {
            if (value.value is not Quaternion q4)
                throw new Exception("Value is not of type value");

            Vector3 v3 = q4.eulerAngles;

            Type type = typeof(Quaternion);
            var outputs = new List<(Type, object, string)>()
            {
                (typeof(float),v3.x , "X"),
                (typeof(float),v3.y, "Y"),
                (typeof(float),v3.z, "Z")
            };

            return (type, outputs);
        }
        protected override bool PrivateCanHandle(string type) => type == typeof(Quaternion).AssemblyQualifiedName;
        protected override bool PrivateHandle(SplitterModeData data) => data.value is Quaternion;
    }

    public class ColorSplitterMode : SplitterMode
    {
        public override (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value)
        {
            if (value.value is not Color c)
                throw new Exception("Value is not of type value");

            Type type = typeof(Color);
            var outputs = new List<(Type, object, string)>()
            {
                (typeof(float),c.r , "R"),
                (typeof(float),c.g, "G"),
                (typeof(float),c.b, "B"),
                (typeof(float),c.a, "A")
            };

            return (type, outputs);
        }
        protected override bool PrivateCanHandle(string type) => type == typeof(Color).AssemblyQualifiedName;
        protected override bool PrivateHandle(SplitterModeData data) => data.value is Color;
    }

    public abstract class SplitterMode : Handler<SplitterModeData, SplitterMode, string>
    {
        public abstract (Type type, List<(Type, object, string)> outputs) Compute(SplitterModeData value);

        public virtual void OnDelete() { }
    }

    public abstract class Handler<D, T, K> where T : Handler<D, T, K>
    {
        private T next;

        /// <summary>
        /// Replace next Handler.
        /// </summary>
        /// <param name="next"></param>
        public void SetNext(T next) => this.next = next;

        /// <summary>
        /// Insert Handler between this and next
        /// </summary>
        /// <param name="next"></param>
        public void Prepend(T next)
        {
            if (next == null)
                return;

            T old = next;
            SetNext(next);
            this.next.Append(old);
        }

        /// <summary>
        /// Append Handler add the end of the Handler list.
        /// </summary>
        /// <param name="next"></param>
        public void Append(T next)
        {
            if (next == null)
                return;

            if (this.next != null)
                this.next.Append(next);
            else
                SetNext(next);
        }

        /// <summary>
        /// Handle the data if this handler is valid or call the next handler
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public T Handle(D data) => !PrivateHandle(data) ? (this.next?.Handle(data)) : this as T;

        public bool CanHanlde(K test) => PrivateCanHandle(test) || (this.next?.CanHanlde(test) ?? false);

        /// <summary>
        /// Handle the data
        /// </summary>
        /// <param name="data"></param>
        /// <returns>if the data was handled</returns>
        protected abstract bool PrivateHandle(D data);

        protected abstract bool PrivateCanHandle(K type);
    }
}
#endif