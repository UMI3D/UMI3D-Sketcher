using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d
{
    public class FrameTransactionDispatcher : MonoBehaviour, ITransactionDispatcher
    {
        #region Fields

        private Transaction transaction;

        public int Count => this.transaction?.Count() ?? 0;

        public bool Reliable => this.transaction?.reliable ?? false;

        #endregion

        #region

        void ITransactionDispatcher.AddIfNotNull(Operation operation, bool reliable)
        {
            lock (this)
            {
                CreateIfDoNotExist();

                this.transaction.AddIfNotNull(operation);

                if (reliable)
                    this.transaction.reliable = true;
            }
        }

        void ITransactionDispatcher.AddIfNotNull(IEnumerable<Operation> operations, bool reliable)
        {
            lock (this)
            {
                CreateIfDoNotExist();

                this.transaction.AddIfNotNull(operations);

                if (reliable)
                    this.transaction.reliable = true;
            }
        }

        private void CreateIfDoNotExist()
        {
            if (this.transaction == null)
                this.transaction = new Transaction() { reliable = false };
        }

        public void ForceSend() => LateUpdate();

        private void LateUpdate()
        {
            lock (this)
            {
                if (this.transaction == null)
                    return;
                if (this.transaction.Count() == 0)
                    return;

                this.transaction.Dispatch();
                this.transaction = null;
            }
        }

        #endregion
    }
}

