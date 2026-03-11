using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace Intraverse.GraphEditor.Controller.Node.Math
{
    [NodeLabel("Math/Random")]
    public class RandomNode : AbstractNodeController
    {
        GraphAnchor triggerOutout;
        private Random random;

        public RandomNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineNode()
        {
            this.random = new Random();
            this.Node.Color = GraphEditorColor.numberColor;
            this.Node.Tooltip = "Generate a random value";
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("Update")
                .OnTrigger(Update)
                .Build(),

                CreateValueInAnchor("Use Range", typeof(bool))
                .DefaultValue(false)
                .ValueDisplayed()
                .ValueInteractable()
                .Build(),

                CreateValueInAnchor("Min", typeof(object))
                .OnTrigger(SetValue)
                .ValueDisplayed()
                .ValueInteractable()
                .Build(),

                CreateValueInAnchor("Max", typeof(object))
                .OnTrigger(SetValue)
                .ValueDisplayed()
                .ValueInteractable()
                .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
               CreateTriggerOutAnchor("").Build(out this.triggerOutout),
               CreateValueOutAnchor("Value", typeof(float))
                    .CanLink(CanLink)
                    .ValueDisplayed()
                    .DefaultValue(ComputeValue(typeof(float)))
                    .Build(),
            };
        }

        private bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            from.Type = to.Type;
            return true;
        }

        private void Update(GraphAnchor anchor, object value)
        {
            Type type = GetOutputType();
            this.Outputs[0].Type = type?.AssemblyQualifiedName;
            this.Outputs[0].Value = ComputeValue(type);
            this.triggerOutout.TriggerObservers();
        }

        private void SetValue(GraphAnchor anchor, object value)
        {
            anchor.Type = GetOtherType(anchor, value);
            anchor.Value = value;
        }

        private Type GetOutputType()
        {
            foreach (GraphLink l in this.Outputs[0].Links)
            {
                ulong id = l.To;
                GraphAnchor anchor = this.GraphController.Entities.GetEntity<GraphAnchor>(id);
                if (anchor is null)
                    continue;
                Type type = GetTypeFormString(anchor.Type);
                if (type is not null)
                    return type;
            };

            return typeof(float);
        }

        private Type GetTypeFormString(string TypeStr)
        {
            var type = Type.GetType(TypeStr);
            if (type is null)
            {
                foreach (System.Reflection.Assembly a in AppDomain.CurrentDomain.GetAssemblies())
                {
                    type = a.GetType(TypeStr);
                    if (type is not null)
                        break;
                };
            }

            if (type is null)
                UnityEngine.Debug.LogWarning($"Type {TypeStr} was not found in any assemblies of the current domain");

            return type;
        }

        private float Minf => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is float fm) ? fm : float.MinValue;

        private float Maxf => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is float fM) ? fM : float.MaxValue;

        private short Mins => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is short fm) ? fm : short.MinValue;

        private short Maxs => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is short fM) ? fM : short.MaxValue;

        private ushort Minus => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is ushort fm) ? fm : ushort.MinValue;

        private ushort Maxus => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is ushort fM) ? fM : ushort.MaxValue;

        private int Mini => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is int fm) ? fm : int.MinValue;

        private int Maxi => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is int fM) ? fM : int.MaxValue;

        private uint Minui => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is uint fm) ? fm : uint.MinValue;

        private uint Maxui => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is uint fM) ? fM : uint.MaxValue;

        private long MinL => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is long fm) ? fm : long.MinValue;

        private long MaxL => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is long fM) ? fM : long.MaxValue;

        private ulong MinUL => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[2].Value is ulong fm) ? fm : ulong.MinValue;

        private ulong MaxUL => this.Inputs[1].Value is bool b1 && b1 && (this.Inputs[3].Value is ulong fM) ? fM : ulong.MaxValue;

        private object ComputeValue(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof(float):
                    return UnityEngine.Random.Range(this.Minf, this.Maxf);

                case Type _ when type == typeof(int):
                    return UnityEngine.Random.Range(this.Mini, this.Maxi);

                case Type _ when type == typeof(long):
                    return LongRandom(this.MinL, this.MaxL, this.random);

                case Type _ when type == typeof(short):
                    return ShortRandom(this.Mins, this.Maxs, this.random);

                case Type _ when type == typeof(uint):
                    return UIntRandom(this.Minui, this.Maxui);

                case Type _ when type == typeof(ulong):
                    return LongRandom(this.MinUL, this.MaxUL, this.random);

                case Type _ when type == typeof(ushort):
                    return ShortRandom(this.Minus, this.Maxus, this.random);

                case Type _ when type == typeof(Vector2):
                    return new Vector2(
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf));

                case Type _ when type == typeof(Vector3):
                    return new Vector3(
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf)
                        );

                case Type _ when type == typeof(Vector4):
                    return new Vector4(
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf),
                        UnityEngine.Random.Range(this.Minf, this.Maxf)
                        );

                case Type _ when type == typeof(Quaternion):
                    return UnityEngine.Random.rotation;

                case Type _ when type == typeof(bool):
                    return UnityEngine.Random.Range(0, 2) == 1;
            };

            return null;
        }

        #region Random

        private uint UIntRandom(uint min, uint max)
        {
            int sMin = (int)(min - int.MaxValue);
            int sMax = (int)(max - int.MaxValue);

            int longRand = UnityEngine.Random.Range(sMin, sMax);

            uint result = longRand <= 0 ? (uint)(longRand + int.MaxValue) : int.MaxValue + (uint)longRand;
            return result;
        }

        private long LongRandom(long min, long max, Random rand)
        {
            byte[] buf = new byte[8];
            rand.NextBytes(buf);
            long longRand = BitConverter.ToInt64(buf, 0);

            return System.Math.Abs(longRand % (max - min)) + min;
        }

        private ulong LongRandom(ulong min, ulong max, Random rand)
        {
            long sMin = (long)(min - long.MaxValue);
            long sMax = (long)(max - long.MaxValue);

            long longRand = LongRandom(sMin, sMax, rand);

            ulong result = longRand <= 0 ? (ulong)(longRand + long.MaxValue) : long.MaxValue + (ulong)longRand;
            return result;
        }

        private short ShortRandom(short min, short max, Random rand)
        {
            byte[] buf = new byte[8];
            rand.NextBytes(buf);
            short longRand = BitConverter.ToInt16(buf, 0);

            return (short)(System.Math.Abs(longRand % (max - min)) + min);
        }

        private ushort ShortRandom(ushort min, ushort max, Random rand)
        {
            short sMin = (short)(min - short.MaxValue);
            short sMax = (short)(max - short.MaxValue);

            short Randomshort = ShortRandom(sMin, sMax, rand);

            ushort result = Randomshort <= 0 ? (ushort)(Randomshort + short.MaxValue) : (ushort)(short.MaxValue + (ushort)Randomshort);
            return result;
        }
        #endregion
    }
}