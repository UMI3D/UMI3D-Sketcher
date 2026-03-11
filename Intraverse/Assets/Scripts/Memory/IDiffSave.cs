using Gfi.Utils.Json;
using System.Collections.Generic;
using umi3d.edk;

namespace DigitalTwinMaker
{
    public enum DiffType { TwinPlayer, Connector, Asset, Component, Resource, Layer, View, ProcessEditor, GraphEditor, ConnectorResource, MaterialAsset, ScriptableObjectAsset}

    public interface IDiffSave
    {
        JSONObject CurrentState { get; }
        bool NeedDeleteDiff { get; set; }

        JSONObject GetDiffSave();
        JSONObject GetDiffDelete();
        List<Operation> ReceiveDiff(JSONObject diff);

        void SetCurrentState();

    }

}