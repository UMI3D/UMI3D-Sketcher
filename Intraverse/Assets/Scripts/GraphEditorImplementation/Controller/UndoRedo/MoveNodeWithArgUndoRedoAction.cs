using DigitalTwinMaker;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#endif

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class MoveNodeWithArgUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId;

        private readonly List<(ulong, Vector2, string)> oldPositions = new(), newPositions = new();

        public MoveNodeWithArgUndoRedoAction(ulong graphId, List<(ulong id, Vector2 oldPos, Vector2 newPos, string arg)> data)
        {
            this.graphId = graphId;

            foreach ((ulong id, Vector2 oldPos, Vector2 newPos, string arg) in data)
            {
                this.oldPositions.Add((id, oldPos, arg));
                this.newPositions.Add((id, newPos, arg));
            }
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.MoveNodesWithArg(this.graphId, this.oldPositions);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.MoveNodesWithArg(this.graphId, this.newPositions);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}