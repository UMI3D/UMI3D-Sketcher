using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace com.inetum.agent.knowledge
{
    public static class TextChunkingUtils
    {
        public const char CHUNK_SEPARATOR = '\n';

        // other chunk separator if first one is not found
        public const char SECONDARY_CHUNK_SEPARATOR = '|';

        /// <summary>
        /// As a simple approach just split the text into one chunk per page.
        /// </summary>
        /// <returns> IEnumerable<TextChunk> of non vectorized chunks </returns>
        public static IEnumerable<TextChunk> ToTextChunks(string text, int wordsPerChunk = -1, CancellationToken cancellationToken = default)
        {
            var result = new List<TextChunk>();

            if (text == null)
            {
                return result;
            }

            string[] chunks;
            bool useWordBasedChunkSplitting = wordsPerChunk > 0;
            if (useWordBasedChunkSplitting)
            {
                // split the text into chunks of wordsPerChunk words
                chunks = text
                    .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                    .Select((x, i) => new { Index = i, Value = x })
                    .GroupBy(x => x.Index / wordsPerChunk)
                    .Select(x => string.Join(" ", x.Select(y => y.Value)))
                    .ToArray();
            }
            else
            {
                string cleanedText = text.Replace("\r", "");

                // split the text into paragraphs
                chunks = cleanedText.Split(CHUNK_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);

                if (chunks.Length == 1) // no new line in document.
                    chunks = cleanedText.Split(SECONDARY_CHUNK_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
            }

            foreach (string chunk in chunks)
            {
                string chk = chunk.Replace(" ", "");

                if (chk.Length == 0)
                    continue;

                result.Add(new TextChunk { Text = chunk });
            }
            return result;
        }

        public static string CompileAllKnowledge(IEnumerable<IKnowledgePiece> knowledgeList)
        {
            if (knowledgeList != null)
            {
                int i = 0;
                string result = "";
                foreach (IKnowledgePiece chunk in knowledgeList)
                {
                    if (i > 0)
                        result += CHUNK_SEPARATOR;
                    result += chunk.Text;
                    i++;
                }
                return result;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}