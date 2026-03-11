using Intraverse.GraphEditor.Common.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Common.Model
{
    /// <summary>
    /// Model for graph entity with a name.
    /// </summary>
    public class GraphNamedEntity : GraphEntity
    {
        /// <summary>
        /// Entity name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Data which represents current state of the entity.
        /// </summary>
        public string Data { get; set; }

        /// <summary>
        /// Position of the entity in its <see cref="Graph"/>.
        /// </summary>
        public SerializableVector2 Position { get; set; }

        /// <summary>
        /// Tooltip displayed for users, to help them understand the entity.
        /// </summary>
        public string Tooltip { get; set; }

        /// <summary>
        /// Extra information (optional), to restrict data or to give indication to view on how to display the entity. <see cref="GraphEditorFilter"/>
        /// </summary>
        public string Filter { get; set; } = string.Empty;

        public GraphNamedEntity(string name, Type type, Vector2 position) : this(name, type?.AssemblyQualifiedName, position)
        {
        }

        protected GraphNamedEntity(string name, string type, Vector2 position)
        {
            this.Name = name;
            this.Type = type;
            this.Position = position;
        }

        public GraphNamedEntity()
        {

        }

        public GraphNamedEntity(GraphNamedEntity copy) : base(copy)
        {
            SetFrom(copy);
        }

        #region Methods

        /// <summary>
        /// Sets all data from other expect id.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public virtual void SetFrom(GraphNamedEntity other)
        {
            this.Name = other.Name;
            this.Data = other.Data;
            this.Type = other.Type;
            this.Position = other.Position;
            this.Tooltip = other.Tooltip;
            this.Filter = other.Filter;
        }

        /// <summary>
        /// Checks if two entities have the same content (all fields are compared except Id).
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public override bool ContentEquals(GraphEntity o)
        {
            if (!base.ContentEquals(o)) return false;
            if (o is not GraphNamedEntity other) return false;
            if (this.Name != other.Name) return false;
            else if (this.Type != other.Type) return false;
            else if (this.Tooltip != other.Tooltip) return false;
            else if (!CompareStrings(this.Data, other.Data)) return false;
            else if ((Vector2)this.Position != (Vector2)other.Position) return false;
            else if (!CompareStrings(this.Filter, other.Filter)) return false;

            return true;
        }

        public Type ComputedType() => System.Type.GetType(this.Type);

        protected static bool ListContentEquals<T>(IEnumerable<T> listA, IEnumerable<T> listB) where T : GraphEntity
        {
            if (listA == null && listB != null)
                return false;
            else if (listA != null && listB == null)
                return true;
            else if (listA == null && listB == null)
                return true;
            else if (listA.Count() != listB.Count())
                return false;

            int n = listA.Count();

            for (int i = 0; i < n; i++)
            {
                if (!listA.ElementAt(i).ContentEquals(listB.ElementAt(i)))
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Compare strings, if one is null and the other empty or vice versa, they are considered as equals.
        /// </summary>
        /// <param name="strA"></param>
        /// <param name="strB"></param>
        /// <returns></returns>
        protected static bool CompareStrings(string strA, string strB)
        {
            bool aNullOfEmpty = string.IsNullOrEmpty(strA);
            bool bNullOfEmpty = string.IsNullOrEmpty(strB);

            if (aNullOfEmpty && bNullOfEmpty)
                return true;
            else if ((aNullOfEmpty && !bNullOfEmpty) || (!aNullOfEmpty && bNullOfEmpty))
                return false;
            else
                return strA == strB;
        }

        #endregion
    }
}
