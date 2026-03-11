using Intraverse.GraphEditor.Common.Serializer;
using System;
using UnityEngine;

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

        public GraphNamedEntity(string name, Type type, Vector2 position)
        {
            this.Name = name;
            this.Type = type?.AssemblyQualifiedName;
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
        public virtual bool ContentEquals(GraphNamedEntity other)
        {
            if (other == null) return false;

            if (this.Name != other.Name) return false;
            else if (this.Type != other.Type) return false;
            else if (this.Tooltip != other.Tooltip) return false;
            else if (this.Data != other.Data) return false;
            else if ((Vector2)this.Position != (Vector2)other.Position) return false;
            else if (this.Filter != other.Filter) return false;

            return true;
        }

        public System.Type ComputedType() => System.Type.GetType(this.Type);

        #endregion
    }
}
