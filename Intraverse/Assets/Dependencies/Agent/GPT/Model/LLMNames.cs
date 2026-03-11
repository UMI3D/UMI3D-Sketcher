using System;

namespace com.inetum.agent.gpt
{
    public static class LLMNames
    {
        public const string LLM_MODEL_NAME = "LLM Model";

        public const string LLM_MODEL_TOOLTIP = "Suggests a LLM model, will be used if the model is correctly setup on your portal.";

        public const string DEFAULT_LLM_MODEL = "Gpt_3_5";

        public const string GPT_3_5_NAME = "GPT 3.5";
        public const string GPT_4_o_NAME = "GPT 4o";
        public const string MISTRAL_NAME = "Mistral";
        public const string LLAMA_NAME = "Llama";

        [Obsolete]
        public enum LLM_Model
        {
            Gpt_3_5, Gpt_4o, Lliama, Mistral
        }
    }
}