using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Controller.Node
{

    [TestFixture, TestOf(typeof(AbstractNodeController))]
    public class Test_AnchorProceduralGenerator : AbstractNodeTester
    {

        [DebugNode]
        protected class Test_AnchorProceduralGenerator_Node<K> : AbstractNodeController
        {
            ProceduralAnchorGenerator<K> inputsGenerator;
            ProceduralAnchorGenerator<K> outputsGenerator;

            public Dictionary<K, GraphAnchor> InputsMapsVariableId => this.inputsGenerator.MapsVariableId;
            public Dictionary<K, GraphAnchor> OutputsMapsVariableId => this.outputsGenerator.MapsVariableId;

            public int InputsDelta => this.inputsGenerator.delta;
            public int OutputsDelta => this.outputsGenerator.delta;

            public Test_AnchorProceduralGenerator_Node(IGraphController controller) : base(controller)
            {
            }

            protected override void DefineInputsAndOutputs()
            {
                this.inputsGenerator = CreateInputGenerator<K>();
                this.outputsGenerator = CreateOutputGenerator<K>();
            }

            public void Update(List<Test_AnchorDescription<K>> inputs, List<Test_AnchorDescription<K>> outputs)
            {
                if (inputs != null)
                    this.inputsGenerator.Update(inputs.Select(Select).ToList());
                if (outputs != null)
                    this.outputsGenerator.Update(outputs.Select(Select).ToList());
            }

            //Needed for accessibility issues
            AnchorDescription<K> Select(Test_AnchorDescription<K> description)
             => new() { id = description.id, type = description.type, name = description.name, tooltip = description.tooltip, onTrigger = description.onTrigger };
        }

        protected struct Test_AnchorDescription<K>
        {
            public K id;

            public Type type;

            public string name;

            public string tooltip;

            public Action<GraphAnchor, object> onTrigger;
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs to empty list and output to empty list
        /// 
        /// THEN : none are set
        /// </summary>
        [Test]
        public void SetNone()
        {
            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var outputs = new List<Test_AnchorDescription<ulong>>()
            { };

            var inputs = new List<Test_AnchorDescription<ulong>>()
            { };

            node.Update(inputs, outputs);

            TestAnchor(inputs, outputs, node);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs to a new input and output to null list
        /// 
        /// THEN : inputs are set
        /// </summary>
        [Test]
        public void SetInputs()
        {
            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var inputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            node.Update(inputs, null);

            TestAnchor(inputs, null, node);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs to a new input and output to null list
        /// 
        /// THEN : outputs are set
        /// </summary>
        [Test]
        public void SetOutputs()
        {
            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var outputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            node.Update(null, outputs);

            TestAnchor(null, outputs, node);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs to a new input and output to null list
        /// 
        /// THEN : inputs and outputs are set
        /// </summary>
        [Test]
        public void SetBoth()
        {
            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var outputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            var inputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            node.Update(inputs, outputs);

            TestAnchor(inputs, outputs, node);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs with no trigger
        /// 
        /// THEN : default trigger is used
        /// </summary>
        [Test]
        public void SetInputNoTriggerTestTrigger()
        {
            string expected = "JUMPING FOX";
            string toBeSet = "JUMPING FOX";

            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var outputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            var inputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            node.Update(inputs, outputs);

            TestAnchor(inputs, outputs, node);
            node.Inputs[node.InputsDelta]?.OnTrigger?.Invoke(node.Inputs[node.InputsDelta], toBeSet);
            Assert.AreEqual(expected, node.Inputs[node.InputsDelta].Value);

            node.OnDelete();
        }

        /// <summary>
        /// GIVEN : A node with a ProceduralAnchorGenerator for input and output
        /// 
        /// WHEN : set a inputs with a trigger
        /// 
        /// THEN : trigger is used
        /// </summary>
        [Test]
        public void SetInputTriggerTestTrigger()
        {
            string expected = "IT'S ME";
            string toBeSet = "JUMPING FOX";

            var node = new Test_AnchorProceduralGenerator_Node<ulong>(this.graphControllerMock.Object);

            var outputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = null,
                }
            };

            var inputs = new List<Test_AnchorDescription<ulong>>()
            {
                new()
                {
                    id = 1,
                    tooltip = "1 of type int",
                    name = "1",
                    type = typeof(int),
                    onTrigger = (a,v) => a.Value = expected,
                }
            };

            node.Update(inputs, outputs);

            TestAnchor(inputs, outputs, node);

            node.Inputs[node.InputsDelta]?.OnTrigger?.Invoke(node.Inputs[node.InputsDelta], toBeSet);
            Assert.AreEqual(expected, node.Inputs[node.InputsDelta].Value);

            node.OnDelete();
        }

        /// <summary>
        /// Test that all anchors match lists
        /// Trigger is not tested.
        /// </summary>
        /// <param name="inputs"></param>
        /// <param name="outputs"></param>
        /// <param name="node"></param>
        void TestAnchor(List<Test_AnchorDescription<ulong>> inputs, List<Test_AnchorDescription<ulong>> outputs, Test_AnchorProceduralGenerator_Node<ulong> node)
        {
            //Test Inputs
            Assert.AreEqual(inputs?.Count ?? node.InputsDelta, node.Inputs.Count);

            for (int i = 0; i < (inputs?.Count ?? 0); i++)
            {
                GraphAnchor Input = node.Inputs[i + node.InputsDelta];
                Assert.AreEqual(inputs[i].name, Input.Name);
                Assert.AreEqual(inputs[i].tooltip, Input.Tooltip);
                Assert.AreEqual(inputs[i].type.AssemblyQualifiedName, Input.Type);
                Assert.AreEqual(node.InputsMapsVariableId[inputs[i].id], Input);
            }

            //Test Outputs
            Assert.AreEqual(outputs?.Count ?? node.OutputsDelta, node.Outputs.Count);

            for (int i = 0; i < (outputs?.Count ?? 0); i++)
            {
                GraphAnchor Output = node.Outputs[i + node.OutputsDelta];
                Assert.AreEqual(outputs[i].name, Output.Name);
                Assert.AreEqual(outputs[i].tooltip, Output.Tooltip);
                Assert.AreEqual(outputs[i].type.AssemblyQualifiedName, Output.Type);
                Assert.AreEqual(node.OutputsMapsVariableId[outputs[i].id], Output);
            }
        }
    }
}
