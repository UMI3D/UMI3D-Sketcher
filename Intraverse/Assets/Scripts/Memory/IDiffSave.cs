using System.Collections.Generic;
using umi3d.edk;

namespace DigitalTwinMaker
{
    public enum DiffType { TwinPlayer, Connector, Asset, Component, Resource, Layer, View, GraphEditor, ConnectorResource, MaterialAsset, ScriptableObjectAsset }

    public interface IDiffSave
    {
        TwinMemoryDiffModification CurrentState { get; }

        bool NeedDeleteDiff { get; set; }

        TwinMemoryDiffModification GetDiffSave();

        TwinMemoryDiffModification GetDiffDelete();

        List<Operation> ReceiveDiff(TwinMemoryDiffModification diff);

        void SetCurrentState();
    }
}