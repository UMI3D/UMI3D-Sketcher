using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.ScriptableObjectAsset
{

    public class ScriptableObjectAssetManager : inetum.unityUtils.SingleBehaviour<ScriptableObjectAssetManager>
    {

        public Dictionary<string, ScriptableObjectAsset> scriptableObjectAssetDictionary = new();
        public Dictionary<ScriptableObjectAsset, List<Subscription>> subscriptionDictionary = new();

        public void LoadFromSave(List<AssetScriptableObjectAssetInformation> ScriptableObjects)
        {
            ScriptableObjects.ForEach(m =>
            {
                ScriptableObjectAssetCreator.CreateScriptableObjectAsset(m);
            });
        }

        public List<AssetScriptableObjectAssetInformation> GetSave()
        {
            return this.scriptableObjectAssetDictionary.Values.Select(v => v.GetInformation()).ToList();
        }

        /// <summary>
        /// Add a connector to the manager. If a connector with the same ConnectorId exists, it won't be added and will return false.
        /// </summary>
        /// <param name="scriptableObject">The connector to add to the manager.</param>
        /// <parm name="signalPlayAPI">Signal the PlayAPI of the new connector.</parm>
        /// <returns>Either true if the connector didn't exist and was added, or false if the connector already exists.</returns>
        public bool AddScriptableObject(ScriptableObjectAsset scriptableObject)
        {
            if (this.scriptableObjectAssetDictionary.ContainsKey(scriptableObject.id))
            {
                Console.Log("A ScriptableObject with the id <b>" + scriptableObject.id + "</b> already exist.", LOG_SEVERITY.Medium);

                return false;
            }

            this.scriptableObjectAssetDictionary.Add(scriptableObject.id, scriptableObject);

            PlayAPI.OnScriptableObjectAssetCreated(scriptableObject);

            return true;
        }

        /// <summary>
        /// Delete a connector.
        /// </summary>
        /// <param name="scriptableObject"></param>
        public void DeleteScriptableObjectAsset(ScriptableObjectAsset scriptableObject)
        {
            if (this.subscriptionDictionary.ContainsKey(scriptableObject))
                foreach (Subscription sub in this.subscriptionDictionary[scriptableObject])
                    sub.Unsubscribe();

            this.subscriptionDictionary.Remove(scriptableObject);
            this.scriptableObjectAssetDictionary.Remove(scriptableObject.id);

            PlayAPI.OnScriptableObjectAssetDeleted(scriptableObject);

            TwinMemoryDiff.Instance.AddToDeleteDiff(scriptableObject.GetDiffDelete());
        }

        /// <summary>
        /// Get the connector by its connectorId.
        /// </summary>
        /// <param name="connectorId">The Id of the connector.</param>
        /// <returns>The connector.</returns>
        public ScriptableObjectAsset GetScriptableObjectAsset(string id)
        {
            return id != null && this.scriptableObjectAssetDictionary.TryGetValue(id, out ScriptableObjectAsset asset) ? asset : null;
        }

        /// <summary>
        /// Get all the managed connectors.
        /// </summary>
        /// <returns>A Collection of all the connectors currently managed.</returns>
        public ICollection<ScriptableObjectAsset> GetScriptableObjectAssets()
        {
            return this.scriptableObjectAssetDictionary.Values;
        }

        public Subscription CreateSubscription(ScriptableObjectAsset scriptableObject, Action scriptableObjectDeletion, Action scriptableObjectUpdated)
        {

            var sub = new Subscription(scriptableObject, scriptableObjectDeletion, scriptableObjectUpdated);

            if (this.subscriptionDictionary.ContainsKey(scriptableObject))
                this.subscriptionDictionary[scriptableObject].Add(sub);
            else
                this.subscriptionDictionary.Add(scriptableObject, new List<Subscription> { sub });

            return sub;

        }

        public void ResetTwin()
        {
            StopAllCoroutines();

            var connectorToDelete = this.scriptableObjectAssetDictionary.Values.ToList();

            foreach (ScriptableObjectAsset scriptableObject in connectorToDelete)
            {
                DeleteScriptableObjectAsset(scriptableObject);
            }

            connectorToDelete.Clear();

            this.scriptableObjectAssetDictionary.Clear();
            this.subscriptionDictionary.Clear();
        }
    }
}
