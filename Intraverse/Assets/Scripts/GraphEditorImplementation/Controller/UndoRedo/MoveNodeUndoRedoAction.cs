using DigitalTwinMaker;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
#endif

namespace Intraverse.GraphEditor.Implementation.Controller.UndoRedo
{
    public class MoveNodeUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ulong graphId;

        private readonly List<(ulong, Vector2)> oldPositions = new(), newPositions = new();

        public MoveNodeUndoRedoAction(ulong graphId, List<(ulong id, Vector2 oldPos, Vector2 newPos)> data)
        {
            this.graphId = graphId;

            foreach ((ulong id, Vector2 oldPos, Vector2 newPos) in data)
            {
                this.oldPositions.Add((id, oldPos));
                this.newPositions.Add((id, newPos));
            }
        }

        public override void Undo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.MoveNodes(this.graphId, this.oldPositions);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            UndoRedoManager.CanUndoOrRedo = false;

            Common.GraphEditor.controller.MoveNodes(this.graphId, this.newPositions);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}