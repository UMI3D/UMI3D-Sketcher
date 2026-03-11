using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Intraverse.GraphEditor.Controller
{
    /// <summary>
    /// An attribute to set a <see cref="Node.AbstractNodeController"/> name and category.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class NodeLabelAttribute : Attribute
    {
        public string label;

        public NodeLabelAttribute(string label)
        {
            this.label = label;
        }

        /// <summary>
        /// Tries to find a <see cref="NodeLabelAttribute"/> label from a give type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static List<string> TryGetLabel(Type type)
        {
            object[] attributes = type.GetCustomAttributes(typeof(NodeLabelAttribute), false);

            if (attributes.Length == 0)
                return new List<string>() { $"Miscellaneous/{type.FullName.Split(".").Last()}" };

            var att = attributes.OfType<NodeLabelAttribute>()
                                .Select(attribute => attribute.label)
                                .ToList();

            return att;
        }
    }

    /// <summary>
    /// An attribute to add documentation to a <see cref="Node.AbstractNodeController"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeDocumentationAttribute : Attribute
    {
        public string documentation;

        public NodeDocumentationAttribute(string documentation)
        {
            this.documentation = documentation;
        }

        /// <summary>
        /// Tries to find a <see cref="NodeLabelAttribute"/> label from a give type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string TryGetLabel(Type type) => type.GetCustomAttributes(typeof(NodeLabelAttribute), true).FirstOrDefault() is NodeLabelAttribute attribute ? attribute.label : type.FullName.Split(".").Last();
    }

    /// <summary>
    /// An attribute to make a node only available in editor.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class DebugNodeAttribute : Attribute
    {

    }

    /// <summary>
    /// An attribute to define a node has filters.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class NodeFiltersAttribute : Attribute
    {
        public IReadOnlyList<string> Filters { get; set; }

        public NodeFiltersAttribute(params string[] filters)
        {
            this.Filters = new List<string>(filters);
        }

        private static List<string> emptyList = new();

        /// <summary>
        /// Tries to find a filters from a give type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static IReadOnlyList<string> GetFilters(Type type)
        {
            NodeFiltersAttribute attribute = type.GetCustomAttribute<NodeFiltersAttribute>(true);

            return attribute?.Filters ?? emptyList;

        }
    }
}

