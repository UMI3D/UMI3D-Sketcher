using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using NUnit.Framework;
using System.Collections.Generic;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        #region Fake Data

        private const string TEST_FILTER = "TestFilter";

        [NodeLabel("TestNodeNoFilter")]
        private class TestNodeNoFilter : AbstractNodeController
        {
            public TestNodeNoFilter(IGraphController controller) : base(controller)
            {
            }

            protected override void DefineInputsAndOutputs()
            {
                this.InternalInputs = new();
                this.InternalOutputs = new();
            }
        }

        [NodeLabel("TestNodeFilter")]
        [NodeFilters(TEST_FILTER)]
        private class TestNodeFilter : AbstractNodeController
        {
            public TestNodeFilter(IGraphController controller) : base(controller)
            {
            }

            protected override void DefineInputsAndOutputs()
            {
                this.InternalInputs = new();
                this.InternalOutputs = new();
            }
        }

        #endregion

        /// <summary>
        /// GIVEN : a valid controller, a node without filter and a node with a filter.
        /// 
        /// WHEN : GetAllAvailableNodes is called for default graph type.
        /// 
        /// THEN : both nodes must be retrieved.
        /// </summary>
        [Test]
        public void GetAllAvailableNodes_DefaultGraphType()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            HashSet<(string, string, GraphNode)> nodes = new(controller.GetAllAvailableNodes(Graph.DEFAULT_GRAPH_TYPE));

            // THEN
            Assert.IsTrue(nodes.Contains((nameof(TestNodeNoFilter), typeof(TestNodeNoFilter).AssemblyQualifiedName, null)));
            Assert.IsTrue(nodes.Contains((nameof(TestNodeFilter), typeof(TestNodeFilter).AssemblyQualifiedName, null)));
        }

        /// <summary>
        /// GIVEN : a valid controller, a node without filter and a node with a filter.
        /// 
        /// WHEN : GetAllAvailableNodes is called for a custom graph type without filter.
        /// 
        /// THEN : both nodes must be retrieved.
        /// </summary>
        [Test]
        public void GetAllAvailableNodes_CustomGraphType_NullFilter()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Type = "CustomGraphType",
                NodeFilters = null
            });

            // WHEN
            HashSet<(string, string, GraphNode)> nodes = new(controller.GetAllAvailableNodes("CustomGraphType"));

            // THEN
            Assert.IsTrue(nodes.Contains((nameof(TestNodeNoFilter), typeof(TestNodeNoFilter).AssemblyQualifiedName, null)));
            Assert.IsTrue(nodes.Contains((nameof(TestNodeFilter), typeof(TestNodeFilter).AssemblyQualifiedName, null)));
        }

        /// <summary>
        /// GIVEN : a valid controller, a node without filter and a node with a filter.
        /// 
        /// WHEN : GetAllAvailableNodes is called for a custom graph type empty filter.
        /// 
        /// THEN : both nodes must be retrieved.
        /// </summary>
        [Test]
        public void GetAllAvailableNodes_CustomGraphType_EmptyFilter()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Type = "CustomGraphType",
                NodeFilters = null
            });

            // WHEN
            HashSet<(string, string, GraphNode)> nodes = new(controller.GetAllAvailableNodes("CustomGraphType"));

            // THEN
            Assert.IsTrue(nodes.Contains((nameof(TestNodeNoFilter), typeof(TestNodeNoFilter).AssemblyQualifiedName, null)));
            Assert.IsTrue(nodes.Contains((nameof(TestNodeFilter), typeof(TestNodeFilter).AssemblyQualifiedName, null)));
        }

        /// <summary>
        /// GIVEN : a valid controller, a node without filter and a node with a filter.
        /// 
        /// WHEN : GetAllAvailableNodes is called with an empty filter list.
        /// 
        /// THEN : all template are null.
        /// </summary>
        [Test]
        public void GetAllAvailableNodes_NoTemplate()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN
            HashSet<(string, string, GraphNode)> nodes = new(controller.GetAllAvailableNodes(Graph.DEFAULT_GRAPH_TYPE));

            // THEN
            foreach ((string _, string _, GraphNode template) in nodes)
                Assert.AreEqual(null, template, "Template should be null");
        }

        /// <summary>
        /// GIVEN : a valid controller, a node without filter, a node with a filter
        /// 
        /// WHEN : GetAllAvailableNodes is called for a custom graphType with a filter.
        /// 
        /// THEN : only the two last nodes must be retrieved.
        /// </summary>
        [Test]
        public void GetAllAvailableNodes_SeveralFilter()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Type = "CustomGraphType",
                NodeFilters = new List<string> { TEST_FILTER }
            });

            // WHEN
            HashSet<(string, string, GraphNode)> nodes = new(controller.GetAllAvailableNodes("CustomGraphType"));

            // THEN
            Assert.IsFalse(nodes.Contains((nameof(TestNodeNoFilter), typeof(TestNodeNoFilter).AssemblyQualifiedName, null)));
            Assert.IsTrue(nodes.Contains((nameof(TestNodeFilter), typeof(TestNodeFilter).AssemblyQualifiedName, null)));
        }
    }
}
