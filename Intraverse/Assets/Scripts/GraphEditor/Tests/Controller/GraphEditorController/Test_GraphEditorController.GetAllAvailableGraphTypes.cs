using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Controller
{
    public partial class Test_GraphEditorController
    {
        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : GetAllAvailableGraphTypes
        /// 
        /// THEN : returns the default graph type
        /// </summary>
        [Test]
        public void GetAllAvailableGraphTypes_Default()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            IReadOnlyList<(string label, string type)> res = controller.GetAllAvailableGraphTypes();

            Assert.IsNotNull(res);
            Assert.AreEqual(1, res.Count);
            Assert.AreEqual("Scripting", res[0].label);
            Assert.AreEqual(Graph.DEFAULT_GRAPH_TYPE, res[0].type);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController reset
        /// 
        /// WHEN : GetAllAvailableGraphTypes
        /// 
        /// THEN : returns the default graph type
        /// </summary>
        [Test]
        public void GetAllAvailableGraphTypes_AfterReset()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.Reset(true);

            // WHEN 
            IReadOnlyList<(string label, string type)> res = controller.GetAllAvailableGraphTypes();

            Assert.IsNotNull(res);
            Assert.AreEqual(1, res.Count);
            Assert.AreEqual("Scripting", res[0].label);
            Assert.AreEqual(Graph.DEFAULT_GRAPH_TYPE, res[0].type);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController  with a custom graph type registered
        /// 
        /// WHEN : GetAllAvailableGraphTypes
        /// 
        /// THEN : returns the default graph type and the custom
        /// </summary>
        [Test]
        public void GetAllAvailableGraphTypes_CustomTypeRegistered()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "Custom",
                Type = "CustomGraphType"
            });

            // WHEN 
            IReadOnlyList<(string label, string type)> res = controller.GetAllAvailableGraphTypes();

            Assert.IsNotNull(res);
            Assert.AreEqual(2, res.Count);
            Assert.IsNotNull(res.Where(t => t.type == Graph.DEFAULT_GRAPH_TYPE && t.label == "Scripting").FirstOrDefault());
            Assert.IsNotNull(res.Where(t => t.type == "CustomGraphType" && t.label == "Custom").FirstOrDefault());
        }

        /// <summary>
        /// GIVEN : a GraphEditorController  with a custom graph type registered and then removed
        /// 
        /// WHEN : GetAllAvailableGraphTypes
        /// 
        /// THEN : returns the default graph type and the custom
        /// </summary>
        [Test]
        public void GetAllAvailableGraphTypes_CustomTypeRemoved()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            controller.AddGraphType(new()
            {
                Label = "Custom",
                Type = "CustomGraphType"
            });
            controller.RemoveGraphType("CustomGraphType");

            // WHEN 
            IReadOnlyList<(string label, string type)> res = controller.GetAllAvailableGraphTypes();

            Assert.IsNotNull(res);
            Assert.AreEqual(1, res.Count);
            Assert.AreEqual("Scripting", res[0].label);
            Assert.AreEqual(Graph.DEFAULT_GRAPH_TYPE, res[0].type);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : AddGraphType_Null with a null option
        /// 
        /// THEN : throw ArgumentNullException
        /// </summary>
        [Test]
        public void AddGraphType_Null()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            TestDelegate action = () => controller.AddGraphType(null);

            // THEN
            Assert.Throws<System.ArgumentNullException>(action);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : AddGraphType with a null option
        /// 
        /// THEN : throw ArgumentException
        /// </summary>
        [Test]
        public void AddGraphType_OptionWithNullOrEmptyType()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            TestDelegate actionNull = () => controller.AddGraphType(new Intraverse.GraphEditor.Common.Interface.IGraphEditorController.GraphType()
            {
                Label = "Custom",
                Type = null
            });

            TestDelegate actionEmpty = () => controller.AddGraphType(new Intraverse.GraphEditor.Common.Interface.IGraphEditorController.GraphType()
            {
                Label = "Custom",
                Type = ""
            });

            // THEN
            Assert.Throws<System.ArgumentException>(actionNull);
            Assert.Throws<System.ArgumentException>(actionEmpty);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : AddGraphType with a type already added
        /// 
        /// THEN : a log error is triggered
        /// </summary>
        [Test]
        public void AddGraphType_TypeAlreadyAdded()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);
            var type = new Intraverse.GraphEditor.Common.Interface.IGraphEditorController.GraphType()
            {
                Label = "Custom",
                Type = "Type"
            };
            controller.AddGraphType(type);

            // WHEN 
            controller.AddGraphType(type);

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// GIVEN : a GraphEditorController 
        /// 
        /// WHEN : RemoveGraphType with a type not added
        /// 
        /// THEN : a log error is triggered
        /// </summary>
        [Test]
        public void RemoveGraphType_TypeNotAddedAdded()
        {
            // GIVEN
            GraphEditorController controller = new(this.loggerMock.Object, this.serviceProviderMock.Object);

            // WHEN 
            controller.RemoveGraphType("Custom");

            // THEN
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }
    }
}
