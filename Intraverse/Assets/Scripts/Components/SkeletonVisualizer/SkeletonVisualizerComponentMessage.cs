public class SkeletonVisualizerComponentMessage : AbstractComponentMessage
{
    public class InformationMessage : SkeletonVisualizerComponentMessage
    {
        public int AssetId;

        public string PoseAssetName;

        public bool DisplayDefaultAvatar;

        public bool IsAnchored;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int anchoringAssetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int anchoringAssetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string anchoringAsset = string.Empty;

        /// <summary>
        /// other way to store the id to be used for parts.
        /// </summary>
        public int anchoringAssetFrontId = -1;

        public bool UseBindingCalculator;

        public string bindingBoneName;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int bindingAssetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int bindingAssetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string bindingAssetName = string.Empty;

        /// <summary>
        /// other way to store the id to be used for parts.
        /// </summary>
        public int bindingAssetFrontId = -1;
    }

    public class SetPoseAssetMessage : SkeletonVisualizerComponentMessage
    {
        public string PoseAssetName;
    }

    public class SetDisplayDefaultAvatarMessage : SkeletonVisualizerComponentMessage
    {
        public bool DisplayDefaultAvatar;
    }

    public class SetPoseIsAnchoredMessage : SkeletonVisualizerComponentMessage
    {
        public bool IsAnchored;
    }

    public class SetPoseAnchoringNodeReferenceMessage : SkeletonVisualizerComponentMessage
    {
        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int anchoringAssetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int anchoringAssetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string anchoringAsset = string.Empty;

        /// <summary>
        /// other way to store the id to be used for parts.
        /// </summary>
        public int anchoringAssetFrontId = -1;
    }

    public class SetUseBindingCalculatorMessage : SkeletonVisualizerComponentMessage
    {
        public bool UseBindingCalculator;
    }

    public class SetBindingBoneMessage : SkeletonVisualizerComponentMessage
    {
        public string bindingBoneName;
    }

    public class SetBoundNodeReferenceMessage : SkeletonVisualizerComponentMessage
    {
        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="TwinAsset"/> or <see cref="GenericProduct"/>, storing its id is enough.
        /// </summary>
        public int bindingAssetId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/>, we need to store its product id.
        /// </summary>
        public int bindingAssetProductId = -1;

        /// <summary>
        ///If the <see cref="ComponentParametersSample.asset"/> is a <see cref="GenericPart"/> its name.
        /// </summary>
        public string bindingAssetName = string.Empty;

        /// <summary>
        /// other way to store the id to be used for parts.
        /// </summary>
        public int bindingAssetFrontId = -1;
    }
}