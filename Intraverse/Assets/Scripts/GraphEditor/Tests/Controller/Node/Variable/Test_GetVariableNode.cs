using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;

namespace Controller.Node.Variable
{
    [TestOf(typeof(GetVariableNode))]
    public class Test_GetVariableNode : AbstractNodeTester
    {
        public override void SetUp()
        {
            base.SetUp();
            this.graphControllerMock.Setup(c => c.Context).Returns(true);
        }

        /// <summary>
        /// GIVEN : a node, a local variable. The node listens to the variable.
        /// 
        /// WHEN : the local variable value changes.
        /// 
        /// THEN : the output of the node is set to the new value and its type matches the variable type.
        /// </summary>
        [Test]
        public void ListenToLocalVariable_ValueChange()
        {
            // GIVEN
            GetVariableNode node = new(this.graphControllerMock.Object);

            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(DEFAULT_GRAPH_ID, variable.Id)).Returns(variable);

            ulong graphId = DEFAULT_GRAPH_ID;
            node.Inputs[0].Trigger((graphId, variable.Id));

            // WHEN
            this.graphControllerMock.Raise(m => m.OnLocalVariableChanged += null, variable.Id, "Test");

            // THEN
            Assert.AreEqual(variable.Type, node.Outputs[0].Type);
            Assert.AreEqual("Test", node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, two local variables A and B. The node listens to the variable A.
        /// 
        /// WHEN : the local variable B value changes.
        /// 
        /// THEN : the output of the node is not modified.
        /// </summary>
        [Test]
        public void ListenToLocalVariable_OtherTriggered()
        {
            // GIVEN
            GetVariableNode node = new(this.graphControllerMock.Object);

            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(DEFAULT_GRAPH_ID, variable.Id)).Returns(variable);

            ulong graphId = DEFAULT_GRAPH_ID;
            node.Inputs[0].Trigger((graphId, variable.Id));

            // WHEN
            this.graphControllerMock.Raise(m => m.OnLocalVariableChanged += null, 99UL, "Test");

            // THEN
            Assert.IsNull(node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, a global variable. The node listens to the variable.
        /// 
        /// WHEN : the global variable value changes.
        /// 
        /// THEN : the output of the node is set to the new value and its type matches the variable type.
        /// </summary>
        [Test]
        public void ListenToGlobalVariable_ValueChange()
        {
            // GIVEN
            Action<ulong, object> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnGlobalVariableChanged(It.IsAny<Action<ulong, object>>())).Callback<Action<ulong, object>>(o => observer = o);

            GetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0, variable.Id)).Returns(variable);
            node.Inputs[0].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(variable.Id, "Test");

            // THEN
            Assert.AreEqual(variable.Type, node.Outputs[0].Type);
            Assert.AreEqual("Test", node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, a variable. The node listens to the variable.
        /// 
        /// WHEN : the variable type changes.
        /// 
        /// THEN : the output of the node has the new variable type as type.
        /// </summary>
        [Test]
        public void ListenToVariable_TypeChange()
        {
            // GIVEN
            Action<ulong, ulong, string> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableTypeChanged(It.IsAny<Action<ulong, ulong, string>>())).Callback<Action<ulong, ulong, string>>(o => observer = o);

            GetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0, variable.Id)).Returns(variable);
            node.Inputs[0].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0L, variable.Id, typeof(int).AssemblyQualifiedName);

            // THEN
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[0].Type);
        }

        /// <summary>
        /// GIVEN : a node, two variables A and B. The node listens to the variable A.
        /// 
        /// WHEN : the variable B type changes.
        /// 
        /// THEN : the output of the node is not modified.
        /// </summary>
        [Test]
        public void ListenToVariable_OtherTypeChange()
        {
            // GIVEN
            Action<ulong, ulong, string> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableTypeChanged(It.IsAny<Action<ulong, ulong, string>>())).Callback<Action<ulong, ulong, string>>(o => observer = o);

            GetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0, variable.Id)).Returns(variable);
            node.Inputs[0].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0L, 99L, typeof(int).AssemblyQualifiedName);

            // THEN
            Assert.AreEqual(variable.Type, node.Outputs[0].Type);
        }

        /// <summary>
        /// GIVEN : a node, a variable. The node listens to the variable.
        /// 
        /// WHEN : the variable is deleted
        /// 
        /// THEN : the node is reset and does not listen to any variable.
        /// </summary>
        [Test]
        public void ListenToVariable_Deleted()
        {
            // GIVEN
            Action<ulong, ulong> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableDeleted(It.IsAny<Action<ulong, ulong>>())).Callback<Action<ulong, ulong>>(o => observer = o);

            GetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0, variable.Id)).Returns(variable);
            node.Inputs[0].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0L, variable.Id);

            // THEN
            Assert.AreEqual(typeof(object).AssemblyQualifiedName, node.Outputs[0].Type);
            Assert.AreEqual(null, node.Outputs[0].Value);
            Assert.AreEqual((0UL, 0UL), node.Inputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, two variable A and B. The node listens to the variable A.
        /// 
        /// WHEN : the variable B is deleted
        /// 
        /// THEN : the node is not modified.
        /// </summary>
        [Test]
        public void ListenToVariable_OtherDeleted()
        {
            // GIVEN
            Action<ulong, ulong> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableDeleted(It.IsAny<Action<ulong, ulong>>())).Callback<Action<ulong, ulong>>(o => observer = o);

            GetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0, variable.Id)).Returns(variable);
            node.Inputs[0].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0UL, 99UL);

            // THEN
            Assert.AreEqual(variable.Type, node.Outputs[0].Type);
            Assert.AreEqual((0UL, variable.Id), node.Inputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, two variable A and B. The node listens to the variable A, then to the variable B
        /// 
        /// WHEN : the variable A is modified
        /// 
        /// THEN : the node is not modified.
        /// </summary>
        [Test]
        public void ListenToLocalVariable_SetNewVariable()
        {
            // GIVEN
            GetVariableNode node = new(this.graphControllerMock.Object);

            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            GraphVariable variable2 = new()
            {
                Id = 3,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(DEFAULT_GRAPH_ID, variable.Id)).Returns(variable);
            this.controllerMock.Setup(c => c.GetVariable(DEFAULT_GRAPH_ID, variable2.Id)).Returns(variable2);

            ulong graphId = DEFAULT_GRAPH_ID;
            node.Inputs[0].Trigger((graphId, variable.Id));
            node.Inputs[0].Trigger((graphId, variable2.Id));

            // WHEN
            this.graphControllerMock.Raise(m => m.OnLocalVariableChanged += null, variable.Id, "Test");

            // THEN
            Assert.IsNull(node.Outputs[0].Value);
        }

        /// <summary>
        /// GIVEN : a node, a variable. The node listens to the variable and then is deleted
        /// 
        /// WHEN : the variable A is modified
        /// 
        /// THEN : the node is not modified.
        /// </summary>
        [Test]
        public void OnDelete()
        {
            // GIVEN
            GetVariableNode node = new(this.graphControllerMock.Object);

            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(DEFAULT_GRAPH_ID, variable.Id)).Returns(variable);

            ulong graphId = DEFAULT_GRAPH_ID;
            node.Inputs[0].Trigger((graphId, variable.Id));
            node.OnDelete();

            // WHEN
            this.graphControllerMock.Raise(m => m.OnLocalVariableChanged += null, variable.Id, "Test");

            // THEN
            Assert.IsNull(node.Outputs[0].Value);
        }
    }
}
