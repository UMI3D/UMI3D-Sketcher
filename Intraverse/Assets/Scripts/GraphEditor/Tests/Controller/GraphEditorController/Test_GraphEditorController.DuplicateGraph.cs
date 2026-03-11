using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Logic;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a controller with a valid graph
        /// 
        /// WHEN : the graph is duplicated
        /// 
        /// THEN : the copy is correctly created
        /// </summary>
        [Test]
        public void DuplicateGraph_Valid()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            Graph originalGraph = controller.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            List<GraphNode> originalNodes = controller.CreateNodes(originalGraph.Id,
                new List<string>() { typeof(AndNode).AssemblyQualifiedName, typeof(AndNode).AssemblyQualifiedName },
                new List<Vector2>() { Vector2.zero, Vector2.zero }).ToList();
            controller.CreateVariable(originalGraph.Id, new GraphVariable()
            {
                Type = typeof(string).AssemblyQualifiedName,
                GraphVariableType = GraphVariableType.Input,
                Name = "Var"
            }, string.Empty);
            controller.CreateLink(originalGraph.Id, originalNodes[0].Outputs[0].Id, originalNodes[1].Inputs[0].Id);

            // WHEN
            Graph copy = controller.DuplicateGraph(originalGraph.Id);

            // THEN
            Assert.IsNotNull(controller.GetGraphController(copy.Id));
            Assert.AreEqual(copy, controller.GetGraphController(copy.Id).Graph);

            for (int i = 0; i < originalGraph.Nodes.Count; i++)
            {
                originalGraph.Nodes[i].GraphId = copy.Nodes[i].GraphId; // It's normal they are different
                for (int j = 0; j < originalGraph.Nodes[i].Outputs.Count; j++)
                {
                    copy.Nodes[i].Outputs[j].Data = originalGraph.Nodes[i].Outputs[j].Data; // It's normal they are different
                }

                Assert.IsTrue(originalGraph.Nodes[i].ContentEquals(copy.Nodes[i]));
            }

            for (int i = 0; i < originalGraph.Variables.Count; i++)
            {
                Assert.IsTrue(originalGraph.Variables[i].ContentEquals(copy.Variables[i]));
            }

            for (int i = 0; i < originalGraph.Links.Count; i++)
            {
                Assert.IsTrue(originalGraph.Links[i].ContentEquals(copy.Links[i]));
            }

            Assert.IsFalse(controller.IsLoading);
        }

        /// <summary>
        /// GIVEN : a controller
        /// 
        /// WHEN : the graph which does not exist is duplicated
        /// 
        /// THEN : the copy is not created and an error message is displayed
        /// </summary>
        [Test]
        public void DuplicateGraph_NonExistingGraph()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            Graph graph = controller.DuplicateGraph(99);

            // THEN
            Assert.IsNull(graph);
            Assert.AreEqual(0, controller.GetAllGraphs().Count);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once());
        }
    }
}