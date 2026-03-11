
using System.Collections.Generic;
using umi3d.edk;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public class GenericPart : AbstractAsset
    {
        private GenericProduct product = null;
        public GenericProduct Product
        {
            get => this.product;

            set
            {
                if (this.product != null)
                    this.product.parts.Remove(this);

                this.product = value;

                if (this.product != null)
                    this.product.parts.Add(this);
            }
        }

        public bool isNewPart = false;

        public Vector3 originPosition;
        public Vector3 originRotation;
        public Vector3 originScale;
        public GenericPart originParent;
        public string originLabel;

        public bool originIsAlwaysVisible;
        public bool originImmersiveOnly;
        public bool originTraversable;
        public bool originBlockingInteraction;
        public bool originPartOfNavMesh;

        protected override AbstractAsset SetupInstance(GameObject gameObject)
        {
            return this;
        }

        /// <summary>
        /// Inform TwinMemory if the Part has information to be saved.
        /// </summary>
        /// <returns>The need to save this part.</returns>
        public bool NeedToBeMemoried()
        {
            return (this.isNewPart ||
                    !IsVisibleForMemory() ||
                    this.originPosition != this.Position ||
                    this.originRotation != this.Rotation ||
                    this.originScale != this.Scale ||
                    this.originParent != (this.parent as GenericPart) ||
                    this.originLabel != this.Label ||
                    this.IsAlwaysVisible != this.originIsAlwaysVisible ||
                    this.ImmersiveOnly != this.originImmersiveOnly ||
                    this.Traversable != this.originTraversable ||
                    this.BlockingInteraction != this.originBlockingInteraction ||
                    this.PartOfNavMesh != this.originPartOfNavMesh ||
                    this.dataSources.Count > 0);
        }

        public void SetOriginPropertiesToCurrentState()
        {
            this.originPosition = this.Position;
            this.originRotation = this.Rotation;
            this.originScale = this.Scale;
            this.originParent = GetParent() as GenericPart;
            this.originLabel = this.Label;

            this.originIsAlwaysVisible = this.IsAlwaysVisible;
            this.originBlockingInteraction = this.BlockingInteraction;
            this.originImmersiveOnly = this.ImmersiveOnly;
            this.originTraversable = this.Traversable;
            this.originPartOfNavMesh = this.PartOfNavMesh;
        }

        #region Diffs

        public override TwinMemoryDiffModification GetDiffSave()
        {
            if (this.currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            TwinMemoryDiffModification diffJson = base.GetDiffSave() ?? new TwinMemoryDiffModification() { Type = DiffType.Asset };

            diffJson.SetField("productId", this.Product.id);
            diffJson.SetField("partName", this.Name);

            if ((this.parent as GenericPart) != null)
            {
                if ((!this.currentState.HasField("parentName") || this.currentState.GetField<string>("parentName") != (this.parent as GenericPart).Name))
                    diffJson.SetField("parentName", (this.parent as GenericPart).Name);
            }
            else if (this.parent != null) // Parent is GenericProduct
            {
                if (!this.currentState.HasField("parentId"))
                    diffJson.SetField("parentId", (this.parent as AbstractAsset).id);
            }

            return (diffJson.ModificationsCount > 3) ? diffJson : null;
        }

        public override TwinMemoryDiffModification GetDiffDelete()
        {
            TwinMemoryDiffModification deleteJson = null;

            if (this.NeedDeleteDiff && this.Product != null)
            {
                deleteJson = new TwinMemoryDiffModification() { Type = DiffType.Asset };
                deleteJson.SetField("productId", this.Product.id);
                deleteJson.SetField("partName", this.Name);
            }

            return deleteJson;
        }

        public override List<Operation> ReceiveDiff(TwinMemoryDiffModification diff)
        {
            var operations = new List<Operation>();

            operations.AddRange(base.ReceiveDiff(diff));

            if (diff.HasField("parentName"))
            {
                Vector3 p = this.Position;
                Vector3 r = this.Rotation;
                Vector3 s = this.Scale;

                var part = this.Product.GetChildPartWithName(diff.GetField<string>("parentName")) as GenericPart;

                if (part == null)
                    Console.Log("Part named <b>" + diff.GetField<string>("parentName") + "</b> couldn't be found when loading a diff.", LOG_SEVERITY.Low);
                else
                    part.Add(this);

                operations.Add(SetPosition(p));
                operations.Add(SetRotation(r));
                operations.Add(SetScale(s));
            }

            if (diff.HasField("parentId"))
            {
                Vector3 p = this.Position;
                Vector3 r = this.Rotation;
                Vector3 s = this.Scale;

                this.Product.Add(this);

                operations.Add(SetPosition(p));
                operations.Add(SetRotation(r));
                operations.Add(SetScale(s));
            }

            return operations;
        }

        public override void SetCurrentState()
        {
            base.SetCurrentState();

            if ((this.parent as GenericPart) != null)
            {
                if (this.currentState.HasField("parentId"))
                    this.currentState.RemoveField("parentId");

                this.currentState.SetField("parentName", (this.parent as GenericPart).Name);
            }
            else if (this.parent != null) // Parent is GenericProduct
            {
                if (this.currentState.HasField("parentName"))
                    this.currentState.RemoveField("parentName");

                this.currentState.SetField("parentId", (this.parent as AbstractAsset).id);
            }
        }

        public void SetCurrentStateWithoutDelete()
        {
            SetCurrentState();

            this.needDeleteDiff = false;
        }

        #endregion
    }
}