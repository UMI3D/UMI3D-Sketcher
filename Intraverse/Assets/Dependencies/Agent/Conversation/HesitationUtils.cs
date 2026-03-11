using System;
using System.Linq;

namespace com.inetum.agent.conversation
{
    public static class HesitationUtils
    {
        public const int MIN_CHARACTERS_FOR_INTERRUPTION = 20;

        /// <summary>
        /// Merges two sentences as if there was an hesitation between them.
        /// </summary>
        /// <param name="sentence1">The first sentence to merge.</param>
        /// <param name="sentence2">The second sentence to merge.</param>
        /// <returns>The merged sentence as a single string.</returns>
        public static string MergeSentences(string sentence1, string sentence2)
        {
            if (sentence1 == null || sentence2 == null)
                throw new ArgumentNullException();

            // Check if either sentence is empty
            if (string.IsNullOrWhiteSpace(sentence1))
                return sentence2;

            if (string.IsNullOrWhiteSpace(sentence2))
                return sentence1;

            // Trim whitespace from both sentences
            string sentence1Prepared = sentence1.Trim();
            string sentence2Prepared = sentence2.Trim();

            // Remove ending punctuation from the first sentence if present
            char[] punctuationMarks = { '.', '!', '?' };
            sentence1Prepared = sentence1Prepared.TrimEnd(punctuationMarks);

            // Convert the first character of the second sentence to uppercase
            if (sentence2Prepared.Length > 1)
                sentence2Prepared = char.ToUpperInvariant(sentence2Prepared[0]) + sentence2Prepared[1..];
            else
                sentence2Prepared = sentence2Prepared.ToUpperInvariant();

            // Merge the sentences
            string mergedSentence = sentence1Prepared + "... " + sentence2Prepared;

            // Add a period at the end if the merged sentence doesn't end with punctuation
            if (!punctuationMarks.Contains(mergedSentence[^1]))
                mergedSentence += ".";

            return mergedSentence;
        }
    }
}