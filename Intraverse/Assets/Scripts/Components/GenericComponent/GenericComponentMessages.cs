using System.Collections.Generic;

namespace Intraverse.Common.Commands.Component
{
    public class InformationGenericComponentMessage : AbstractComponentMessage
    {
        public bool canBeDeleted = true;

        public bool isFrontFoldoutOpen = true;

        public Dictionary<string, GenericComponentProperty> properties = null;

        /// <summary>
        /// Key : method name. Value : action name.
        /// </summary>
        [Newtonsoft.Json.JsonIgnore]
        public Dictionary<string, string> actions = null;
    }

    public class SetGenericComponentPropertyMessage : AbstractComponentMessage
    {
        public string PropertyName { get; set; }

        /// <summary>
        /// New value : not serialized for now.
        /// </summary>
        public object NewValue { get; set; }
    }

    public class SetGenericComponentFoldoutStateMessage : AbstractComponentMessage
    {
        public bool open;
    }

    public class ExecuteGenericComponentActionMessage : AbstractComponentMessage
    {
        public string actionName;
    }

    [System.Serializable]
    public class GenericComponentProperty
    {
        /// <summary>
        /// Unique property name. (Name are based on C# property names so their are unique)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Property label used for Ui display.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Property value type.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Serialized value.
        /// </summary>
        public string SerializedValue { get; set; }

        [Newtonsoft.Json.JsonIgnore]
        public object Value { get; set; }

        /// <summary>
        /// Metadata to suggest a ui display.
        /// </summary>
        public GenericComponentPropertyMetadata Metadata { get; set; }
    }

#nullable enable
    [System.Serializable]
    public class GenericComponentPropertyMetadata
    {
        public string Filter { get; set; } = string.Empty;

        public string? Header { get; set; }

        public string? Section { get; set; }

        public string? DisplayOnCondition { get; set; }

        public bool ReadOnly { get; set; } = false;
    }
#nullable disable
}
