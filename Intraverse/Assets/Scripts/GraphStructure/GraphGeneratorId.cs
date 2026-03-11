using System;
using System.Collections.Generic;
using UnityEngine;

namespace dtm.graph
{
    /// <summary>
    /// This class is responsible for generating ids for <see cref="GraphModel"/>, <see cref="AbstractGraphNode"/>, <see cref="NodeConnection"/> or <see cref="NodePort"/>.
    /// </summary>
    public static class GraphGeneratorId
    {
        #region Static Helper

        private static readonly System.Random random = new System.Random();

        /// <summary>
        /// Stores all graph ids used for an application session.
        /// </summary>
        public static HashSet<ulong> graphIds = new HashSet<ulong>();

        /// <summary>
        /// Stores all node ids used for an application session.
        /// </summary>
        public static HashSet<ulong> nodeIds = new HashSet<ulong>();

        /// <summary>
        /// Stores all node port ids used for an application session.
        /// </summary>
        public static HashSet<ulong> portIds = new HashSet<ulong>();

        /// <summary>
        /// Stores all node connection ids used for an application session.
        /// </summary>
        public static HashSet<ulong> connectionIds = new HashSet<ulong>();

        /// <summary>
        /// Generates a unique id for a <see cref="GraphModel"/>.
        /// </summary>
        /// <returns></returns>
        public static ulong GenerateGraphModelID()
        {
            ulong value = LongRandom(100010);
            while (graphIds.Contains(value)) value = LongRandom(100010);

            graphIds.Add(value);

            return value;
        }

        /// <summary>
        /// Generates a unique id for a <see cref="AbstractGraphNode"/>.
        /// </summary>
        /// <returns></returns>
        public static ulong GenerateNodeModelID()
        {
            ulong value = LongRandom(100010);
            while (portIds.Contains(value)) value = LongRandom(100010);

            portIds.Add(value);

            return value;
        }

        /// <summary>
        /// Generates a unique id for a <see cref="NodeConnection"/>.
        /// </summary>
        /// <returns></returns>
        public static ulong GenerateNodeConnectionID()
        {
            ulong value = LongRandom(100010);
            while (connectionIds.Contains(value)) value = LongRandom(100010);

            connectionIds.Add(value);

            return value;
        }

        /// <summary>
        /// Generates a unique id for a <see cref="NodePort"/>.
        /// </summary>
        /// <returns></returns>
        public static ulong GenerateNodePortID()
        {
            ulong value = LongRandom(100010);
            while (connectionIds.Contains(value)) value = LongRandom(100010);

            connectionIds.Add(value);

            return value;
        }

        /// <summary>
        /// Return a random ulong with a min value;
        /// </summary>
        /// <param name="min">min value for this ulong. this should be inferior to 4,294,967,295/2</param>
        /// <returns></returns>
        public static ulong LongRandom(ulong min)
        {
            byte[] buf = new byte[64];
            random.NextBytes(buf);
            ulong longRand = (ulong)Mathf.Abs(BitConverter.ToInt64(buf, 0));
            if (longRand < min) return longRand + min;
            return longRand;
        }

        #endregion
    }
}