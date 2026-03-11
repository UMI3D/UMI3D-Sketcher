using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Logic;
using Intraverse.GraphEditor.Controller.Node.SubGraphNode;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
#if UNITY_REFERENCES
using UnityEngine;
#else
using Intraverse.Common.Common;
#endif

namespace Controller.Node
{
    [TestOf(typeof(SubGraphNode))]
    public class Test_SubGraphNode : AbstractNodeTester
    {
        #region Setup

        GraphEditorController graphEditor;

        public override void SetUp()
        {
            base.SetUp();

            this.graphEditor = new GraphEditorController(this.loggerMock.Object, this.serviceProviderMock.Object);
            this.graphControllerMock.Setup(c => c.NodeBuilder).Returns(this.graphEditor);
            this.graphControllerMock.Setup(c => c.Context).Returns(null);
            this.graphControllerMock.Setup(c => c.Controller).Returns(this.graphEditor);
        }

        public override void TearDown()
        {
            base.TearDown();
        }

        #endregion

        /// <summary>
        /// GIVEN :
        /// 
        /// WHEN : creating a new node
        /// 
        /// THEN : the node has a color, tooltip and no instance.
        /// </summary>
        [Test]
        public void CreateNewNode()
        {
            // WHEN
            SubGraphNode node = new(this.graphControllerMock.Object);

            //THEN
            Assert.IsFalse(string.IsNullOrEmpty(node.Node.Tooltip));
            Assert.AreEqual(GraphEditorColor.graphColor, node.Node.Color);
            Assert.IsNull(node.InstanceGraphController);
        }

        #region Set Graph Template

        /// <summary>
        /// GIVEN : a default node
        /// 
        /// WHEN : sets a valid graph template
        /// 
        /// THEN : the node has a grap controller instance
        /// </summary>
        [Test]
        public void SetValidGraphTemplate()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);

