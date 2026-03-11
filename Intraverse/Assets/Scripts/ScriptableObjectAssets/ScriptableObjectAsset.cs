using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.ScriptableObjectAsset
{
    public class ScriptableObjectLabel : Attribute
    {
        private string label;

        public ScriptableObjectLabel(string label)
        {
            this.label = label;
        }

        public virtual string Label
        {
            get => label;

            set => label = value;
        }
    }

    public class ScriptableObjectModId : Attribute
    {
        private string id;

        public ScriptableObjectModId(string id)
        {
            this.id = id;
        }

        public virtual string Id
        {
            get => id;

            set => id = value;
        }
    }

    public class HiddenScriptableObject : Attribute
    {
        private bool hideAddToAsset;
        private bool hideInAsset;

        public HiddenScriptableObject(bool hideAddToAsset, bool hideInAsset)
        {
            this.hideAddToAsset = hideAddToAsset;
            this.hideInAsset = hideInAsset;
        }

        public virtual bool HideAddToAsset
        {
            get => hideAddToAsset;

            set => hideAddToAsset = value;
        }

        public virtual bool HideInAsset
        {
            get => hideInAsset;

            set => hideInAsset = value;
        }
    }

    public class Subscription
    {
        public ScriptableObjectAsset subscribedTo;
        protected bool isSubscribed;
        public Action ScriptableObjectDeleted;
        public Action ScriptableObjectUpdated;

        /// <summary>
        /// Constructor. Adds the subscription to the connector and calls OnSubscription of this connector.
        /// </summary>
        /// <param name="ScriptableObject">The connector to subscribe to.</param>
        public Subscription(ScriptableObjectAsset scriptableObject, Action scriptableObjectDeleted, Action scriptableObjectUpdated)
        {
            isSubscribed = false;
            subscribedTo = scriptableObject;
            ScriptableObjectDeleted = scriptableObjectDeleted;
            ScriptableObjectUpdated = scriptableObjectUpdated;
        }

        /// <summary>
        /// Add the Subscription to the connector it is connected to. Call the OnSubscription of the connector.
        /// </summary>
        public void Subscribe()
        {
            if (!isSubscribed)
            {
                isSubscribed = true;

                subscribedTo.subscriptions.Add(this);

                subscribedTo.OnSubscription(this);
            }
        }

        /// <summary>
        /// Unsubscribe to the connector. Effectively removes itself from the subscriptions list of the connector, and calls the OnUnsubscription of this connector.
        /// </summary>
        public void Unsubscribe()
        {
            if (isSubscribed)
            {
                isSubscribed = false;

                subscribedTo.subscriptions.Remove(this);

                subscribedTo.OnUnsubscription(this);
            }
        }
    }

    public abstract class ScriptableObjectAsset : IDiffSave
    {
        #region IDiffSave
        public Gfi.Utils.Json.JSONObject currentState = null;
        public Gfi.Utils.Json.JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }

        public virtual Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new Gfi.Utils.Json.JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.ScriptableObjectAsset.ToString());
            diffJson.AddField("scriptableObjectId", id);

            Gfi.Utils.Json.JSONObject currentInformation = Gfi.Utils.Json.JsonUtility.PreSerialize(GetMessage());
            string currentStateInformation = currentState.GetField("information").ToString();

            if (currentInformation.ToString().CompareTo(currentStateInformation) != 0 && ++diffs >= 0)
                diffJson.AddField("information", currentInformation);

            return (diffs > 0) ? diffJson : null;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.ScriptableObjectAsset.ToString());
                deleteJson.AddField("scriptableObjectId", id);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            if (diff.HasField("information"))
                ReceiveMessage(Gfi.Utils.Json.JsonUtility.Deserialize(diff.GetField("information")) as AbstractScriptableObjectMessage);

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            currentState.SetField("information", Gfi.Utils.Json.JsonUtility.PreSerialize(GetMessage()));

            needDeleteDiff = true;
        }
        #endregion

        public Connector.IScriptableObjectAssetConnector Connector = null;
        public Connector.AssetScriptableObjectAssetInformation Information = null;

        public List<Subscription> subscriptions = new List<Subscription>();

        public string id = "";
        public string pathInExplorer = "";

        protected abstract ScriptableObjectAsset Clone_CreateEmptyScriptableObject();

        /// <summary>
        /// Clone the ScriptableObject.
        /// </summary>
        /// <returns>The cloned ScriptableObject.</returns>
        public ScriptableObjectAsset Clone()
        {
            ScriptableObjectAsset cloned = Clone_CreateEmptyScriptableObject();
            cloned.Connector = Connector;
            cloned.Information = new Connector.AssetScriptableObjectAssetInformation(Information);
            _Clone(cloned);
            return cloned;
        }

        /// <summary>
        /// Clone the ScriptableObject.
        /// </summary>
        /// <returns>The cloned ScriptableObject.</returns>
        public virtual void _Clone(ScriptableObjectAsset cloned)
        {
            cloned?.ReceiveMessage(GetMessage());
        }

        public virtual void Delete()
        {
            subscriptions.ForEach((s) => s?.ScriptableObjectDeleted?.Invoke());
        }

        public abstract void ReceiveMessage(AbstractScriptableObjectMessage message);

        public virtual Connector.AssetScriptableObjectAssetInformation GetInformation()
        {
            Information.memory = GetMessage();

            return Information;
        }

        public abstract AbstractScriptableObjectMessage GetMessage();


        protected void ScriptableObjectUpdated()
        {
            subscriptions.ForEach((s) => s?.ScriptableObjectUpdated?.Invoke());
        }


        public virtual void OnSubscription(Subscription subscription) { }
        public virtual void OnUnsubscription(Subscription subscription) { }

    }

    public class AbstractScriptableObjectMessage : AbstractComponentMessage
    {
    }
}