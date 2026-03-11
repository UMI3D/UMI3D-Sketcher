using System;
using System.Collections.Generic;
using System.Linq;

namespace com.inetum.agent.knowledge
{
    /// <summary>
    /// A chunk of text from a txt document.
    /// </summary>
    public class TextChunk : IKnowledgePiece
    {
        public string Text { get; set; }

        public double[] EmbeddingVector { get; set; } = new double[0];

        [Obsolete("Use Text instead.")]
        public string GetText() => this.Text;

        [Obsolete("Use EmbeddingVector instead.")]
        public IEnumerable<float> GetVectors() => this.EmbeddingVector.Cast<float>();

        [Obsolete("Use EmbeddingVector instead.")]
        public void SetVectors(IEnumerable<float> vectors) => this.EmbeddingVector = vectors == null ? new double[0] : vectors.Cast<double>().ToArray();

        [Obsolete("Use EmbeddingVector instead.")]
        public void SetVectors(IEnumerable<double> vectors) => this.EmbeddingVector = vectors == null ? new double[0] : vectors.ToArray();

        public override string ToString() => this.Text;
    }
}