using DigitalTwinMaker;
using System;
using System.Collections;
using UnityEngine;

namespace dtm.process.manager
{
    public class ProcessOperationObserver : AbstractProcessObserver<AbstractProcessOperation>
    {
        #region Fields

        public override string observableId { get => (this.observable != null) ? this.observable.Id : string.Empty; }

        #endregion

        #region Methods

        public ProcessOperationObserver(Action triggerAction, Action operationChangedCallback) : base(triggerAction, operationChangedCallback)
        {
            ProcessOperationManager.OnOperationDeleted += OnOperationDeleted;
        }

        public override void Clear()
        {
            if (this.observable != null)
            {
                ProcessOperationManager.StopListeningToOperationDone(this.observable.Id, OnOperationDone);
                this.observable = null;
            }

            ProcessOperationManager.OnOperationDeleted -= OnOperationDeleted;
        }

        private void OnOperationDeleted(string id)
        {
            if (id == this.observable?.Id)
            {
                SetOperation(string.Empty, false);
            }
        }

        public void SetOperation(string operationId, bool triggerEventChanged)
        {
            if (string.IsNullOrEmpty(operationId) && this.observable != null)
            {
                ProcessOperationManager.StopListeningToOperationDone(this.observable.Id, OnOperationDone);
                this.observable = null;

                if (triggerEventChanged)
                    this.objectChangedCallback?.Invoke();

                return;
            }

            if (this.observable != null)
            {
                if (this.observable.Id == operationId)
                    return;

                ProcessOperationManager.StopListeningToOperationDone(this.observable.Id, OnOperationDone);
            }

            TwinPlayer.StartCoroutine(SetOperationCoroutine(operationId, triggerEventChanged));
        }

        /// <summary>
        /// Coroutine to wait for the end of a save loading to set an <see cref="AbstractProcessOperation"/>.
        /// </summary>
        /// <param name="eventId"></param>
        /// <param name="updatePlayAPI"></param>
        /// <returns></returns>
        private IEnumerator SetOperationCoroutine(string operationId, bool triggerEventChanged)
        {
            while (TwinPlayer.Instance.IsSceneLoading() || TwinPlayer.Instance.IsSceneDiffLoading())
                yield return null;

            AbstractProcessOperation operationToSet = ProcessOperationManager.GetOperationWithId(operationId);

            if (operationToSet != null)
            {
                this.observable = operationToSet;
                ProcessOperationManager.ListenToOperationDone(this.observable.Id, OnOperationDone);
            }
            else
                Debug.Log("No operation found with id " + operationId);

            if (triggerEventChanged)
                this.objectChangedCallback?.Invoke();
        }

        private void OnOperationDone()
        {
            this.triggerAction?.Invoke();
        }

        #endregion
    }
}