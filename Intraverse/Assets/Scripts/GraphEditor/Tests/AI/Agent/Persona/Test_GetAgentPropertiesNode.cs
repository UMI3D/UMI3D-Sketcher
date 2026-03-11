using com.inetum.agent;
using Intraverse.GraphEditor.AI.Agent;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;

namespace AI.Agent
{
    [TestOf(typeof(GetAgentPropertiesNode))]
    public class Test_GetAgentPropertiesNode : AbstractAgentNodeTester
    {
        [Test]
        public void GetProperties_ValidAgent()
        {
            // GIVEN
            this.persona.Description = "Description";
            this.persona.Situation = "Situation";
            this.persona.Behaviour = "Behavior";
            this.agentMock.Setup(a => a.PostPromptInstruction).Returns("PostPrompt");
            GetAgentPropertiesNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.agentMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Description", node.Outputs[1].Value);
            Assert.AreEqual("Situation", node.Outputs[2].Value);
            Assert.AreEqual("Behavior", node.Outputs[3].Value);
            Assert.AreEqual("PostPrompt", node.Outputs[4].Value);
            AgentPersona p = node.Outputs[5].Value as AgentPersona;
            Assert.IsNotNull(p);
            Assert.AreEqual("Description", p.description);
            Assert.AreEqual("Situation", p.situation);
            Assert.AreEqual("Behavior", p.behavior);
        }

        [Test]
        public void GetProperties_AgentFromServiceProvider()
        {
            // GIVEN
            this.persona.Description = "Description";
            this.persona.Situation = "Situation";
            this.persona.Behaviour = "Behavior";
            this.agentMock.Setup(a => a.PostPromptInstruction).Returns("PostPrompt");
            this.serviceProviderMock.Setup(sp => sp.GetService(typeof(IAgent))).Returns(this.agentMock.Object);
            GetAgentPropertiesNode node = new(this.graphControllerMock.Object);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Description", node.Outputs[1].Value);
            Assert.AreEqual("Situation", node.Outputs[2].Value);
            Assert.AreEqual("Behavior", node.Outputs[3].Value);
            Assert.AreEqual("PostPrompt", node.Outputs[4].Value);
            AgentPersona p = node.Outputs[5].Value as AgentPersona;
            Assert.IsNotNull(p);
            Assert.AreEqual("Description", p.description);
            Assert.AreEqual("Situation", p.situation);
            Assert.AreEqual("Behavior", p.behavior);
        }

        [Test]
        public void GetProperties_NullAgent()
        {
            // GIVEN
            this.persona.Description = "Description";
            this.persona.Situation = "Situation";
            this.persona.Behaviour = "Behavior";
            this.agentMock.Setup(a => a.PostPromptInstruction).Returns("PostPrompt");
            GetAgentPropertiesNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            TestDelegate action = () => node.Inputs[0].Trigger(null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(trigger);
        }
    }
}
