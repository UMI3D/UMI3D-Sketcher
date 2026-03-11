using DigitalTwinMaker.Connector;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalTwinMaker.ScriptableObjectAsset
{

    public class ScriptableObjectAssetManager : inetum.unityUtils.SingleBehaviour<ScriptableObjectAssetManager>
    {

        public Dictionary<string, ScriptableObjectAsset> scriptableObjectAssetDictionary = new Dictionary<string, ScriptableObjectAsset>();
        public Dictionary<ScriptableObjectAsset, List<Subscription>> subscriptionDictionary = new Dictionary<ScriptableObjectAsset, List<Subscription>>();

        public void LoadFromSave(List<AssetScriptableObjectAssetInformation> ScriptableObjects)
        {
            ScriptableObjects.ForEach(m =>
            {
                ScriptableObjectAssetCreator.CreateScriptableObjectAsset(m);
            });
        }

        public List<AssetScriptableObjectAssetInformation> GetSave()
        {
            return scriptableObjectAssetDictionary.Values.Select(v => v.GetInformation()).ToList();
        }

        /// <summary>
        /// Add a connector to the manager. If a connector with the same ConnectorId exists, it won't be added and will return false.
        /// </summary>
        /// <param name="scriptableObject">The connector to add to the manager.</param>
        /// <parm name="signalPlayAPI">Signal the PlayAPI of the new connector.</parm>
        /// <returns>Either true if the connector didn't exist and was added, or false if the connector already exists.</returns>
        public bool AddScriptableObject(ScriptableObjectAsset scriptableObject)
        {
            if (scriptableObjectAssetDictionary.ContainsKey(scriptableObject.id))
            {
                Console.Log("A ScriptableObject with the id <b>" + scriptableObject.id + "</b> already exist.", LOG_SEVERITY.Medium);

                return false;
            }

            scriptableObjectAssetDictionary.Add(scriptableObject.id, scriptableObject);

            PlayAPI.OnScriptableObjectAssetCreated(scriptableObject);

            return true;
        }

        /// <summary>
        /// Delete a connector.
        /// </summary>
        /// <param name="scriptableObject"></param>
        public void DeleteScriptableObjectAsset(ScriptableObjectAsset scriptableObject)
        {
            if (subscriptionDictionary.ContainsKey(scriptableObject))
                foreach (Subscription sub in subscriptionDictionary[scriptableObject])
                    sub.Unsubscribe();

            subscriptionDictionary.Remove(scriptableObject);
            scriptableObjectAssetDictionary.Remove(scriptableObject.id);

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
            return id != null && scriptableObjectAssetDictionary.TryGetValue(id, out ScriptableObjectAsset asset) ? asset : null;
        }

        /// <summary>
        /// Get all the managed connectors.
        /// </summary>
        /// <returns>A Collection of all the connectors currently managed.</returns>
        public ICollection<ScriptableObjectAsset> GetScriptableObjectAssets()
        {
            return scriptableObjectAssetDictionary.Values;
        }


        public Subscription CreateSubscription(ScriptableObjectAsset scriptableObject, Action scriptableObjectDeletion, Action scriptableObjectUpdated)
        {

            var sub = new Subscription(scriptableObject, scriptableObjectDeletion, scriptableObjectUpdated);

            if (subscriptionDictionary.ContainsKey(scriptableObject))
                subscriptionDictionary[scriptableObject].Add(sub);
            else
                subscriptionDictionary.Add(scriptableObject, new List<Subscription> { sub });

            return sub;

        }

        public void ResetTwin()
        {
            StopAllCoroutines();

            var connectorToDelete = scriptableObjectAssetDictionary.Values.ToList();

            foreach (ScriptableObjectAsset scriptableObject in connectorToDelete)
            {
                DeleteScriptableObjectAsset(scriptableObject);
            }
            connectorToDelete.Clear();

            scriptableObjectAssetDictionary.Clear();
            subscriptionDictionary.Clear();
        }

    }

}
