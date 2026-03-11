using System;
using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent.knowledge
{
    /// <summary>
    /// Utilities for Retrieval Augmented Generation (RAG) operations.
    /// </summary>
    public static class RAGUtils
    {
        /// <summary>
        /// Calculates the unormalized cosine similarity between two sequences of numeric values.
        /// </summary>
        /// <remarks>The cosine similarity is calculated as the sum of the element-wise products of the
        /// two sequences. Ensure that both sequences are of equal length and contain valid numeric values.</remarks>
        /// <param name="values">The first sequence of numeric values. Cannot be <see langword="null"/>.</param>
        /// <param name="other">The second sequence of numeric values. Cannot be <see langword="null"/>.</param>
        /// <returns>The cosine similarity as a <see cref="double"/>. A higher value indicates greater similarity.</returns>
        public static double CosineSimilarityUnnormalized(IEnumerable<double> values, IEnumerable<double> other) => values.Zip(other, (d1, d2) => d1 * d2).Sum();

        /// <summary>
        /// Calculates the unormalized cosine similarity between two sequences of numeric values.
        /// </summary>
        /// <remarks>The cosine similarity is calculated as the sum of the element-wise products of the
        /// two sequences. Ensure that both sequences are of equal length and contain valid numeric values.</remarks>
        /// <param name="values">The first sequence of numeric values. Cannot be <see langword="null"/>.</param>
        /// <param name="other">The second sequence of numeric values. Cannot be <see langword="null"/>.</param>
        /// <returns>The cosine similarity as a <see cref="double"/>. A higher value indicates greater similarity.</returns>
        public static float CosineSimilarityUnnormalized(IEnumerable<float> values, IEnumerable<float> other) => values.Zip(other, (d1, d2) => d1 * d2).Sum();

        /// <summary>
        /// Computes cosine similarity between two embeddings.
        /// </summary>
        /// <param name="a">First embedding.</param>
        /// <param name="b">Second embedding.</param>
        /// <returns>Cosine similarity in range [-1,1] (returns 0 if a norm is zero).</returns>
        public static double CosineSimilarity(IEnumerable<double> a, IEnumerable<double> b)
        {
            if (a == null || b == null) throw new ArgumentNullException(a == null ? nameof(a) : nameof(b));

            // Materialize to arrays to avoid multiple enumeration and enable indexing.
            double[] arrA = a as double[] ?? a.ToArray();
            double[] arrB = b as double[] ?? b.ToArray();

            if (arrA.Length != arrB.Length) throw new ArgumentException("Embedding dimensions must match.");

            double dot = 0.0, normA = 0.0, normB = 0.0;
            for (int i = 0; i < arrA.Length; i++)
            {
                double va = arrA[i];
                double vb = arrB[i];
                dot += va * vb;
                normA += va * va;
                normB += vb * vb;
            }

            if (normA == 0 || normB == 0) return 0.0;
            return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }

        /// <summary>
        /// Normalizes an embedding to L2 norm = 1. Returns a new array (original unchanged).
        /// </summary>
        public static double[] NormalizeEmbedding(IReadOnlyList<double> embedding)
        {
            if (embedding == null) throw new ArgumentNullException(nameof(embedding));
            double sumSq = 0;
            for (int i = 0; i < embedding.Count; i++)
                sumSq += embedding[i] * embedding[i];
            if (sumSq == 0) return embedding.ToArray();
            double inv = 1.0 / Math.Sqrt(sumSq);
            double[] result = new double[embedding.Count];
            for (int i = 0; i < embedding.Count; i++)
                result[i] = embedding[i] * inv;
            return result;
        }
    }
}