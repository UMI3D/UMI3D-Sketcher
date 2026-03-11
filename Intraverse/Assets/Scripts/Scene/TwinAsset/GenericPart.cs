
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
            get => product;

            set
            {
                if (product != null)
                    product.parts.Remove(this);

                product = value;

                if (product != null)
                    product.parts.Add(this);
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
            return (isNewPart ||
                    !IsVisibleForMemory() ||
                    originPosition != Position ||
                    originRotation != Rotation ||
                    originScale != Scale ||
                    originParent != (parent as GenericPart) ||
                    originLabel != Label ||
                    IsAlwaysVisible != originIsAlwaysVisible ||
                    ImmersiveOnly != originImmersiveOnly ||
                    Traversable != originTraversable ||
                    BlockingInteraction != originBlockingInteraction ||
                    PartOfNavMesh != originPartOfNavMesh ||
                    dataSources.Count > 0);
        }

        public void SetOriginPropertiesToCurrentState()
        {
            originPosition = Position;
            originRotation = Rotation;
            originScale = Scale;
            originParent = GetParent() as GenericPart;
            originLabel = Label;

            originIsAlwaysVisible = IsAlwaysVisible;
            originBlockingInteraction = BlockingInteraction;
            originImmersiveOnly = ImmersiveOnly;
            originTraversable = Traversable;
            originPartOfNavMesh = PartOfNavMesh;
        }

        #region Diffs

        public override Gfi.Utils.Json.JSONObject GetDiffSave()
        {
            if (currentState == null)
            {
                Debug.LogError("Shouldn't pass by here. We should never get a diff save if current state has not been set.");
                return null;
            }

            Gfi.Utils.Json.JSONObject diffJson = base.GetDiffSave() ?? new Gfi.Utils.Json.JSONObject();

            diffJson.AddField("productId", Product.id);
            diffJson.AddField("partName", Name);

            if (parent as GenericPart != null)
            {
                if ((!currentState.HasField("parentName") || currentState.GetField("parentName").str != (parent as GenericPart).Name))
                    diffJson.AddField("parentName", (parent as GenericPart).Name);
            }
            else if (parent != null) // Parent is GenericProduct
            {
                if (!currentState.HasField("parentId"))
                    diffJson.AddField("parentId", (parent as AbstractAsset).id);
            }

            return (diffJson.Count > 3) ? diffJson : null;
        }

        public override Gfi.Utils.Json.JSONObject GetDiffDelete()
        {
            Gfi.Utils.Json.JSONObject deleteJson = null;

            if (NeedDeleteDiff)
            {
                deleteJson = new Gfi.Utils.Json.JSONObject();
                deleteJson.AddField("type", DiffType.Asset.ToString());
                deleteJson.AddField("productId", Product.id);
                deleteJson.AddField("partName", Name);
            }

            return deleteJson;
        }

        public override List<Operation> ReceiveDiff(Gfi.Utils.Json.JSONObject diff)
        {
            var operations = new List<Operation>();

            operations.AddRange(base.ReceiveDiff(diff));

            if (diff.HasField("parentName"))
            {
                Vector3 p = Position;
                Vector3 r = Rotation;
                Vector3 s = Scale;

                var part = Product.GetChildPartWithName(diff.GetField("parentName").str) as GenericPart;

                if (part == null)
                    Console.Log("Part named <b>" + diff.GetField("parentName").str + "</b> couldn't be found when loading a diff.", LOG_SEVERITY.Low);
                else
                    part.Add(this);

                operations.Add(SetPosition(p));
                operations.Add(SetRotation(r));
                operations.Add(SetScale(s));
            }

            if (diff.HasField("parentId"))
            {
                Vector3 p = Position;
                Vector3 r = Rotation;
                Vector3 s = Scale;

                Product.Add(this);

                operations.Add(SetPosition(p));
                operations.Add(SetRotation(r));
                operations.Add(SetScale(s));
            }

            return operations;
        }

        public override void SetCurrentState()
        {
            base.SetCurrentState();

            if (parent as GenericPart != null)
            {
                if (currentState.HasField("parentId"))
                    currentState.RemoveField("parentId");

                currentState.AddField("parentName", (parent as GenericPart).Name);
            }
            else if (parent != null) // Parent is GenericProduct
            {
                if (currentState.HasField("parentName"))
                    currentState.RemoveField("parentName");

                currentState.AddField("parentId", (parent as AbstractAsset).id);
            }
        }

        public void SetCurrentStateWithoutDelete()
        {
            SetCurrentState();

            needDeleteDiff = false;
        }

        #endregion
    }
}