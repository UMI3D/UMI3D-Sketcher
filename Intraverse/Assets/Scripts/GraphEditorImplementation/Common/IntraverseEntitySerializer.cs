using DigitalTwinMaker;
using DigitalTwinMaker.Connector;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using Intraverse.GraphEditor.Common.Serializer;
using Newtonsoft.Json;
using System;
using UnityEngine;

namespace Intraverse.GraphEditor.Implementation
{
    public class IntraverseEntitySerializer : GraphObjectSerializerModule
    {
        /// <inheritdoc/>
        public override bool CanHandle(Type type)
        {
            switch (type)
            {
                case Type _ when typeof(AbstractAsset).IsAssignableFrom(type):
                case Type _ when type == typeof(ResourceInformation):
                case Type _ when typeof(AbstractComponent).IsAssignableFrom(type):
                case Type _ when typeof(PoseAnimation).IsAssignableFrom(type):
                    return true;
                default:
                    return false;
            }
        }

        /// <inheritdoc/>
        public override object Deserialize(Type type, string serializedData)
        {
            object res = null;

            switch (type)
            {
                case Type when typeof(AbstractAsset).IsAssignableFrom(type):

                    if (string.IsNullOrEmpty(serializedData))
                        return null;

                    try
                    {
                        SerializableAbstractAsset data = JsonConvert.DeserializeObject<SerializableAbstractAsset>(serializedData);

                        if (data.id != -1)
                        {
                            res = TwinPlayer.Instance.GetAsset(data.id);
                            if (res is null && data.parentId != -1)
                            {
                                var parent = TwinPlayer.Instance.GetAsset(data.parentId) as GenericProduct;
                                res = parent?.GetChildPartWithName(data.partName);
                            }
                        }
                    } catch(Exception ex)
                    {
                        Debug.LogError(ex);
                    }

                    break;
                case Type when typeof(ResourceInformation).IsAssignableFrom(type):

                    if (LocalLibrary.Instance.resources.TryGetValue(serializedData, out ResourceInformation resource))
                    {
                        res = resource;
                    }

                    break;
                case Type when typeof(AbstractComponent).IsAssignableFrom(type):

                    if (int.TryParse(serializedData, out int id))
                    {
                        return TwinPlayer.Instance.GetComponent(id);
                    }

                    break;
                case Type when typeof(PoseAnimation).IsAssignableFrom(type):

                    if (IntraversePoseRegister.Instance.PoseAnimationByAssetName.TryGetValue(serializedData, out PoseAnimation newPoseAnimation))
                        return newPoseAnimation;

                    break;
                default:
                    break;
            }

            return res;
        }

        /// <inheritdoc/>
        public override string Serialize(object obj)
        {
            string res = string.Empty;

            switch (obj)
            {
                case AbstractAsset asset:
                    res = JsonConvert.SerializeObject(new SerializableAbstractAsset(asset));
                    break;
                case ResourceInformation resource:
                    res = resource.id;
                    break;
                case AbstractComponent component:
                    res = component.id.ToString();
                    break;
                case PoseAnimation pose:
                    res = pose.Name;
                    break;
                default:
                    break;
            }

            return res;
        }
    }

    [Serializable]
    public struct SerializableAbstractAsset
    {
        public int id;

        public int parentId;

        public string partName;

        public SerializableAbstractAsset(AbstractAsset asset)
        {
            if (asset is GenericPart part)
            {
                this.id = asset.id;
                this.parentId = part.Product.id;
                this.partName = part.Name;
            }
            else if (asset is not null)
            {
                this.id = asset.id;
                this.parentId = -1;
                this.partName = "";
            }
            else
            {
                this.id = -1;
                this.parentId = -1;
                this.partName = "";
            }
        }
    }
}