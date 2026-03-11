using System;

namespace Intraverse.Back.Component
{
    #region General Component Attributes

    /// <summary>
    /// Defines a component that cannot be deleted by a user from the UI.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class NonDeletableAttribute : Attribute
    {

    }

    #endregion

    #region Component Property Attributes

    /// <summary>
    /// Defines a component property with a name. This name will be used for the front end.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class PropertyLabelAttribute : Attribute
    {
        public string Name { get; }

        public PropertyLabelAttribute(string propertyName) => this.Name = propertyName;

        public PropertyLabelAttribute() : this(string.Empty) { }
    }

    /// <summary>
    /// Defines a public field not used as a component property.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class HidePropertyAttribute : Attribute
    {
        public HidePropertyAttribute() { }
    }

    /// <summary>
    /// Defines a private field used as a component property.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class DisplayPropertyAttribute : Attribute
    {
        public DisplayPropertyAttribute() { }
    }

    /// <summary>
    /// Defines a component property which is not editable.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ReadOnlyPropertyAttribute : Attribute
    {
        public ReadOnlyPropertyAttribute() { }
    }

    /// <summary>
    /// If a component property type is compatible, defines a filter for this property to suggest a frontend display.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class PropertyFilterAttribute : Attribute
    {
        public string Filter { get; }

        public PropertyFilterAttribute(string filter) => this.Filter = filter;
    }

    /// <summary>
    /// If a component property type is compatible (only string implemented for now), limit possible values to options.
    /// Override <see cref="PropertyFilterAttribute"/>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class PropertyOptionsAttribute : Attribute
    {
        public string[] Options { get; }

        public PropertyOptionsAttribute(params string[] options) => this.Options = options;
    }

    /// <summary>
    /// Defines a property only displayed if a another property of type bool is true;
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class DisplayOnConditionAttribute : Attribute
    {
        public string Name { get; }

        public DisplayOnConditionAttribute(string propertyName) => this.Name = propertyName;
    }

    #endregion

    #region Component Layout

    /// <summary>
    /// Defines this property is part of a section.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class PropertySectionAttribute : Attribute
    {
        public string Name { get; }

        public PropertySectionAttribute(string name) => this.Name = name;
    }

    /// <summary>
    /// Defines a header before a component property.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class PropertyHeaderAttribute : Attribute
    {
        public string Name { get; }

        public PropertyHeaderAttribute(string name) => this.Name = name;
    }

    #endregion

    #region Component Methods

    /// <summary>
    /// Defines this method can be invoked via the inspector. Only for method without parameters.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class ComponentActionAttribute : Attribute
    {
        public string Label { get; }

        public ComponentActionAttribute(string name) => this.Label = name;
    }

    #endregion
}

