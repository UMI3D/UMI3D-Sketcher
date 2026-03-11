using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Vector2 = Intraverse.Common.Common.Vector2;
using Vector3 = Intraverse.Common.Common.Vector3;
using Vector4 = Intraverse.Common.Common.Vector4;
using Quaternion = Intraverse.Common.Common.Quaternion;
#endif
using Random = System.Random;

namespace Intraverse.GraphEditor.Controller.Node.Math
{
    [NodeFilters(NodeFilters.CORE)]
    [NodeLabel("Math/Random")]
    public class RandomNode : AbstractNodeController
    {
        private GraphAnchor minRangeInAnchor, maxRangeInAnchor, useRangeInAnchor;

        private GraphAnchor triggerOutAnchor, resultOutAnchor;

        private Random random;

        public RandomNode(IGraphController controller) : base(controller)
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
                    .Build(out this.useRangeInAnchor),

                CreateValueInAnchor("Min", typeof(object))
                    .ValueDisplayed()
                    .ValueInteractable()
                    .Build(out this.minRangeInAnchor),

                CreateValueInAnchor("Max", typeof(object))
                    .ValueDisplayed()
                    .ValueInteractable()
                    .Build(out this.maxRangeInAnchor)
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
               CreateTriggerOutAnchor("")
                    .Build(out this.triggerOutAnchor),
               CreateValueOutAnchor("Value", typeof(float))
                    .CanLink(CanLink)
                    .OnLinkCreate(OnLinkCreated)
                    .ValueDisplayed()
                    .DefaultValue(0f)
                    .Build(out this.resultOutAnchor),
            };
        }

        private bool? CanLink(GraphAnchor from, GraphAnchor to)
        {
            Type type = Type.GetType(to.Type);

            switch (type)
            {
                case Type _ when type == typeof(bool):
                case Type _ when type == typeof(float):
                case Type _ when type == typeof(int):
                case Type _ when type == typeof(short):
                case Type _ when type == typeof(uint):
                case Type _ when type == typeof(ulong):
                case Type _ when type == typeof(ushort):
                case Type _ when type == typeof(Vector2):
                case Type _ when type == typeof(Vector3):
                case Type _ when type == typeof(Vector4):
                case Type _ when type == typeof(Quaternion):
                    return true;
            }

            return false;
        }

        private void OnLinkCreated(GraphAnchor anchor, GraphLink link)
        {
            GraphAnchor to = this.GraphController.Entities.GetEntity<GraphAnchor>(link.To);

            this.minRangeInAnchor.Type = this.maxRangeInAnchor.Type = anchor.Type = to.Type;

            NotifyViewSetEntity(this.minRangeInAnchor);
            NotifyViewSetEntity(this.maxRangeInAnchor);
            NotifyViewSetEntity(anchor);
        }

        private void Update(GraphAnchor anchor, object value)
        {
            this.resultOutAnchor.Value = ComputeValue(Type.GetType(this.resultOutAnchor.Type));
            this.triggerOutAnchor.TriggerObservers();
        }

        private float Minf => this.useRangeInAnchor.Value is bool b1 && b1 ? this.minRangeInAnchor.TryConvertValue<float>() : float.MinValue;

        private float Maxf => this.useRangeInAnchor.Value is bool b1 && b1 ? this.maxRangeInAnchor.TryConvertValue<float>() : float.MaxValue;

        private short Mins => this.useRangeInAnchor.Value is bool b1 && b1 && (this.minRangeInAnchor.Value is short fm) ? fm : short.MinValue;

        private short Maxs => this.useRangeInAnchor.Value is bool b1 && b1 && (this.maxRangeInAnchor.Value is short fM) ? fM : short.MaxValue;

        private ushort Minus => this.useRangeInAnchor.Value is bool b1 && b1 && (this.minRangeInAnchor.Value is ushort fm) ? fm : ushort.MinValue;

        private ushort Maxus => this.useRangeInAnchor.Value is bool b1 && b1 && (this.maxRangeInAnchor.Value is ushort fM) ? fM : ushort.MaxValue;

        private int Mini => this.useRangeInAnchor.Value is bool b1 && b1 ? this.minRangeInAnchor.TryConvertValue<int>() : int.MinValue;

        private int Maxi => this.useRangeInAnchor.Value is bool b1 && b1 ? this.maxRangeInAnchor.TryConvertValue<int>() : int.MaxValue;

        private uint Minui => this.useRangeInAnchor.Value is bool b1 && b1 && (this.minRangeInAnchor.Value is uint fm) ? fm : uint.MinValue;

        private uint Maxui => this.useRangeInAnchor.Value is bool b1 && b1 && (this.maxRangeInAnchor.Value is uint fM) ? fM : uint.MaxValue;

        private long MinL => this.useRangeInAnchor.Value is bool b1 && b1 && (this.minRangeInAnchor.Value is long fm) ? fm : long.MinValue;

        private long MaxL => this.useRangeInAnchor.Value is bool b1 && b1 && (this.maxRangeInAnchor.Value is long fM) ? fM : long.MaxValue;

        private ulong MinUL => this.useRangeInAnchor.Value is bool b1 && b1 && (this.minRangeInAnchor.Value is ulong fm) ? fm : ulong.MinValue;

        private ulong MaxUL => this.useRangeInAnchor.Value is bool b1 && b1 && (this.maxRangeInAnchor.Value is ulong fM) ? fM : ulong.MaxValue;

        private object ComputeValue(Type type)
        {
            switch (type)
            {
                case Type _ when type == typeof(float):
                    return FloatRandom(this.Minf, this.Maxf, this.random);

                case Type _ when type == typeof(int):
                    return this.random.Next(this.Mini, this.Maxi);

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
#if UNITY_REFERENCES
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
#endif
                case Type _ when type == typeof(bool):
                    return this.random.Next(0, 2) == 1;
            }

            ;

            return null;
        }

        #region Random

        private uint UIntRandom(uint min, uint max)
        {
            ulong range = (ulong)max - (ulong)min;
            ulong rand = (ulong)(this.random.NextDouble() * range);

            return (uint)(min + rand);
        }

        private float FloatRandom(float min, float max, Random rand)
        {
            // Generate a random double in [0,1) and scale to [min, max)
            double range = (double)max - (double)min;
            double sample = rand.NextDouble(); // [0,1)
            float result = (float)(min + sample * range);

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