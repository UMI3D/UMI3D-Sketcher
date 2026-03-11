using Gfi.Utils.Json;
using System;
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Connector
{
    public class ConnectorAttribute : Attribute
    {
        private string label;
        private bool isUnique;
        private bool hideInCreationMenu;
        private bool hideInLibrary;

        public ConnectorAttribute(string label) : this(label, false, false)
        {
        }

        public ConnectorAttribute(string label, bool isUnique) : this(label, isUnique, false)
        {
        }

        public ConnectorAttribute(bool isUnique) : this(null, isUnique, false)
        {
        }

        public ConnectorAttribute(bool isUnique, bool hideInCreationMenu) : this(null, isUnique, hideInCreationMenu)
        {
        }

        public ConnectorAttribute(string label = "", bool isUnique = false, bool hideInCreationMenu = false, bool hideInLibrary = false)
        {
            this.label = label;
            this.isUnique = isUnique;
            this.hideInCreationMenu = hideInCreationMenu;
            this.hideInLibrary = hideInLibrary;
        }

        public virtual string Label
        {
            get => label;

            set => label = value;
        }

        public virtual bool IsUnic
        {
            get => isUnique;

            set => isUnique = value;
        }

        public virtual bool HideInCreationMenu
        {
            get => hideInCreationMenu;

            set => hideInCreationMenu = value;
        }

        public virtual bool HideInLibrary
        {
            get => hideInLibrary;

            set => hideInLibrary = value;
        }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ConnectorCreateField : Attribute
    {
        public Type type { get; protected set; }

        public ConnectorCreateField(Type type)
        {
            this.type = type;
        }


    }

    /// <summary>
    /// Class to add Customs field in the Add Connector PopUp.
    /// </summary>
    public abstract class ConnectorCreateFieldInspector
    {

        protected ConnectorCreateFieldInspector() { }

        /// <summary>
        /// Should Return A VisualElement that will be add in the AddLibraryPopUp;
        /// </summary>
        public virtual UnityEngine.UIElements.VisualElement GetInspector() { return null; }
        /// <summary>
        /// Should Return A class containing info needed by the Connector to be instanciate.
        /// </summary>
        public virtual (bool, IConnectorCreationInfo) GetInfo(out string error) { error = "Ok"; return (true, null); }

        /// <summary>
        /// ClearVisualElement
        /// </summary>
        public virtual void Clear() { }


    }

    /// <summary>
    /// Class containing info needed by the Connector to be instanciate.
    /// </summary>
    public class IConnectorCreationInfo : JsonEntity
    {
        public IConnectorCreationInfo()
        {
        }
    }

    public abstract class AbstractConnector : IConnector
    {
        public string connectorId { get; set; }
        public string connectorVersion { get; set; }

        public abstract string GetName();

        public IConnectorCreationInfo info { get; set; }

        public AbstractConnector(string connectorId, string connectorVersion, IConnectorCreationInfo info)
        {
            this.connectorId = connectorId;
            this.connectorVersion = connectorVersion;
            this.info = info;
        }

        private readonly List<UnityEngine.Coroutine> coroutines = new List<UnityEngine.Coroutine>();
        public UnityEngine.Coroutine StartCoroutine(System.Collections.IEnumerator routine)
        {
            Coroutine coroutine = TwinPlayer.StartCoroutine(routine);
            coroutines.Add(coroutine);
            return coroutine;
        }

        public void StopCoroutine(UnityEngine.Coroutine routine)
        {
            coroutines.Remove(routine);
            TwinPlayer.StopCoroutine(routine);
        }

        public void StopAllCoroutine()
        {
            coroutines.ForEach((routine) => TwinPlayer.StopCoroutine(routine));
            coroutines.Clear();
        }

        public abstract List<AbstractSubscription> subscriptions { get; set; }
        public abstract void OnSubscription(AbstractSubscription subscription);
        public abstract void OnUnsubscription(AbstractSubscription subscription);

        protected static bool CheckForDuplicate(GameObject go)
        {
            var dictionary = new Dictionary<string, int>();

            int v;
            bool duplicate = false;
            foreach (Transform t in go.GetComponentsInChildren<Transform>())
            {
                if (t == go.transform)
                    continue;

                if (dictionary.TryGetValue(t.name, out v))
                {
                    dictionary[t.name] = v + 1;

                    duplicate = true;
                }
                else
                    dictionary.Add(t.name, 1);
            }

            bool sdkCloneDoublon = dictionary.TryGetValue($"{go.name}(Clone)", out v);
            // Fix temporaire car, côté SDK, si un enfant a le nom du bundle + (Clone), l'objet ne sera jamais chargé.

            if (!duplicate && !sdkCloneDoublon)
                return false;

            string error = "";

            if (sdkCloneDoublon)
                error += $"There {((v > 1) ? "are" : "is")} {v} object{((v > 1) ? "s" : "")} having the name <b>{go.name}(Clone)</b> inside the bundle. No object can be named <b><BundleName>(Clone)</b>, or the whole bundle won't appear for a client connecting to " + Application.productName + ".\n\n";

            if (duplicate)
            {
                error += $"Can't load the hierarchical object <b>{go.name}</b> because we found names duplicated on the object.\nThe duplicated names are :\n";

                foreach (KeyValuePair<string, int> pair in dictionary)
                {
                    if (pair.Value > 1)
                        error += $"\n{pair.Value}x {pair.Key}";
                }
            }

            Console.Log(error, LOG_SEVERITY.High, true);

            return true;
        }


        #region Diff

        public JSONObject currentState = null;
        public virtual JSONObject CurrentState => currentState;

        public bool needDeleteDiff = false;
        public virtual bool NeedDeleteDiff { get => needDeleteDiff; set => needDeleteDiff = value; }


        public virtual JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                UnityEngine.Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            var diffJson = new JSONObject();
            int diffs = 0;

            diffJson.AddField("type", DiffType.Connector.ToString());
            diffJson.AddField("connectorId", connectorId);

            return (diffs > 0) ? diffJson : null;
        }

        public virtual Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.Connector.ToString());
                deleteJson.AddField("connectorId", connectorId);
            }

            return deleteJson;
        }

        public virtual List<Operation> ReceiveDiff(JSONObject diff)
        {
            var operations = new List<Operation>();

            return operations;
        }

        public virtual void SetCurrentState()
        {
            if (currentState == null)
                currentState = new Gfi.Utils.Json.JSONObject();

            needDeleteDiff = true;
        }

        #endregion
    }
}