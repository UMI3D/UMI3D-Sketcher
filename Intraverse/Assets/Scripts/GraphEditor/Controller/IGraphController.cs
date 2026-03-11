using Intraverse.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Interface;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller
{
    public interface IGraphController
    {
        object Context { get; set; }
        Graph Graph { get; }
        EntityCollection<GraphEntity> Entities { get; }

        event Action<object> OnContextChanged;
        event Action OnDelete;
        event Action<ulong, object> OnLocalVariableChanged;
        event Action OnStart;
        event Action OnUpdate;

        void CheckAfterLoad();
        GraphLink CreateLink(ulong fromAnchorId, ulong toAnchorId, GraphLink baseLink = null);
        void CreateLinkFromSave(GraphLink originalLink);
        GraphNode CreateNode(string nodeTypeStr, Vector2 position, GraphNode baseNode = null);
        GraphNode CreateNodeFromSave(GraphNode node);
        void Delete();
        GraphLink DeleteLink(ulong linkId);
        (GraphNode[], GraphLink[]) DeleteNode(ulong nodeId);
        INodeController GetNodeController(ulong id);
        void Load();
        List<(ulong, Vector2, Vector2)> MoveNodes(List<(ulong, Vector2)> positions);
        List<(ulong, Vector2, Vector2, string)> MoveNodesWithArg(List<(ulong, Vector2, string)> positions);
        void RaiseUpdateEvent();
        ulong RegisterEntity(GraphEntity entity, bool force = false);
        void RegisterEntity(ulong id, GraphEntity entity);
        (string, string) SetNodeInputValue(ulong nodeId, ulong anchorId, string value);
        void Unregister(ulong id);
        void VariableChanged(bool isGlobalVariable, ulong variableId, object value);
        void OtherGraphVariableChanged(ulong graphId, ulong variableId, object value);
    }
}