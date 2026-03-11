using com.inetum.agent;
using com.inetum.agent.conversation;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using System;
using System.Collections.Generic;

namespace AI.Agent
{
    public class AbstractAgentNodeTester : AbstractNodeTester
    {
        protected Mock<IAgent> agentMock;
        protected Mock<IConversationParticipant> participantMock;
        protected com.inetum.agent.persona.Persona persona;

        public override void SetUp()
        {
            base.SetUp();

            this.agentMock = new();
            this.persona = new();
            this.agentMock.Setup(a => a.Persona).Returns(this.persona);
            this.graphControllerMock.Setup(g => g.Context).Returns(true);

            this.participantMock = new();
        }

        protected class MockServiceProvider : IServiceProvider
        {
            private Dictionary<Type, object> services = new();

            public object GetService(Type serviceType)
            {
                if (this.services.TryGetValue(serviceType, out object service))
                {
                    return service;
                }

                return null;
            }
            public void RegisterService<T>(T service)
            {
                this.services[typeof(T)] = service;
            }
        }
    }
}
