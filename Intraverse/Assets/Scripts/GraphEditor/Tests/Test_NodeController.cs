#if UNITY_REFERENCES
using Intraverse.Common.Logging;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Moq;
using NUnit.Framework;
using System;
using UnityEngine;

namespace Controller
{
    /// <summary>
    /// And Node used to test the controller, it's not full test for the And Node.
    /// </summary>
    public class Test_NodeController
    {
        private INodeController nodeController;
        private GraphController graphController;
        private Mock<IGenericLogger> loggerMock;
        private Mock<IServiceProvider> serviceProviderMock;

        [SetUp]
        public void Init()
        {
            this.loggerMock = new Mock<IGenericLogger>();
            this.serviceProviderMock = new Mock<IServiceProvider>();
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            this.graphController = new GraphController(Intraverse.GraphEditor.Common.Model.Graph.DEFAULT_GRAPH_TYPE, controller, controller, this.loggerMock.Object);

            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);
            this.nodeController = this.graphController.GetNodeController(1);
        }

        [TearDown]
        public void Clear()
        {
            this.nodeController = null;
            this.graphController.Delete();
            this.graphController = null;
        }

        [Test]
        public void UpdateInput()
        {
            this.nodeController.Node.Inputs[0].OnTrigger(this.nodeController.Node.Inputs[0], "Strawberry");
            this.nodeController.Node.Inputs[1].OnTrigger(this.nodeController.Node.Inputs[1], "PineApple");

            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            this.nodeController.Node.Inputs[0].OnTrigger(this.nodeController.Node.Inputs[0], true);
            this.nodeController.Node.Inputs[1].OnTrigger(this.nodeController.Node.Inputs[1], false);

            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            this.nodeController.Node.Inputs[1].OnTrigger(this.nodeController.Node.Inputs[1], true);

            Assert.AreEqual(true, this.nodeController.Node.Outputs[0].Value);
        }

        [Test]
        public void UpdateInputSeveralNodes()
        {
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);

            INodeController first = this.graphController.GetNodeController(5), second = this.graphController.GetNodeController(9);

            this.graphController.CreateLink(first.Outputs[0].Id, this.nodeController.Inputs[0].Id);
            this.graphController.CreateLink(second.Outputs[0].Id, this.nodeController.Inputs[1].Id);

            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            first.Inputs[0].OnTrigger(first.Node.Inputs[0], true);
            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            first.Inputs[1].OnTrigger(first.Node.Inputs[1], true);
            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            second.Inputs[0].OnTrigger(second.Node.Inputs[0], true);
            Assert.AreEqual(false, this.nodeController.Node.Outputs[0].Value);

            second.Inputs[1].OnTrigger(second.Node.Inputs[1], true);
            Assert.AreEqual(true, this.nodeController.Node.Outputs[0].Value);
        }
    }
}
#endif