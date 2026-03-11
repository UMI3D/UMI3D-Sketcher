using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using NUnit.Framework;
using UnityEngine;

namespace Graph.Controller
{
    public class Test_GraphController
    {
        private GraphController graphController;

        [SetUp]
        public void Init()
        {
            this.graphController = new GraphController();
        }

        [TearDown]
        public void Clear()
        {
            this.graphController.Delete();
            this.graphController = null;
        }

        [Test]
        public void CreateNode()
        {
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);

            Assert.AreEqual(1, this.graphController.Graph.Nodes.Count);
        }

        [Test]
        public void DeleteNode()
        {
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);

            Assert.AreEqual(1, this.graphController.Graph.Nodes.Count);

            this.graphController.DeleteNode(this.graphController.Graph.Nodes[0].Id);

            Assert.AreEqual(0, this.graphController.Graph.Nodes.Count);
        }

        [Test]
        public void CreateLink()
        {
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);

            GraphNode first = this.graphController.Graph.Nodes[0];
            GraphNode second = this.graphController.Graph.Nodes[1];

            this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);

            Assert.AreEqual(2, this.graphController.Graph.Nodes.Count);
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(1, first.Outputs[0].Links.Count);
            Assert.AreEqual(1, second.Inputs[0].Links.Count);

            this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id); //second.Inputs[0] allows only one entry

            Assert.AreEqual(2, this.graphController.Graph.Nodes.Count);
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(1, first.Outputs[0].Links.Count);
            Assert.AreEqual(1, second.Inputs[0].Links.Count);
        }

        [Test]
        public void DeleteLink()
        {
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);
            this.graphController.CreateNode("Intraverse.GraphEditor.Controller.Node.Logic.AndNode", Vector2.zero);

            GraphNode first = this.graphController.Graph.Nodes[0];
            GraphNode second = this.graphController.Graph.Nodes[1];

            this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);
            this.graphController.DeleteLink(this.graphController.Graph.Links[0].Id);

            Assert.AreEqual(0, this.graphController.Graph.Links.Count);
            Assert.AreEqual(0, first.Outputs[0].Links.Count);
            Assert.AreEqual(0, second.Inputs[0].Links.Count);
        }
    }
}

