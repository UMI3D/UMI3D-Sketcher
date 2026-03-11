using Intraverse.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Variable;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System;

namespace Controller.Node.Variable
{
    [TestOf(typeof(SetVariableNode))]
    public class Test_SetVariableNode : AbstractNodeTester
    {
        #region Set Variable

        /// <summary>
        /// GIVEN : a node, a variable.
        /// 
        /// WHEN : the node listens to the variable.
        /// 
        /// THEN : the node inputs and outputs are modified to match the variable type.
        /// </summary>
        [Test]
        public void SetVariable()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);

            // WHEN
            node.Inputs[1].Trigger((0UL, variable.Id));

            // THEN
            Assert.AreEqual(variable.Type, node.Inputs[2].Type);
            Assert.AreEqual(variable.Type, node.Outputs[1].Type);
        }

        /// <summary>
        /// GIVEN : a node, a variable of type trigger.
        /// 
        /// WHEN : the node listens to the variable.
        /// 
        /// THEN : the node outputs are deleted.
        /// </summary>
        [Test]
        public void SetVariable_Trigger()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(TriggerType).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);

            // WHEN
            node.Inputs[1].Trigger((0UL, variable.Id));

            // THEN
            Assert.AreEqual(2, node.Inputs.Count);
            Assert.AreEqual(0, node.Outputs.Count);
        }

        /// <summary>
        /// GIVEN : a node, a variable and the node listens to the variable.
        /// 
        /// WHEN : the variable type changes.
        /// 
        /// THEN : the node inputs and outputs are modified to match the variable type.
        /// </summary>
        [Test]
        public void SetVariable_TypeChange()
        {
            // GIVEN
            Action<ulong, ulong, string> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableTypeChanged(It.IsAny<Action<ulong, ulong, string>>())).Callback<Action<ulong, ulong, string>>(o => observer = o);

            // Set variable
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);
            node.Inputs[1].Trigger((0UL, variable.Id));

            // Create links
            node.Inputs[2].Links.Add(new() { From = 2 });
            node.Outputs[1].Links.Add(new() { To = 3 });
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, new GraphAnchor() { Type = typeof(string).AssemblyQualifiedName });
            entities.Register(3, new GraphAnchor() { Type = typeof(string).AssemblyQualifiedName });
            this.graphControllerMock.Setup(g => g.Entities).Returns(entities);

            // WHEN
            observer.Invoke(0UL, variable.Id, typeof(int).AssemblyQualifiedName);

            // THEN
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(int).AssemblyQualifiedName, node.Outputs[1].Type);
            this.graphControllerMock.Verify(g => g.DeleteLink(It.IsAny<ulong>()), Times.Exactly(2));
        }

        /// <summary>
        /// GIVEN : a node, two variables A and B and the node listens to the variable A.
        /// 
        /// WHEN : the variable B type changes.
        /// 
        /// THEN : the node is not modified.
        /// </summary>
        [Test]
        public void SetVariable_OtherTypeChange()
        {
            // GIVEN
            Action<ulong, ulong, string> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableTypeChanged(It.IsAny<Action<ulong, ulong, string>>())).Callback<Action<ulong, ulong, string>>(o => observer = o);

            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);
            node.Inputs[1].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0UL, 99UL, typeof(int).AssemblyQualifiedName);

            // THEN
            Assert.AreEqual(variable.Type, node.Inputs[2].Type);
            Assert.AreEqual(variable.Type, node.Outputs[1].Type);
        }

        /// <summary>
        /// GIVEN : a node, a variable and the node listens to the variable.
        /// 
        /// WHEN : the variable is deleted.
        /// 
        /// THEN : the node inputs and outputs are modified to be reset.
        /// </summary>
        [Test]
        public void SetVariable_Deleted()
        {
            // GIVEN
            Action<ulong, ulong> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableDeleted(It.IsAny<Action<ulong, ulong>>())).Callback<Action<ulong, ulong>>(o => observer = o);

            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);
            node.Inputs[1].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0UL, variable.Id);

            // THEN
            Assert.AreEqual(typeof(object).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(object).AssemblyQualifiedName, node.Outputs[1].Type);
            Assert.AreEqual((0UL, 0UL), node.Inputs[1].Value);
        }

        /// <summary>
        /// GIVEN : a node, two variables A and B and the node listens to the variable A.
        /// 
        /// WHEN : the variable B is deleted.
        /// 
        /// THEN : the node is not modified.
        /// </summary>
        [Test]
        public void SetVariable_OtherDeleted()
        {
            // GIVEN
            Action<ulong, ulong> observer = null;
            this.controllerMock.Setup(m => m.SubscribeOnVariableDeleted(It.IsAny<Action<ulong, ulong>>())).Callback<Action<ulong, ulong>>(o => observer = o);

            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            this.controllerMock.Setup(c => c.GetVariable(0L, variable.Id)).Returns(variable);
            node.Inputs[1].Trigger((0UL, variable.Id));

            // WHEN
            observer.Invoke(0UL, 99UL);

            // THEN
            Assert.AreEqual(variable.Type, node.Inputs[2].Type);
            Assert.AreEqual(variable.Type, node.Outputs[1].Type);
            Assert.AreEqual((0UL, variable.Id), node.Inputs[1].Value);
        }

        /// <summary>
        /// GIVEN : a node which listens to a value variable
        /// 
        /// WHEN : the node listens to a trigger variable
        /// 
        /// THEN : the node is correctly updated and links are removed
        /// </summary>
        [Test]
        public void UpdateVariable_Value_Trigger()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable valueVariable = new() { Id = 1, Type = typeof(int).AssemblyQualifiedName };
            this.controllerMock.Setup(c => c.GetVariable(0UL, valueVariable.Id)).Returns(valueVariable);
            GraphVariable triggerVariable = new() { Id = 2, Type = typeof(TriggerType).AssemblyQualifiedName };
            this.controllerMock.Setup(c => c.GetVariable(0UL, triggerVariable.Id)).Returns(triggerVariable);
            node.Inputs[1].Trigger((0UL, valueVariable.Id));
            node.Inputs[2].Id = 3;
            node.Inputs[2].Links.Add(new());
            for (int i = 0; i < node.Outputs.Count; i++)
            {
                node.Outputs[i].Id = (ulong)(3 + i);
                node.Outputs[i].Links.Add(new());
            }

            // WHEN
            node.Inputs[1].Trigger((0UL, triggerVariable.Id));

            // THEN
            Assert.AreEqual(2, node.Inputs.Count);
            Assert.AreEqual(0, node.Outputs.Count);
            this.graphControllerMock.Verify(g => g.Unregister(It.IsAny<ulong>()), Times.Exactly(3));
            this.controllerMock.Verify(c => c.DeleteLink(It.IsAny<ulong>(), It.IsAny<ulong>()), Times.Exactly(3));
        }

        /// <summary>
        /// GIVEN : a node which listens to a trigger variable
        /// 
        /// WHEN : the node listens to a value variable
        /// 
        /// THEN : the node is correctly updated and links are removed
        /// </summary>
        [Test]
        public void UpdateVariable_Trigger_Value()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable valueVariable = new() { Id = 1, Type = typeof(int).AssemblyQualifiedName };
            this.controllerMock.Setup(c => c.GetVariable(0UL, valueVariable.Id)).Returns(valueVariable);
            GraphVariable triggerVariable = new() { Id = 2, Type = typeof(TriggerType).AssemblyQualifiedName };
            this.controllerMock.Setup(c => c.GetVariable(0UL, triggerVariable.Id)).Returns(triggerVariable);
            node.Inputs[1].Trigger((0UL, triggerVariable.Id));

            // WHEN
            node.Inputs[1].Trigger((0UL, valueVariable.Id));

            // THEN
            Assert.AreEqual(3, node.Inputs.Count);
            Assert.AreEqual(2, node.Outputs.Count);
            this.graphControllerMock.Verify(g => g.RegisterEntity(It.IsAny<GraphEntity>(), false), Times.Exactly(3));
        }

        #endregion

        /// <summary>
        /// GIVEN : a node, a variable and the node listens to the variable.
        /// 
        /// WHEN : the node is triggered to set a new value
        /// 
        /// THEN : the new value is set
        /// </summary>
        [Test]
        public void Trigger()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);
            GraphVariable variable = new()
            {
                Id = 2,
                GraphVariableType = GraphVariableType.Variable,
                Type = typeof(string).AssemblyQualifiedName
            };
            ulong graphId = DEFAULT_GRAPH_ID;
            this.controllerMock.Setup(c => c.GetVariable(graphId, variable.Id)).Returns(variable);
            node.Inputs[1].Trigger((graphId, variable.Id));

            bool outputTriggered = false;
            node.Outputs[0].AddTriggerOutputListener(() => outputTriggered = true);

            // WHEN
            string newValue = "Test";
            node.Inputs[2].Trigger(newValue);
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.AreEqual(newValue, node.Outputs[1].Value);
            Assert.IsTrue(outputTriggered);
            this.graphControllerMock.Verify(g => g.VariableChanged(false, variable.Id, newValue));
        }

        /// <summary>
        /// GIVEN : a node.
        /// 
        /// WHEN : the node is deleted.
        /// 
        /// THEN : the node has unsubscribed to variable modification events.
        /// </summary>
        [Test]
        public void OnDelete()
        {
            // GIVEN
            SetVariableNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.OnDelete();

            // THEN
            this.controllerMock.Verify(c => c.UnSubscribeOnVariableTypeChanged(It.IsAny<Action<ulong, ulong, string>>()));
            this.controllerMock.Verify(c => c.UnSubscribeOnVariableDeleted(It.IsAny<Action<ulong, ulong>>()));
        }
    }
}
