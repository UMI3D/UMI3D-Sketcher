using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;
using System.Collections.Generic;

namespace Common.Model
{
    [TestOf(typeof(Graph))]
    public class Test_Graph
    {
        [Test]
        public void SetFrom()
        {
            // GIVEN
            GraphNode node = new() { Inputs = new(), Outputs = new(), Type = "NodeType", Name = "Node" };
            GraphVariable variable = new() { Name = "Variable", Data = "", GraphVariableType = GraphVariableType.Input };
            GraphLink link = new() { From = 1, To = 2, Id = 3, IsDisplayedAsLine = false };

            Graph template = new()
            {
                Nodes = new List<GraphNode>() { node },
                Variables = new List<GraphVariable>() { variable },
                Links = new List<GraphLink>() { link },
            };
            Graph graph = new();

            // WHEN
            graph.SetFrom(template);

            // THEN
            Assert.AreEqual(template.Nodes.Count, graph.Nodes.Count);
            Assert.IsTrue(template.Nodes[0].ContentEquals(graph.Nodes[0]));
            Assert.AreEqual(template.Variables.Count, graph.Variables.Count);
            Assert.IsTrue(template.Variables[0].ContentEquals(graph.Variables[0]));
            Assert.AreEqual(template.Links.Count, graph.Links.Count);
            Assert.IsTrue(template.Links[0].ContentEquals(graph.Links[0]));
        }

        [Test]
        public void IsSimilar_True()
        {
            // GIVEN
            List<GraphVariable> variables = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
            };
            List<GraphFunction> functions = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Variables = variables,
                Functions = functions,
                Nodes = new() { // Nodes are not checked
                    new GraphNode { Name = "Node1", Type = "TypeNode1" },
                    new GraphNode { Name = "Node2", Type = "TypeNode2" }
                },
                Links = new() // Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph A",
                Variables = variables,
                Functions = functions,
                Nodes = new() { // Nodes are not checked
                    new GraphNode { Name = "Node1", Type = "TypeNode1" },
                },
                Links = new() { new GraphLink { Id = 12, From = 45 } } // Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsTrue(similar);
        }

        [Test]
        public void IsSimilar_DifferentName()
        {
            // GIVEN
            List<GraphVariable> variables = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
            };

            List<GraphFunction> functions = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Variables = variables,
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph B",
                Variables = variables,
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsFalse(similar);
        }

        [Test]
        public void IsSimilar_DifferentVariableCount()
        {
            // GIVEN

            List<GraphFunction> functions = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Variables = {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                },
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph A",
                Variables = {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
                },
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsFalse(similar);
        }

        [Test]
        public void IsSimilar_DifferentVariables()
        {
            // GIVEN

            List<GraphFunction> functions = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Variables = {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable3", Type="Type3", Data = "", GraphVariableType = GraphVariableType.Output }
                },
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph A",
                Variables = {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
                },
                Functions = functions,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsFalse(similar);
        }

        [Test]
        public void IsSimilar_DifferentFunctionsCount()
        {
            // GIVEN

            List<GraphVariable> variables = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Functions = {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                },
                Variables = variables,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph A",
                Functions = {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
                },
                Variables = variables,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsFalse(similar);
        }

        [Test]
        public void IsSimilar_DifferentFunctions()
        {
            // GIVEN

            List<GraphVariable> variables = new()
            {
                    new() { Name = "Variable1", Type="Type1", Data = "", GraphVariableType = GraphVariableType.Input },
                    new() { Name = "Variable2", Type="Type2", Data = "", GraphVariableType = GraphVariableType.Output }
            };

            Graph a = new()
            {
                Name = "Graph A",
                Functions = {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I2") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
                },
                Variables = variables,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            Graph b = new()
            {
                Name = "Graph A",
                Functions = {
                    new() { Name = "Variable1", Type="Type1", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I1") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O1") } },
                    new() { Name = "Variable2", Type="Type2", Data = "", awaitedInputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"I3") },awaitedOutputValues = new List<(System.Type valueType, string name)>(){ (typeof(int),"O2") } }
                },
                Variables = variables,
                Nodes = new(),// Nodes are not checked
                Links = new(),// Links are not checked
            };

            // WHEN
            bool similar = a.IsSimilarTo(b);

            // THEN
            Assert.IsFalse(similar);
        }
    }
}