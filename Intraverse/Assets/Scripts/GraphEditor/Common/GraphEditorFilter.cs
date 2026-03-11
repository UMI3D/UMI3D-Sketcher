using System;

namespace Intraverse.GraphEditor.Common
{
    /// <summary>
    /// A group of filter, can be used to set <see cref="Model.GraphNamedEntity.Filter"/>.
    /// Filter are only used by the view to improve user experience, they are not security rules at all.
    /// </summary>
    public class GraphEditorFilter
    {
#if UNITY_REFERENCES
        /// <summary>
        /// For now only implement for ResourceInformation.
        /// </summary>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.EXTENSION_FILTER instead")]
        public const string extensionFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.EXTENSION_FILTER;

        /// <summary>
        /// For now only implement for AbstractComponent.
        /// </summary>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.TYPE_FILTER instead")]
        public const string typeFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.TYPE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.IMAGE_RESOURCE_FILTER instead")]
        public const string imageResourceFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.IMAGE_RESOURCE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.OBJECT_RESOURCE_FILTER instead")]
        public const string objectResourceFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.OBJECT_RESOURCE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.SOUND_RESOURCE_FILTER instead")]
        public const string soundResourceFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.SOUND_RESOURCE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.VIDEO_RESOURCE_FILTER instead")]
        public const string videoResourceFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.VIDEO_RESOURCE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.POSE_RESOURCE_FILTER instead")]
        public const string poseResourceFilter = Intraverse.Common.GenericUIElement.InputFieldFactory.POSE_RESOURCE_FILTER;

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.ONLY_MODIFIABLE_EVENT instead")]
        public const string onlyModifiableEvent = Intraverse.Common.GenericUIElement.InputFieldFactory.ONLY_MODIFIABLE_EVENT;

        /// <summary>
        /// Returns a filter which tells view object of type <paramref name="types"/> are expected.
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.GetFilterForType instead")]
        public static string GetFilterForType(params Type[] types) => Intraverse.Common.GenericUIElement.InputFieldFactory.GetFilterForType(types);
#else
        /// <summary>
        /// For now only implement for ResourceInformation.
        /// </summary>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.EXTENSION_FILTER instead")]
        public const string extensionFilter = "";

        /// <summary>
        /// For now only implement for AbstractComponent.
        /// </summary>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.TYPE_FILTER instead")]
        public const string typeFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.IMAGE_RESOURCE_FILTER instead")]
        public const string imageResourceFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.OBJECT_RESOURCE_FILTER instead")]
        public const string objectResourceFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.SOUND_RESOURCE_FILTER instead")]
        public const string soundResourceFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.VIDEO_RESOURCE_FILTER instead")]
        public const string videoResourceFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.POSE_RESOURCE_FILTER instead")]
        public const string poseResourceFilter = "";

        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.ONLY_MODIFIABLE_EVENT instead")]
        public const string onlyModifiableEvent = "";

        /// <summary>
        /// Returns a filter which tells view object of type <paramref name="types"/> are expected.
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        [Obsolete("Deprecated feature : will be removed in 2.11. Use InputFieldFactor.GetFilterForType instead")]
        public static string GetFilterForType(params Type[] types) => "";
#endif
    }
}

