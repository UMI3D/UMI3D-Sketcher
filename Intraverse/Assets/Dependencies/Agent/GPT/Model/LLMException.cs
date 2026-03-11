using System;

namespace com.inetum.agent.gpt
{
    public class LLMException : Exception
    {
        public LLMException()
        {
        }

        public LLMException(string message) : base(message)
        {
        }

        public LLMException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Exception thrown when GenAI service cannot generate du to content management policies.
    /// </summary>
    public class ContentPolicyException : LLMException
    {
    }

    /// <summary>
    /// Exception thrown when GenAI service cannot generate due to an unavailable service.
    /// </summary>
    public class UnavailableServiceException : LLMException
    {
    }
}