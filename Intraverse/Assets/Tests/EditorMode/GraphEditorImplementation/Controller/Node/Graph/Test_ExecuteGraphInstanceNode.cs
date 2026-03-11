using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node
{
    [TestFixture, TestOf(typeof(ExecuteGraphInstanceNode))]
    public class Test_ExecuteGraphInstanceNode : AbstractIntraverseNodeTester
    {
        /// <summary>
        /// GIVEN : a node
        /// 
        /// WHEN : set a graph type with 2 inputs (one trigger, one float) and 2 outputs (one trigger, one bool)
        /// 
        /// THEN : the node has 4 input anchors (graph type, instance, trigger, float) and 2 anchor outputs (trigger, bool)
        /// </summary>
        [Test]
        public void SetGraphType()
        {
            var node = new ExecuteGraphInstanceNode(this.graphControllerMock.Object);

            Graph template = GenerateFakeGraph();

            node.GenerateStructure(template);

            Assert.AreEqual(4, node.Inputs.Count);

            GraphAnchor firstInput = node.Inputs[2];
            Assert.AreEqual("In", firstInput.Name);
            Assert.AreEqual(AnchorType.TriggerIn, firstInput.AnchorType);
            Assert.AreEqual(typeof(TriggerType).AssemblyQualifiedName, firstInput.Type);

            GraphAnchor secondInput = node.Inputs[3];
            Assert.AreEqual("Float", secondInput.Name);
            Assert.AreEqual(AnchorType.ValueIn, secondInput.AnchorType);
            Assert.AreEqual(typeof(float).AssemblyQualifiedName, secondInput.Type);

            Assert.AreEqual(2, node.Outputs.Count);

            GraphAnchor firstOutput = node.Outputs[0];
            Assert.AreEqual("Out", firstOutput.Name);
            Assert.AreEqual(AnchorType.TriggerOut, firstOutput.AnchorType);
            Assert.AreEqual(typeof(TriggerType).AssemblyQualifiedName, firstOutput.Type);

            GraphAnchor secondOutput = node.Outputs[1];
            Assert.AreEqual("Bool", secondOutput.Name);
            Assert.AreEqual(AnchorType.ValueOut, secondOutput.AnchorType);
            Assert.AreEqual(typeof(bool).AssemblyQualifiedName, secondOutput.Type);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : a node
        /// 
        /// WHEN : set a graph type with a null graph
        /// 
        /// Expected : the node has 2 input anchors (graph type, instance) and 0 anchor output
        /// </summary>
        [Test]
        public void SetNullGraphType()
        {
            var node = new ExecuteGraphInstanceNode(this.graphControllerMock.Object);

            node.GenerateStructure(null);

            Assert.AreEqual(2, node.Inputs.Count);
            Assert.AreEqual(0, node.Outputs.Count);

            node.OnDelete();
        }

        private Graph GenerateFakeGraph()
        {
            return new Graph()
            {
                Name = "Template",
                Variables = new()
                {
                    new GraphVariable()
                    {
                        GraphVariableType = GraphVariableType.Input,
                        Type = typeof(TriggerType).AssemblyQualifiedName,
                        Name = "In"
                    },
                    new GraphVariable()
                    {
                        GraphVariableType = GraphVariableType.Input,
                        Type = typeof(float).AssemblyQualifiedName,
                        Name = "Float"
                    }
                    ,new GraphVariable()
                    {
                        GraphVariableType = GraphVariableType.Output,
                        Type = typeof(TriggerType).AssemblyQualifiedName,
                        Name = "Out"
                    }
                    ,new GraphVariable()
                    {
                        GraphVariableType = GraphVariableType.Output,
                        Type = typeof(bool).AssemblyQualifiedName,
                        Name = "Bool"
                    }
                }
            };
        }
    }
}
