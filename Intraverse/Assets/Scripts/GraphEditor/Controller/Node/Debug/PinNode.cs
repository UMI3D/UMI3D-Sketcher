using Intraverse.Common.Serialization;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System.Collections.Generic;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Intraverse.GraphEditor.Controller.Node
{
    [NodeLabel("Pin")]
    [NodeFilters(NodeFilters.CORE)]
    public class PinNode : AbstractNodeController
    {
        public static readonly string viewType = "Intraverse.GraphEditor.View.CustomElement.CustomNode.PinNodeElement";
        PinLinker linker;

        const string LEFT = "Left";
        const string RIGHT = "Right";
        const string REVERT_LEFT = "RevertLeft";
        const string REVERT_RIGHT = "RevertRight";
        const string REVERT_CENTER = "RevertCenter";

        GraphAnchor leftPositionAnchor;
        GraphAnchor rightPositionAnchor;
        GraphAnchor splitAnchor;

        public PinNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.Node.CustomViewType = "Intraverse.GraphEditor.View.CustomElement.CustomNode.PinNodeElement";
            this.Node.Tooltip = "Links two nodes without a displayed link";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.linker = new(this, 0, 0);

            this.InternalInputs = new()
            {
                CreateValueInAnchor("In", typeof(object))
                    .OnTrigger(OnTrigger)
                    .CanLink(this.linker.CanLink)
                    .OnLinkDeleted(this.linker.OnLinkDeleted)
                    .OnLinkCreate(this.linker.OnLinkCreated)
                    .Build(),
                CreateValueInAnchor("split", typeof(bool))
                    .DefaultValue(false)
                    .Build(out this.splitAnchor),
                CreateValueInAnchor("left", typeof(Vector2))
                    .DefaultValue(Vector2.zero)
                    .Build(out this.leftPositionAnchor),
                CreateValueInAnchor("right", typeof(Vector2))
                    .DefaultValue(Vector2.zero)
                    .Build(out this.rightPositionAnchor),
            };
            this.InternalOutputs = new()
            {
                CreateValueOutAnchor("Out", typeof(object))
                    .CanLink(this.linker.CanLink)
                    .OnLinkDeleted(this.linker.OnLinkDeleted)
                    .OnLinkCreate(this.linker.OnLinkCreated)
                    .Build()
            };
        }

        private void OnTrigger(GraphAnchor anchor, object arg2)
        {
            this.Inputs[0].Value = arg2;
            if (this.Inputs[0].AnchorType == AnchorType.TriggerIn)
            {
                if (this.Outputs[0].Value != arg2)
                    this.Outputs[0].Value = arg2;

                this.Outputs[0].TriggerObservers();
            }
            else
                this.Outputs[0].Value = arg2;
        }

        public List<(ulong id, Vector2 oldPos, Vector2 newPos, string arg)> SetPositionWithArg(ulong id, Vector2 position, string arg)
        {
            switch (arg)
            {
                case LEFT:
                    {
                        Vector2 oldLeft = this.leftPositionAnchor.TryConvertValue<Vector2>();
                        Vector2 right = this.rightPositionAnchor.TryConvertValue<Vector2>();
                        var center = (Vector2)this.Node.Position;

                        List<(ulong id, Vector2 oldPos, Vector2 newPos, string arg)> data = UndoableRecenter(id, oldLeft, right, ref position, ref right, ref center, true);

                        return data;
                    }

                case RIGHT:
                    {
                        Vector2 left = this.leftPositionAnchor.TryConvertValue<Vector2>();
                        Vector2 oldRight = this.rightPositionAnchor.TryConvertValue<Vector2>();
                        var center = (Vector2)this.Node.Position;

                        List<(ulong id, Vector2 oldPos, Vector2 newPos, string arg)> data = UndoableRecenter(id, left, oldRight, ref left, ref position, ref center, false);

                        return data;
                    }

                case REVERT_LEFT:
                    {
                        (ulong id, Vector2 oldPos, Vector2 newPos, string arg) result = (id, this.leftPositionAnchor.TryConvertValue<Vector2>(), position, arg);
                        this.leftPositionAnchor.Value = position;

                        return new() { result };
                    }

                case REVERT_RIGHT:
                    {
                        (ulong id, Vector2 oldPos, Vector2 newPos, string arg) result = (id, this.rightPositionAnchor.TryConvertValue<Vector2>(), position, arg);
                        this.rightPositionAnchor.Value = position;

                        return new() { result };
                    }

                case REVERT_CENTER: //Last undo
                    {
                        (ulong id, Vector2 oldPos, Vector2 newPos, string arg) result = (id, this.Node.Position, position, arg);
                        this.Node.Position = position;

                        Vector2 left = this.leftPositionAnchor.TryConvertValue<Vector2>();
                        Vector2 right = this.rightPositionAnchor.TryConvertValue<Vector2>();
                        bool oldSplitted = this.splitAnchor.TryConvertValue<bool>();
                        bool splitted = Vector2.Distance(left, right) >= 10f;

                        if (splitted != oldSplitted)
                            this.splitAnchor.Value = splitted;

                        return new() { result };
                    }
            }

            return new();
        }

        List<(ulong id, Vector2 oldPos, Vector2 newPos, string arg)> UndoableRecenter(ulong id, Vector2 oldLeft, Vector2 oldRight, ref Vector2 left, ref Vector2 right, ref Vector2 center, bool isLeft)
        {
            (ulong id, Vector2 oldPos, Vector2 newPos, string arg) lData = (id, oldLeft, default, REVERT_LEFT);
            (ulong id, Vector2 oldPos, Vector2 newPos, string arg) cData = (id, center, default, REVERT_CENTER);
            (ulong id, Vector2 oldPos, Vector2 newPos, string arg) rData = (id, oldRight, default, REVERT_RIGHT);

            bool split;

            if (Vector2.Distance(left, right) < 10f)
            {
                center += isLeft ? right : left;
                left = Vector2.zero;
                right = Vector2.zero;
                split = false;
            }
            else
            {
                Vector2 bar = left + right;
                bar /= 2;

                left -= bar;
                right -= bar;
                center += bar;

                split = true;
            }

            lData.newPos = left;
            rData.newPos = right;
            cData.newPos = center;

            this.Node.Position = center;

            if (split != this.splitAnchor.TryConvertValue<bool>())
            {
                this.splitAnchor.Value = split;
                this.splitAnchor.Data = ObjectSerializer.Serialize(split);
            }

            this.leftPositionAnchor.Value = left;
            this.leftPositionAnchor.Data = ObjectSerializer.Serialize(left);

            this.rightPositionAnchor.Value = right;
            this.rightPositionAnchor.Data = ObjectSerializer.Serialize(right);

            return new() { lData, rData, cData };
        }
    }
}
