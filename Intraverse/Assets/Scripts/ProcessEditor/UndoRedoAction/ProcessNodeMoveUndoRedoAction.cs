using DigitalTwinMaker;
using dtm.process.nodes;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.process
{
    public class ProcessNodeMoveUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly List<AbstractProcessNode> nodes;
        private readonly List<Vector2> previousPositions;
        private readonly List<Vector2> newPositions;

        public ProcessNodeMoveUndoRedoAction(List<AbstractProcessNode> nodes, List<Vector2> newPositions)
        {
            this.nodes = nodes;

            previousPositions = new List<Vector2>();

            foreach (AbstractProcessNode n in nodes)
            {
                previousPositions.Add(n.position);
            }

            this.newPositions = newPositions;
        }

        public override void Undo()
        {
            var res = new List<(ulong, Vector2)>();
            for (int i = 0; i < nodes.Count; i++)
            {
                nodes[i].SetPosition(previousPositions[i]);
                res.Add((nodes[i].Id, previousPositions[i]));
            }

            if (res.Count > 0)
            {
                PlayAPI.onProcessNodeMoved.Invoke(nodes[0].Graph.Id, res);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            var res = new List<(ulong, Vector2)>();
            for (int i = 0; i < nodes.Count; i++)
            {
                nodes[i].SetPosition(newPositions[i]);
                res.Add((nodes[i].Id, newPositions[i]));
            }

            if (res.Count > 0)
            {
                PlayAPI.onProcessNodeMoved.Invoke(nodes[0].Graph.Id, res);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}