            //THEN
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a default node
        /// 
        /// WHEN : sets itself has a template, non valid 
        /// 
        /// THEN : the node has a grap controller instance
        /// </summary>
        [Test]
        public void SetNonValidGraphTemplate()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);

            //THEN
            node.Inputs[0].Trigger(this.graphControllerMock.Object.Graph.Id);

            //THEN
            Assert.IsNull(node.Outputs[0].Value);
            Assert.AreEqual(GraphEditorColor.errorColor, node.Node.Color);
            Assert.IsNull(node.InstanceGraphController);
            Assert.IsNull(node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a default node sets with a valid template, then sets with null template
        /// 
        /// WHEN : modifies the template
        /// 
        /// THEN : the node doesn't throw any errors because it has stopped to listen to template modifications
        /// </summary>
        [Test]
        public void SetValidGraphTemplate_Reset_ModifyTemplate()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            node.Inputs[0].Trigger(0);

            //THEN
            TestDelegate modifyTemplate = () =>
            {
                GraphVariable newVariable = new()
                {
                    Name = "Input",
                    Type = typeof(string).AssemblyQualifiedName,
                    GraphVariableType = Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input
                };
                this.graphEditor.CreateVariable(template.Id, newVariable, string.Empty);
                this.graphEditor.CreateNodes(template.Id, new List<string> { typeof(AndNode).AssemblyQualifiedName }, new List<Vector2> { Vector2.zero });
            };

            //THEN
            Assert.DoesNotThrow(modifyTemplate);
        }

        #endregion Set Graph Template

        #region Modify Graph Template

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : adds a new input to the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Add_Input()
        {
            SubGraphNode node = AddVariable("Input", typeof(string).AssemblyQualifiedName, Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input);

            Assert.AreEqual(2, node.Inputs.Count);
            Assert.AreEqual("Input", node.Inputs[1].Name);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Inputs[1].Type);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : modifies a template input
        /// 
        /// THEN : the node input changes accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Modify_Input()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string varName = "Input";
            string variableTypeStr = typeof(string).AssemblyQualifiedName;
            GraphVariable newVariable = new()
            {
                Name = varName,
                Type = variableTypeStr,
                GraphVariableType = Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input
            };
            GraphVariable var = new(this.graphEditor.CreateVariable(template.Id, newVariable, string.Empty));

            //THEN
            var.Name = "Int";
            var.Type = typeof(int).AssemblyQualifiedName;
            this.graphEditor.SetVariable(template.Id, var);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(2, node.Inputs.Count);
            Assert.AreEqual(var.Name, node.Inputs[1].Name);
            Assert.AreEqual(var.Type, node.Inputs[1].Type);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template and an input
        /// 
        /// WHEN : removes an input from the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Remove_Input()
        {
            SubGraphNode node = RemoveVariable("Input", typeof(string).AssemblyQualifiedName, Intraverse.GraphEditor.Common.Interface.GraphVariableType.Input);

            Assert.AreEqual(1, node.Inputs.Count);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : adds a new output to the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Add_Output()
        {
            SubGraphNode node = AddVariable("Output", typeof(string).AssemblyQualifiedName, Intraverse.GraphEditor.Common.Interface.GraphVariableType.Output);

            Assert.AreEqual(2, node.Outputs.Count);
            Assert.AreEqual("Output", node.Outputs[1].Name);
            Assert.AreEqual(typeof(string).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : removes an output from the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Remove_Output()
        {
            SubGraphNode node = RemoveVariable("Output", typeof(string).AssemblyQualifiedName, Intraverse.GraphEditor.Common.Interface.GraphVariableType.Output);

            Assert.AreEqual(1, node.Outputs.Count);
        }

        private SubGraphNode AddVariable(string name, string variableTypeStr, Intraverse.GraphEditor.Common.Interface.GraphVariableType variableType)
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);

            //THEN
            GraphVariable newVariable = new()
            {
                Name = name,
                Type = variableTypeStr,
                GraphVariableType = variableType
            };
            this.graphEditor.CreateVariable(template.Id, newVariable, string.Empty);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(1, node.InstanceGraphController.Graph.Variables.Count);
            Assert.AreEqual(variableType, node.InstanceGraphController.Graph.Variables[0].GraphVariableType);
            Assert.AreEqual(name, node.InstanceGraphController.Graph.Variables[0].Name);
            Assert.AreEqual(variableTypeStr, node.InstanceGraphController.Graph.Variables[0].Type);

            return node;
        }

        public SubGraphNode RemoveVariable(string name, string variableTypeStr, Intraverse.GraphEditor.Common.Interface.GraphVariableType variableType)
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            GraphVariable newVariable = new()
            {
                Name = name,
                Type = variableTypeStr,
                GraphVariableType = variableType
            };
            GraphVariable input = this.graphEditor.CreateVariable(template.Id, newVariable, string.Empty);

            //THEN
            this.graphEditor.DeleteVariable(template.Id, input.Id);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(0, node.InstanceGraphController.Graph.Variables.Count);

            return node;
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : adds a new node to the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Add_Node()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);

            //THEN
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero });

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(1, node.InstanceGraphController.Graph.Nodes.Count);
            Assert.AreEqual(nodeType, node.InstanceGraphController.Graph.Nodes[0].Type);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : removes a node from the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Remove_Node()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            IEnumerable<GraphNode> created = this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero });

            //THEN
            this.graphEditor.DeleteNodes(template.Id, created.Select(n => n.Id).ToArray());

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(0, node.InstanceGraphController.Graph.Nodes.Count);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : adds a new link to the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Add_Link()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            IEnumerable<GraphNode> created = this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType, nodeType }, new List<Vector2> { Vector2.zero, Vector2.zero });

            //THEN
            ulong from = created.ElementAt(0).Outputs[0].Id;
            ulong to = created.ElementAt(1).Inputs[0].Id;
            this.graphEditor.CreateLink(template.Id, from, to);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(1, node.InstanceGraphController.Graph.Links.Count);
            Assert.AreEqual(from, node.InstanceGraphController.Graph.Links[0].From);
            Assert.AreEqual(to, node.InstanceGraphController.Graph.Links[0].To);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : removes a link from the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Remove_Link()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            IEnumerable<GraphNode> created = this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType, nodeType }, new List<Vector2> { Vector2.zero, Vector2.zero });
            ulong from = created.ElementAt(0).Outputs[0].Id;
            ulong to = created.ElementAt(1).Inputs[0].Id;
            GraphLink link = this.graphEditor.CreateLink(template.Id, from, to);

            //WHEN
            this.graphEditor.DeleteLink(template.Id, link.Id);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(0, node.InstanceGraphController.Graph.Links.Count);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : modifies a node anchor from the template 
        /// 
        /// THEN : the node instance controller be modified accordingly
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Modify_Node_Anchor()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            GraphNode created = this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero }).First();

            //THEN
            string newValue = true.ToString();
            this.graphEditor.SetNodeInputValue(template.Id, created.Id, created.Inputs[0].Id, newValue);

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(newValue, node.InstanceGraphController.Graph.Nodes[0].Inputs[0].Data);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template
        /// 
        /// WHEN : deletes the template graph
        /// 
        /// THEN : the node instance controller must be set to null
        /// </summary>
        [Test]
        public void Modify_Graph_Template_Delete_Template()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);

            //THEN
            this.graphEditor.DeleteGraph(template.Id);

            //THEN
            Assert.IsNull(node.Outputs[0].Value);
            Assert.AreEqual(GraphEditorColor.errorColor, node.Node.Color);
            Assert.IsNull(node.InstanceGraphController);
        }

        /// <summary>
        /// GIVEN : a default node with a valid template. Then a node is created in the template and a node is created in the instance.
        /// 
        /// WHEN : a node is created in te template
        /// 
        /// THEN : the node instance controller must have only 2 nodes and not 3
        /// </summary>
        [Test]
        public async Task Modify_Graph_Template_AfterInstanceBeingModified()
        {
            //GIVEN
            SubGraphNode node = new(this.graphControllerMock.Object);
            Graph template = this.graphEditor.CreateGraph(Graph.DEFAULT_GRAPH_TYPE);
            node.Inputs[0].Trigger(template.Id);
            string nodeType = typeof(AndNode).AssemblyQualifiedName;
            this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero });

            await Task.Delay(TimeSpan.FromMilliseconds(100));
            this.graphEditor.CreateNodes(node.InstanceGraphController.Graph.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero });
            await Task.Delay(TimeSpan.FromMilliseconds(100));

            //THEN
            this.graphEditor.CreateNodes(template.Id, new List<string> { nodeType }, new List<Vector2> { Vector2.zero });

            //THEN
            Assert.IsNotNull(node.InstanceGraphController);
            Assert.AreEqual(node.InstanceGraphController, node.Outputs[0].Value);
            Assert.AreEqual(2, node.InstanceGraphController.Graph.Nodes.Count);
        }

        #endregion
    }
}
