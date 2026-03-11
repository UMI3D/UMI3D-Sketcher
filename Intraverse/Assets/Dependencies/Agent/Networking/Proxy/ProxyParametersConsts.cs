namespace com.inetum.agent.networking.proxy
{
    /// <summary>
    /// Contains constant values for proxy endpoints and obsolete proxy configuration properties.
    /// </summary>
    public static class ProxyParametersConsts
    {
        public const string PROXY_ENDPOINT_MUMBLE = "/MumbleProxy";

        public const string PROXY_ENDPOINT_LLM_COMPLETION = "/v2/GetCompletionWithToken";
        public const string PROXY_ENDPOINT_LLM_EMBEDDING = "/v2/CreateEmbedding";
        public const string PROXY_ENDPOINT_SPEECH_SERVICES = "/v2/GetSpeechServiceToken";
    }
}