using Intraverse.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Interface;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Controller
{
    [TestOf(typeof(GraphController))]
    public class Test_GraphController : AbstractGraphTester
    {
        #region Setup

        private GraphController graphController;
        private Mock<IInternalGraphEditorController> editorControllerMock;
        private Mock<IServiceProvider> serviceProviderMock;
        private INodeBuilder nodeBuilder;

        private class TestNode : AbstractNodeController
        {
            public bool HasBeenDeleted { get; private set; }
            public TestNode(IGraphController controller) : base(controller)
            {
            }

            protected override void DefineInputsAndOutputs()
            {
                this.InternalInputs = new()
                {
                    CreateValueInAnchor("", typeof(string)).Build()
                };
                this.InternalOutputs = new()
                {
                     CreateValueOutAnchor("", typeof(string)).Build()
                };
            }

            public override void OnDelete() => this.HasBeenDeleted = true;
        }

        [SetUp]
        public void Init()
        {
            this.editorControllerMock = new();
            this.serviceProviderMock = new();
            this.nodeBuilder = new GraphEditorController(this.loggerMock.Object, this.serviceProviderMock.Object);
            this.graphController = new GraphController(
                Graph.DEFAULT_GRAPH_TYPE,
                this.editorControllerMock.Object,
                this.nodeBuilder,
                this.loggerMock.Object
                );
        }

        [TearDown]
        public void Clear()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = false;
            this.graphController.Delete();
            this.graphController = null;
        }

        #endregion

        #region Context

        [Test]
        public void Context_SetNewValue()
        {
            // GIVEN
            bool trigger = false;
            object newContext = null;
            this.graphController.OnContextChanged += (o) =>
            {
                newContext = o;
                trigger = true;
            };

            // WHEN
            this.graphController.Context = "Test";

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual("Test", newContext);
            Assert.IsTrue(this.graphController.Graph.IsInstance);
        }

        [Test]
        public void Context_SetSameValue()
        {
            // GIVEN
            this.graphController.Context = "Test";
            bool trigger = false;
            this.graphController.OnContextChanged += (o) => trigger = true;

            // WHEN
            this.graphController.Context = "Test";

            // THEN
            Assert.IsFalse(trigger);
        }

        #endregion

        #region Create Node

        /// <summary>
        /// GIVEN : a valid controller and a valid node type
        /// 
        /// WHEN : creates a new node
        /// 
        /// THEN : the node is correctly created, registered and an event is raised
        /// </summary>
        [Test]
        public void CreateNode_Valid()
        {
            // GIVEN
            bool created = false;
            this.graphController.OnNodeCreated += (n) => created = true;

            //WHEN
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);

            // THEN
            Assert.AreEqual(1, this.graphController.Graph.Nodes.Count);
            Assert.IsTrue(created);
            Assert.NotNull(node);
            Assert.AreEqual(typeof(TestNode).AssemblyQualifiedName, node.Type);
            Assert.AreNotEqual(0, node.Inputs);
            Assert.IsNotNull(this.graphController.GetNodeController(node.Id));
            Assert.AreEqual(node, this.graphController.GetNodeController(node.Id).Node);
        }

        /// <summary>
        /// GIVEN : a valid controller and a not valid node type
        /// 
        /// WHEN : creates a new node
        /// 
        /// THEN : the node is not created and the creation event is not raised
        /// </summary>
        [Test]
        public void CreateNode_NonValidType()
        {
            // GIVEN
            bool created = false;
            this.graphController.OnNodeCreated += (n) => created = true;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;

            //WHEN
            GraphNode node = this.graphController.CreateNode("", Vector2.zero);

            // THEN
            Assert.AreEqual(0, this.graphController.Graph.Nodes.Count);
            Assert.IsFalse(created);
            Assert.IsNull(node);
            this.loggerMock.Verify(logger => logger.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        #endregion

        #region DeleteNode

        /// <summary>
        /// GIVEN : a valid controller with a node
        /// 
        /// WHEN : deletes the node
        /// 
        /// THEN : the node is deleted, unregistered, its links are deleted and the delete event not raised
        /// </summary>
        [Test]
        public void DeleteNode()
        {
            // GIVEN
            bool deleted = false;
            this.graphController.OnNodeCreated += (n) => deleted = true;
            int linksDeleted = 0;
            this.graphController.OnLinkCreated += (_) => linksDeleted++;
            GraphNode created = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            TestNode node = this.graphController.GetNodeController(created.Id) as TestNode;
            GraphNode secondNode = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphLink link1 = this.graphController.CreateLink(created.Outputs[0].Id, secondNode.Inputs[0].Id);
            GraphLink link2 = this.graphController.CreateLink(secondNode.Outputs[0].Id, created.Inputs[0].Id);

            // WHEN
            (GraphNode[] nodes, GraphLink[] links) = this.graphController.DeleteNode(created.Id);

            // THEN
            Assert.AreEqual(1, this.graphController.Graph.Nodes.Count);
            Assert.AreEqual(0, this.graphController.Graph.Links.Count);
            Assert.IsTrue(deleted);
            Assert.AreEqual(2, linksDeleted);
            Assert.IsNotNull(nodes);
            Assert.AreEqual(1, nodes.Length);
            Assert.AreEqual(created, nodes[0]);
            Assert.IsNotNull(links);
            Assert.AreEqual(2, links.Length);
            Assert.IsTrue(node.HasBeenDeleted);
        }

        /// <summary>
        /// GIVEN : a valid controller
        /// 
        /// WHEN : deletes a node which do not exist
        /// 
        /// THEN : the delete event is not raised and a log error is displayed
        /// </summary>
        [Test]
        public void DeleteNode_NonExistingNode()
        {
            // GIVEN
            bool deleted = false;
            this.graphController.OnNodeCreated += (n) => deleted = true;

            // WHEN
            (GraphNode[] nodes, GraphLink[] links) = this.graphController.DeleteNode(99);

            // THEN
            Assert.AreEqual(0, this.graphController.Graph.Nodes.Count);
            Assert.IsFalse(deleted);
            Assert.IsNull(nodes);
            Assert.IsNull(links);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        #endregion

        #region CreateLink

        /// <summary>
        /// GIVEN : a valid controller and two nodes
        /// 
        /// WHEN : creates one link between the two nodes
        /// 
        /// THEN : one link have been created, registered and the link creation event has been raised.
        /// </summary>
        [Test]
        public void CreateLink_Valid()
        {
            // GIVEN
            int created = 0;
            this.graphController.OnLinkCreated += (l) => created++;

            GraphNode first = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode second = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphAnchor from = first.Outputs[0], to = second.Inputs[0];
            bool dataSet = false;
            second.Inputs[0].OnTrigger = (_, _) => dataSet = true;
            bool anchor1LinkCreated = false, anchor2LinkCreated = false;
            from.OnLinkCreated += (_, _) => anchor1LinkCreated = true;
            to.OnLinkCreated += (_, _) => anchor2LinkCreated = true;

            // WHEN
            GraphLink link = this.graphController.CreateLink(from.Id, to.Id);

            // THEN
            Assert.IsNotNull(link);
            Assert.AreEqual(first.Outputs[0].Id, link.From);
            Assert.AreEqual(second.Inputs[0].Id, link.To);
            Assert.AreNotEqual(0, link.Id);
            Assert.IsTrue(from.Observers.Contains(to));

            Assert.AreEqual(1, from.Links.Count);
            Assert.AreEqual(1, to.Links.Count);
            Assert.AreEqual(link, this.graphController.Entities.GetEntity<GraphLink>(link.Id));
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(link, this.graphController.Graph.Links[0]);

            Assert.AreEqual(1, created);
            Assert.IsTrue(dataSet);
            Assert.IsTrue(anchor1LinkCreated);
            Assert.IsTrue(anchor2LinkCreated);
        }

        /// <summary>
        /// GIVEN : a valid controller and two nodes
        /// 
        /// WHEN : creates one link between the two nodes but use from as to and to as from.
        /// 
        /// THEN : one link have been created, registered and the link creation event has been raised.
        /// </summary>
        [Test]
        public void CreateLink_Valid_Invert_In_Out()
        {
            // GIVEN
            int created = 0;
            this.graphController.OnLinkCreated += (l) => created++;

            GraphNode first = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode second = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphAnchor from = first.Outputs[0], to = second.Inputs[0];
            bool dataSet = false;
            second.Inputs[0].OnTrigger = (_, _) => dataSet = true;
            bool anchor1LinkCreated = false, anchor2LinkCreated = false;
            from.OnLinkCreated += (_, _) => anchor1LinkCreated = true;
            to.OnLinkCreated += (_, _) => anchor2LinkCreated = true;

            // WHEN
            GraphLink link = this.graphController.CreateLink(to.Id, from.Id);

            // THEN
            Assert.IsNotNull(link);
            Assert.AreEqual(first.Outputs[0].Id, link.From);
            Assert.AreEqual(second.Inputs[0].Id, link.To);
            Assert.AreNotEqual(0, link.Id);
            Assert.IsTrue(from.Observers.Contains(to));

            Assert.AreEqual(1, from.Links.Count);
            Assert.AreEqual(1, to.Links.Count);
            Assert.AreEqual(link, this.graphController.Entities.GetEntity<GraphLink>(link.Id));
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(link, this.graphController.Graph.Links[0]);

            Assert.AreEqual(1, created);
            Assert.IsTrue(dataSet);
            Assert.IsTrue(anchor1LinkCreated);
            Assert.IsTrue(anchor2LinkCreated);
        }

        /// <summary>
        /// GIVEN : a valid controller and two nodes linked
        /// 
        /// WHEN : creates a new link with the "to" anchor which doesn't accept multiple links but the "from" does.
        /// 
        /// THEN : the new link is created and the first one is deleted as the to anchor (input) can only have one link.
        /// </summary>
        [Test]
        public void CreateLink_Valid_AlreadyExistingLinkInput()
        {
            // GIVEN
            int created = 0, deleted = 0;
            this.graphController.OnLinkCreated += (l) => created++;
            this.graphController.OnLinkDeleted += (l) => deleted++;

            GraphNode first = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode second = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphLink link1 = this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);

            // WHEN
            GraphLink link2 = this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);

            // THEN
            Assert.IsNotNull(link2);
            Assert.AreEqual(1, first.Outputs[0].Links.Count);
            Assert.AreEqual(1, second.Inputs[0].Links.Count);
            Assert.AreEqual(link2, this.graphController.Entities.GetEntity<GraphLink>(link1.Id));
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(link2, this.graphController.Graph.Links[0]);

            Assert.AreEqual(2, created);
            Assert.AreEqual(1, deleted);
        }

        /// <summary>
        /// GIVEN : a valid controller and two nodes linked
        /// 
        /// WHEN : creates a new link with the "from" anchor which doesn't accept multiple links but the "to" does.
        /// 
        /// THEN : the new link is created and the first one is deleted as the to anchor (output) can only have one link.
        /// </summary>
        [Test]
        public void CreateLink_Valid_AlreadyExistingLinkOutput()
        {
            // GIVEN
            int created = 0, deleted = 0;
            this.graphController.OnLinkCreated += (l) => created++;
            this.graphController.OnLinkDeleted += (l) => deleted++;

            GraphNode first = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            first.Outputs[0].MultipleLink = false;
            GraphNode second = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            second.Inputs[0].MultipleLink = true;
            GraphLink link1 = this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);

            // WHEN
            GraphLink link2 = this.graphController.CreateLink(first.Outputs[0].Id, second.Inputs[0].Id);

            // THEN
            Assert.IsNotNull(link2);
            Assert.AreEqual(1, first.Outputs[0].Links.Count);
            Assert.AreEqual(1, second.Inputs[0].Links.Count);
            Assert.AreEqual(link2, this.graphController.Entities.GetEntity<GraphLink>(link1.Id));
            Assert.AreEqual(1, this.graphController.Graph.Links.Count);
            Assert.AreEqual(link2, this.graphController.Graph.Links[0]);

            Assert.AreEqual(2, created);
            Assert.AreEqual(1, deleted);
        }

        /// <summary>
        /// GIVEN : a valid controller
        /// 
        /// WHEN : creates a link from a null anchor
        /// 
        /// THEN : nothing is created and an error is raised
        /// </summary>
        [Test]
        public void CreateLink_NullFrom()
        {
            // GIVEN
            int created = 0;
            this.graphController.OnLinkCreated += (l) => created++;
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);

            // WHEN
            GraphLink link = this.graphController.CreateLink(99, node.Inputs[0].Id);

            // THEN
            Assert.IsNull(link);
            Assert.AreEqual(0, node.Inputs[0].Links.Count);
            Assert.AreEqual(0, this.graphController.Graph.Links.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));

            Assert.AreEqual(0, created);
        }

        /// <summary>
        /// GIVEN : a valid controller
        /// 
        /// WHEN : creates a link to a null anchor
        /// 
        /// THEN : nothing is created and an error is raised
        /// </summary>
        [Test]
        public void CreateLink_NullTo()
        {
            // GIVEN
            int created = 0;
            this.graphController.OnLinkCreated += (l) => created++;
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);

            // WHEN
            GraphLink link = this.graphController.CreateLink(node.Outputs[0].Id, 99);

            // THEN
            Assert.IsNull(link);
            Assert.AreEqual(0, node.Outputs[0].Links.Count);
            Assert.AreEqual(0, this.graphController.Graph.Links.Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));

            Assert.AreEqual(0, created);
        }

        #endregion

        #region DeleteLink

        /// <summary>
        /// GIVEN : a valid controller, two nodes linked
        /// 
        /// WHEN : deletes the link
        /// 
        /// THEN : the link is deleted, unregistered and the delete event is raised
        /// </summary>
        [Test]
        public void DeleteLink_Valid()
        {
            // GIVEN
            bool deleted = false;
            this.graphController.OnLinkDeleted += (l) => deleted = true;
            GraphNode first = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode second = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphAnchor from = first.Outputs[0], to = second.Inputs[0];
            GraphLink link = this.graphController.CreateLink(from.Id, to.Id);
            bool dataSet = false;
            to.OnTrigger = (_, _) => dataSet = true;
            bool anchor1LinkDeleted = false, anchor2LinkDeleted = false;
            from.OnLinkDeleted += (_) => anchor1LinkDeleted = true;
            to.OnLinkDeleted += (_) => anchor2LinkDeleted = true;

            // WHEN
            GraphLink deletedLink = this.graphController.DeleteLink(link.Id);

            // THEN
            Assert.IsNotNull(deletedLink);
            Assert.AreEqual(0, this.graphController.Graph.Links.Count);
            Assert.AreEqual(0, from.Links.Count);
            Assert.AreEqual(0, from.Observers.Count);
            Assert.AreEqual(0, to.Links.Count);
            Assert.IsNull(this.graphController.Entities.GetEntity(link.Id));

            Assert.IsTrue(deleted);
            Assert.IsTrue(dataSet);
            Assert.IsTrue(anchor1LinkDeleted);
            Assert.IsTrue(anchor2LinkDeleted);
        }

        /// <summary>
        /// GIVEN : a valid controller
        /// 
        /// WHEN : deletes a non existing link
        /// 
        /// THEN : the delete event is not raised and a log error is displayed
        /// </summary>
        [Test]
        public void DeleteLink_NonExisting()
        {
            // GIVEN
            bool deleted = false;
            this.graphController.OnLinkDeleted += (l) => deleted = true;

            // WHEN
            GraphLink deletedLink = this.graphController.DeleteLink(00);

            // THEN
            Assert.IsNull(deletedLink);
            Assert.AreEqual(0, this.graphController.Entities.GetEntities().Count());
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
            Assert.IsFalse(deleted);
        }

        #endregion

        #region SetLink

        [Test]
        public void SetLink_Valid_NewData()
        {
            // GIVEN
            GraphNode node1 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node2 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphLink link = this.graphController.CreateLink(node1.Outputs[0].Id, node2.Inputs[0].Id);

            // WHEN
            GraphLink newData = new(link) { Id = link.Id };
            link.IsDisplayedAsLine = true;
            GraphLink modified = this.graphController.SetLink(newData);

            // THEN
            Assert.IsNotNull(modified);
            Assert.IsTrue(newData.ContentEquals(modified));
        }

        [Test]
        public void SetLink_NonValid_NonExistingLink()
        {
            // WHEN
            GraphLink modified = this.graphController.SetLink(new GraphLink() { Id = 99 });

            // THEN
            Assert.IsNull(modified);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        [Test]
        public void SetLink_NonValid_NullLink()
        {
            // WHEN
            GraphLink modified = this.graphController.SetLink(null);

            // THEN
            Assert.IsNull(modified);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }

        #endregion

        #region SetNodeInputValue

        [Test]
        public void SetNodeInputValue_Valid_NewData()
        {
            // GIVEN
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphAnchor anchor = node.Inputs[0];
            bool trigger = false;
            object newDataSet = null;
            anchor.OnTrigger = (a, o) => { trigger = true; newDataSet = o; a.Value = o; };
            string newValue = "Test";
            bool controllerEvent = false;
            this.graphController.OnNodeInputSet += (n, a) => { controllerEvent = true; Assert.AreEqual(node, n); Assert.AreEqual(anchor, a); };

            // WHEN
            (string oldData, string newData) = this.graphController.SetNodeInputValue(node.Id, anchor.Id, newValue);

            // THEN
            Assert.IsEmpty(oldData);
            Assert.AreEqual(newValue, newData);
            Assert.IsTrue(trigger);
            Assert.AreEqual(newValue, newDataSet);
            Assert.IsTrue(controllerEvent);
        }

        [Test]
        public void SetNodeInputValue_Valid_SameData()
        {
            // GIVEN
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphAnchor anchor = node.Inputs[0];
            string newValue = "Test";
            this.graphController.SetNodeInputValue(node.Id, anchor.Id, newValue);
            bool trigger = false;
            anchor.OnTrigger = (a, o) => { trigger = true; a.Value = o; };
            bool controllerEvent = false;
            this.graphController.OnNodeInputSet += (n, a) => { controllerEvent = true; Assert.AreEqual(node, n); Assert.AreEqual(anchor, a); };

            // WHEN
            (string oldData, string newData) = this.graphController.SetNodeInputValue(node.Id, anchor.Id, newValue);

            // THEN
            Assert.IsEmpty(oldData);
            Assert.IsEmpty(newData);
            Assert.IsFalse(trigger);
            Assert.IsFalse(controllerEvent);
        }

        [Test]
        public void SetNodeInputValue_NonExistingAnchor()
        {
            // GIVEN
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            string newValue = "Test";
            bool controllerEvent = false;
            this.graphController.OnNodeInputSet += (n, a) => { controllerEvent = true; };

            // WHEN
            (string oldData, string newData) = this.graphController.SetNodeInputValue(node.Id, 99, newValue);

            // THEN
            Assert.IsEmpty(oldData);
            Assert.IsEmpty(newData);
            Assert.IsFalse(controllerEvent);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        [Test]
        public void SetNodeInputValue_NonExistingNode()
        {
            // GIVEN
            string newValue = "Test";
            bool controllerEvent = false;
            this.graphController.OnNodeInputSet += (n, a) => { controllerEvent = true; };

            // WHEN
            (string oldData, string newData) = this.graphController.SetNodeInputValue(99, 99, newValue);

            // THEN
            Assert.IsEmpty(oldData);
            Assert.IsEmpty(newData);
            Assert.IsFalse(controllerEvent);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        #endregion

        #region MoveNodes

        [Test]
        public void MoveNodes_Valid_NewData()
        {
            // GIVEN
            int nbNodes = 3;
            List<(ulong, Vector2)> newData = new();
            List<GraphNode> nodes = new();
            Vector2 newPosition = Vector2.one;

            for (int i = 0; i < nbNodes; i++)
            {
                GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
                newData.Add((node.Id, newPosition));
                nodes.Add(node);
            }

            // WHEN
            List<(ulong nodeId, Vector2 oldPos, Vector2 newPos)> result = this.graphController.MoveNodes(newData);

            Assert.AreEqual(nbNodes, result.Count);
            for (int i = 0; i < nbNodes; i++)
            {
                Assert.AreEqual(nodes[i].Id, result[i].nodeId);
                Assert.AreEqual(Vector2.zero, result[i].oldPos);
                Assert.AreEqual(newPosition, result[i].newPos);
                Assert.AreEqual(newPosition, (Vector2)nodes[i].Position);
            }
        }

        [Test]
        public void MoveNodes_Valid_SameData()
        {
            // GIVEN
            int nbNodes = 3;
            List<(ulong, Vector2)> newData = new();
            List<GraphNode> nodes = new();
            Vector2 newPosition = Vector2.zero;

            for (int i = 0; i < nbNodes; i++)
            {
                GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
                newData.Add((node.Id, newPosition));
                nodes.Add(node);
            }

            // WHEN
            List<(ulong nodeId, Vector2 oldPos, Vector2 newPos)> result = this.graphController.MoveNodes(newData);

            Assert.AreEqual(0, result.Count);
            for (int i = 0; i < nbNodes; i++)
            {
                Assert.AreEqual(Vector2.zero, (Vector2)nodes[i].Position);
            }
        }

        [Test]
        public void MoveNodes_NonExistingNodes()
        {
            // GIVEN
            GraphNode node = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            Vector2 newPosition = Vector2.one;
            List<(ulong, Vector2)> newData = new()
            {
                (99, newPosition),
                (node.Id, newPosition)
            };

            // WHEN
            List<(ulong nodeId, Vector2 oldPos, Vector2 newPos)> result = this.graphController.MoveNodes(newData);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(newPosition, (Vector2)node.Position);
            Assert.AreEqual(newPosition, result[0].newPos);
            Assert.AreEqual(Vector2.zero, result[0].oldPos);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()));
        }

        #endregion

        #region SaveAndLoad

        [Test]
        public void SaveAndLoad_Valid()
        {
            GraphNode node1 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node2 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node3 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            this.graphController.CreateLink(node1.Outputs[0].Id, node2.Inputs[0].Id);
            this.graphController.CreateLink(node2.Outputs[0].Id, node3.Inputs[0].Id);
            this.graphController.CreateLink(node3.Outputs[0].Id, node1.Inputs[0].Id);
            GraphVariable input = new()
            {
                Name = "Input",
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Input
            };
            input.Id = this.graphController.Entities.Register(input);
            this.graphController.Graph.Variables.Add(input);
            GraphVariable output = new()
            {
                Name = "Output",
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Output
            };
            output.Id = this.graphController.Entities.Register(output);
            this.graphController.Graph.Variables.Add(output);

            // SAVE
            Graph save = this.graphController.Graph;

            // LOAD
            GraphController newController = new(save, this.graphController.Controller, this.graphController.NodeBuilder, this.graphController.Logger);
            newController.Load();
            newController.CheckAfterLoad();

            // THEN
            Assert.AreEqual(this.graphController.Entities.GetEntities().Count(), newController.Entities.GetEntities().Count());
            Assert.AreEqual(save.Nodes.Count, newController.Graph.Nodes.Count);
            for (int i = 0; i < save.Nodes.Count; i++)
            {
                Assert.IsTrue(save.Nodes[i].ContentEquals(newController.Graph.Nodes[i]));
            }

            Assert.AreEqual(save.Variables.Count, newController.Graph.Variables.Count);
            for (int i = 0; i < save.Variables.Count; i++)
            {
                Assert.IsTrue(save.Variables[i].ContentEquals(newController.Graph.Variables[i]));
            }

            Assert.AreEqual(save.Links.Count, newController.Graph.Links.Count);
            for (int i = 0; i < save.Links.Count; i++)
            {
                Assert.IsTrue(save.Links[i].ContentEquals(newController.Graph.Links[i]));
            }
        }

        [Test]
        public void SaveAndLoad_NotValid_NotExistingNodeTypeError()
        {
            // GIVEN
            Graph save = new()
            {
                Nodes = new List<GraphNode>()
                {
                    new()
                    {
                        Id = 1,
                        Type = "NodeThatDoNotExist",
                        Inputs = new List<GraphAnchor>()
                        {
                            new()
                            {
                                Id = 2
                            }
                        }, Outputs = new List<GraphAnchor>()
                        {
                            new()
                            {
                                Id = 3
                            }
                        }
                    }
                },
                Links = new List<GraphLink>()
                {
                    new ()
                    {
                        Id = 4,
                        From = 3,
                        To = 99,
                    },
                    new ()
                    {
                        Id = 5,
                        From = 99,
                        To = 2
                    }
                }
            };

            GraphController controller = new(save, this.graphController.Controller, this.graphController.NodeBuilder, this.loggerMock.Object);

            // WHEN
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            controller.Load();

            // THEN
            int nbMessages = 2;
            int nbErrors =
                1 // Header
                + 1 // node error
                + 1 // link 1 error
                + 1 // link 2 error
                + 1; // end of message

            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.AtLeast(nbMessages));
            this.loggerMock.Verify(l => l.LogError(It.Is<string>(str => str.Count(c => c.Equals('\n')) + 1 >= nbErrors),
                It.IsAny<bool>()), Times.Once);

            Assert.AreEqual(0, controller.Graph.Nodes.Count);
            Assert.AreEqual(0, controller.Graph.Links.Count);
            Assert.AreEqual(0, controller.Graph.Variables.Count);
            Assert.AreEqual(0, controller.Entities.GetEntities().Count());
        }

        [Test]
        public void SaveAndLoad_Valid_CheckAfterLoad()
        {
            // GIVEN
            Graph save = new()
            {
                Nodes = new List<GraphNode>()
                {
                    new()
                    {
                        Id = 1,
                        Type = typeof(TestNode).AssemblyQualifiedName,
                        Inputs = new List<GraphAnchor>()
                        {
                            new()
                            {
                                Id = 2
                            }
                        }, Outputs = new List<GraphAnchor>()
                        {
                            new()
                            {
                                Id = 3
                            }
                        }
                    }
                }
            };

            GraphController controller = new(save, this.graphController.Controller, this.graphController.NodeBuilder, this.loggerMock.Object);
            controller.Load();
            controller.Graph.Nodes[0].Inputs[0].Id = 0;
            controller.Graph.Nodes[0].Inputs[0].NodeId = 0;
            controller.Graph.Nodes[0].Outputs[0].Id = 0;
            controller.Graph.Nodes[0].Outputs[0].NodeId = 0;

            // WHEN
            controller.CheckAfterLoad();

            // THEN
            Assert.AreNotEqual(0, controller.Graph.Nodes[0].Inputs[0].Id);
            Assert.AreEqual(1, controller.Graph.Nodes[0].Inputs[0].NodeId);
            Assert.AreNotEqual(0, controller.Graph.Nodes[0].Outputs[0].Id);
            Assert.AreEqual(1, controller.Graph.Nodes[0].Outputs[0].NodeId);
        }

        [Test]
        public void ReplaceGraph_Valid()
        {
            GraphNode node1 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node2 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node3 = this.graphController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            this.graphController.CreateLink(node1.Outputs[0].Id, node2.Inputs[0].Id);
            this.graphController.CreateLink(node2.Outputs[0].Id, node3.Inputs[0].Id);
            this.graphController.CreateLink(node3.Outputs[0].Id, node1.Inputs[0].Id);
            GraphVariable input = new()
            {
                Name = "Input",
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Input
            };
            input.Id = this.graphController.Entities.Register(input);
            this.graphController.Graph.Variables.Add(input);
            GraphVariable output = new()
            {
                Name = "Output",
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Output
            };
            output.Id = this.graphController.Entities.Register(output);
            this.graphController.Graph.Variables.Add(output);

            // Save
            Graph save = this.graphController.Graph;

            // Create another graph
            GraphController otherController = new(
                Graph.DEFAULT_GRAPH_TYPE,
                new GraphEditorController(this.loggerMock.Object, this.serviceProviderMock.Object),
                new GraphEditorController(this.loggerMock.Object, this.serviceProviderMock.Object),
                this.loggerMock.Object);
            GraphNode node11 = otherController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            GraphNode node12 = otherController.CreateNode(typeof(TestNode).AssemblyQualifiedName, Vector2.zero);
            otherController.CreateLink(node11.Outputs[0].Id, node12.Inputs[0].Id);
            otherController.CreateLink(node12.Outputs[0].Id, node11.Inputs[0].Id);
            GraphVariable input1 = new()
            {
                Name = "Input",
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Input
            };
            input1.Id = otherController.Entities.Register(input);
            otherController.Graph.Variables.Add(input1);

            // Replace otherController graph with graphController graph
            otherController.ReplaceGraph(save);

            // THEN
            Assert.AreEqual(this.graphController.Entities.GetEntities().Count(), otherController.Entities.GetEntities().Count());
            Assert.AreEqual(save.Nodes.Count, otherController.Graph.Nodes.Count);
            for (int i = 0; i < save.Nodes.Count; i++)
            {
                Assert.IsTrue(save.Nodes[i].ContentEquals(otherController.Graph.Nodes[i]));
            }

            Assert.AreEqual(save.Variables.Count, otherController.Graph.Variables.Count);
            for (int i = 0; i < save.Variables.Count; i++)
            {
                Assert.IsTrue(save.Variables[i].ContentEquals(otherController.Graph.Variables[i]));
            }

            Assert.AreEqual(save.Links.Count, otherController.Graph.Links.Count);
            for (int i = 0; i < save.Links.Count; i++)
            {
                Assert.IsTrue(save.Links[i].ContentEquals(otherController.Graph.Links[i]));
            }
        }

        #endregion

        #region NotifyUpdate

        [Test]
        public void NotifyUpdateEvent()
        {
            // GIVEN
            bool trigger = false;
            this.graphController.OnUpdate += () => trigger = true;

            // WHEN
            this.graphController.NotifyUpdateEvent();

            // THEN
            Assert.IsTrue(trigger);
        }

        #endregion

        #region GetGraphDependencies

        /// <summary>
        /// A graph with two subgraphes of type A and B.
        /// Graph A depends on graph C.
        /// </summary>
        [Test]
        public void GetGraphDependencies()
        {
            // GIVEN
            ulong graphIdA = 10, graphIdB = 20, graphIdC = 30;
            Graph graphA = new()
            {
                Id = graphIdA,
                Name = "Graph A"
            };
            Graph graphACopy = new()
            {
                Id = ++graphIdA,
                GraphTemplateId = graphIdA,
                Name = "Graph A"
            };
            Graph graphB = new()
            {
                Id = graphIdB,
                Name = "Graph B"
            };
            Graph graphBCopy = new()
            {
                Id = ++graphIdB,
                Name = "Graph B",
                GraphTemplateId = graphIdB
            };
            Graph graphC = new()
            {
                Id = graphIdC,
                Name = "Graph C"
            };
            this.editorControllerMock.Setup(editor => editor.CreateFromTemplate(graphIdA)).Returns(graphACopy);
            this.editorControllerMock.Setup(editor => editor.CreateFromTemplate(graphIdB)).Returns(graphBCopy);

            Mock<IGraphController> controllerA = CreateMockController(graphA, this.editorControllerMock);
            Mock<IGraphController> controllerB = CreateMockController(graphB, this.editorControllerMock);
            Mock<IGraphController> controllerACopy = CreateMockController(graphACopy, this.editorControllerMock);
            Mock<IGraphController> controllerBCopy = CreateMockController(graphBCopy, this.editorControllerMock);
            controllerBCopy.Setup(c => c.GetGraphDependencies()).Returns(new List<Graph>() { graphC });

            GraphNode subGraphNode1 = this.graphController.CreateNode(typeof(SubGraphNode).AssemblyQualifiedName, Vector2.zero);
            this.graphController.SetNodeInputValue(subGraphNode1.Id, subGraphNode1.Inputs[0].Id, graphIdA.ToString());

            GraphNode subGraphNode2 = this.graphController.CreateNode(typeof(SubGraphNode).AssemblyQualifiedName, Vector2.zero);
            this.graphController.SetNodeInputValue(subGraphNode2.Id, subGraphNode2.Inputs[0].Id, graphIdB.ToString());

            //WHEN
            IEnumerable<Graph> dependencies = this.graphController.GetGraphDependencies();

            // THEN
            Assert.AreEqual(3, dependencies.Count());
            Assert.IsTrue(dependencies.Where(g => g.Name.Contains("Graph A")).Count() == 1);
            Assert.IsTrue(dependencies.Where(g => g.Name.Contains("Graph B")).Count() == 1);
            Assert.IsTrue(dependencies.Where(g => g.Name.Contains("Graph C")).Count() == 1);
        }

        private Mock<IGraphController> CreateMockController(Graph graph, Mock<IInternalGraphEditorController> editor)
        {
            Mock<IGraphController> controller = new();
            controller.Setup(c => c.Graph).Returns(graph);
            controller.Setup(c => c.NodeControllers).Returns(new EntityCollection<INodeController>());

            Action onDelete = null;
            controller.SetupAdd(m => m.OnDelete += It.IsAny<Action>())
                .Callback<Action>(handler => onDelete += handler);

            Action<GraphNode> onNode = null;
            controller.SetupAdd(m => m.OnNodeCreated += It.IsAny<Action<GraphNode>>())
                .Callback<Action<GraphNode>>(handler => onNode += handler);
            controller.SetupAdd(m => m.OnNodeDeleted += It.IsAny<Action<GraphNode>>())
                .Callback<Action<GraphNode>>(handler => onNode += handler);

            Action<GraphLink> onLink = null;
            controller.SetupAdd(m => m.OnLinkCreated += It.IsAny<Action<GraphLink>>())
                .Callback<Action<GraphLink>>(handler => onLink += handler);
            controller.SetupAdd(m => m.OnLinkDeleted += It.IsAny<Action<GraphLink>>())
                .Callback<Action<GraphLink>>(handler => onLink += handler);

            Action<GraphNode, GraphAnchor> onInputSet = null;
            controller.SetupAdd(m => m.OnNodeInputSet += It.IsAny<Action<GraphNode, GraphAnchor>>())
                .Callback<Action<GraphNode, GraphAnchor>>(handler => onInputSet += handler);

            Action<GraphVariable> onVariable = null;
            controller.SetupAdd(m => m.OnVariableCreated += It.IsAny<Action<GraphVariable>>())
                .Callback<Action<GraphVariable>>(handler => onVariable += handler);
            controller.SetupAdd(m => m.OnVariableDeleted += It.IsAny<Action<GraphVariable>>())
                .Callback<Action<GraphVariable>>(handler => onVariable += handler);
            controller.SetupAdd(m => m.OnVariableModified += It.IsAny<Action<GraphVariable>>())
                .Callback<Action<GraphVariable>>(handler => onVariable += handler);

            editor.Setup(e => e.GetGraphController(graph.Id)).Returns(controller.Object);

            return controller;
        }

        #endregion
    }
}