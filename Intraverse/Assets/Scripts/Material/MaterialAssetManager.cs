using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.MaterialAsset
{

    public class MaterialAssetManager : inetum.unityUtils.SingleBehaviour<MaterialAssetManager>
    {

        public Dictionary<string, MaterialAsset> materialAssetDictionary = new Dictionary<string, MaterialAsset>();
        public Dictionary<MaterialAsset, List<Subscription>> subscriptionDictionary = new Dictionary<MaterialAsset, List<Subscription>>();

        public void LoadFromSave(List<AssetMaterialAssetInformation> Materials)
        {
            Materials.ForEach(m =>
            {
                MaterialAssetCreator.CreateMaterialAsset(m);
            });
        }

        public List<AssetMaterialAssetInformation> GetSave()
        {
            return materialAssetDictionary.Values.Select(v => v.GetInformation()).ToList();
        }

        /// <summary>
        /// Add a connector to the manager. If a connector with the same ConnectorId exists, it won't be added and will return false.
        /// </summary>
        /// <param name="material">The connector to add to the manager.</param>
        /// <parm name="signalPlayAPI">Signal the PlayAPI of the new connector.</parm>
        /// <returns>Either true if the connector didn't exist and was added, or false if the connector already exists.</returns>
        public bool AddMaterial(MaterialAsset material)
        {
            if (materialAssetDictionary.ContainsKey(material.id))
            {
                Console.Log("A Material with the id <b>" + material.id + "</b> already exist.", LOG_SEVERITY.Medium);

                return false;
            }

            materialAssetDictionary.Add(material.id, material);

            PlayAPI.OnMaterialAssetCreated(material);

            return true;
        }

        /// <summary>
        /// Delete a connector.
        /// </summary>
        /// <param name="material"></param>
        public void DeleteMaterialAsset(MaterialAsset material)
        {
            if (subscriptionDictionary.ContainsKey(material))
                foreach (Subscription sub in subscriptionDictionary[material])
                    sub.Unsubscribe();

            subscriptionDictionary.Remove(material);
            materialAssetDictionary.Remove(material.id);

            PlayAPI.OnMaterialAssetDeleted(material);

            TwinMemoryDiff.Instance.AddToDeleteDiff(material.GetDiffDelete());
        }

        /// <summary>
        /// Get the connector by its connectorId.
        /// </summary>
        /// <param name="connectorId">The Id of the connector.</param>
        /// <returns>The connector.</returns>
        public MaterialAsset GetMaterialAsset(string id)
        {
            return id != null && materialAssetDictionary.TryGetValue(id, out MaterialAsset asset) ? asset : null;
        }

        /// <summary>
        /// Get all the managed connectors.
        /// </summary>
        /// <returns>A Collection of all the connectors currently managed.</returns>
        public ICollection<MaterialAsset> GetMaterialAssets()
        {
            return materialAssetDictionary.Values;
        }


        public Subscription CreateSubscription(MaterialAsset material, Action materialDeletion, Action materialUpdated)
        {

            var sub = new Subscription(material, materialDeletion, materialUpdated);

            if (subscriptionDictionary.ContainsKey(material))
                subscriptionDictionary[material].Add(sub);
            else
                subscriptionDictionary.Add(material, new List<Subscription> { sub });

            return sub;

        }

        public void ResetTwin()
        {
            StopAllCoroutines();

            var connectorToDelete = materialAssetDictionary.Values.ToList();

            foreach (MaterialAsset material in connectorToDelete)
            {
                DeleteMaterialAsset(material);
            }
            connectorToDelete.Clear();

            materialAssetDictionary.Clear();
            subscriptionDictionary.Clear();
        }

    }

}
