using System.Collections.Generic;

namespace com.inetum.agent.knowledge
{
    public interface IKnowledgePiece
    {
        public string Text { get; }

        public double[] EmbeddingVector { get; set; }
    }
}