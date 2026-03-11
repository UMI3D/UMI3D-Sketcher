using DigitalTwinMaker;
using Gfi.Utils.Json;
using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Intraverse.GraphEditor.Implementation.Controller;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Intraverse.Tests.GraphEditorImplementation.Controller
{
    [TestOf(typeof(GraphVariableParametersManager))]
    public class Test_GraphVariableParametersManager
    {
        #region Setup

        private List<ObjectSerializerModule> modules;

        private Mock<IParametersManager> parametersManagerMock;

        private Mock<IGenericLogger> loggerMock;

        private Mock<IEventController> eventControllerMock;

        private Mock<IGraphEditorController> graphEditorControllerMock;

        private Mock<IFilesService> fileServiceMock;

        [SetUp]
        public void Setup()
        {

            this.parametersManagerMock = new();
            this.loggerMock = new();
            this.eventControllerMock = new();
            this.graphEditorControllerMock = new();
            this.fileServiceMock = new();
            this.modules = new()
            {
                new BaseObjectSerializerModule(),
                new EnumSerializerModule(),
                new GraphEntitySerializerModule(this.loggerMock.Object, this.eventControllerMock.Object, this.fileServiceMock.Object)
            };

            foreach (ObjectSerializerModule module in this.modules)
            {
                ObjectSerializer.AddModule(module);
            }
        }

        [TearDown]
        public void TearDown()
        {
            foreach (ObjectSerializerModule module in this.modules)
            {
                ObjectSerializer.RemoveModule(module);
            }
        }

        #endregion

        #region SetVariable

        /// <summary>
        /// GIVEN : a variable which is defined as a launch parameter
        /// 
        /// WHEN : the variable is registered to the manager
        /// 
        /// THEN : a parameter is created and when the parameter is updated the variable is notified.
        /// 
        /// </summary>
        [Test]
        public void SetVariable_LaunchingParameter()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            GraphVariable variable = new() { Id = 1, IsLaunchParameter = true, Type = typeof(int).AssemblyQualifiedName };

            // WHEN
            manager.SetVariable(variable);

            // THEN
            Assert.IsNotNull(manager.Parameters[variable.Id]);
            this.parametersManagerMock.Verify(p => p.AddRequiredParameter(It.IsAny<Parameter>()), Times.Once);

            Parameter parameter = manager.Parameters[variable.Id].parameter;
            int newValue = 14;
            JSONObject json = new();
            json.AddField("name", string.Empty);
            json.AddField("value", newValue.ToString());
            parameter?.update(new StringParameterValue(json));
            parameter?.callback(new StringParameterValue(json));
            this.graphEditorControllerMock.Verify(c => c.GlobalVariableChanged(variable.Id, newValue), Times.Exactly(2));
        }

        /// <summary>
        /// GIVEN : a variable which is not defined as a launch parameter
        /// 
        /// WHEN : the variable is registered to the manager
        /// 
        /// THEN : a parameter not is created
        /// 
        /// </summary>
        [Test]
        public void SetVariable_NonLaunchingParameter()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            GraphVariable variable = new() { Id = 1, IsLaunchParameter = false };

            // WHEN
            manager.SetVariable(variable);

            // THEN
            Assert.IsFalse(manager.Parameters.ContainsKey(variable.Id));
            this.parametersManagerMock.Verify(p => p.AddRequiredParameter(It.IsAny<Parameter>()), Times.Never);
        }

        /// <summary>
        /// GIVEN :
        /// 
        /// WHEN : a null variable is registered to the manager
        /// 
        /// THEN : an exception is thrown
        /// 
        /// </summary>
        [Test]
        public void SetVariable_NullVariable()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            // WHEN
            TestDelegate action = () => manager.SetVariable(null);

            // THEN
            Assert.Throws<ArgumentException>(action);
        }

        /// <summary>
        /// GIVEN : a variable which is defined as a launch parameter and registered to the manager
        /// 
        /// WHEN : the variable is no longer a launching parameter
        /// 
        /// THEN : the parameter is deleted
        /// 
        /// </summary>
        [Test]
        public void UpdateVariable_NoLongerLaunchingParameter()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            GraphVariable variable = new() { Id = 1, IsLaunchParameter = true, Type = typeof(int).AssemblyQualifiedName };
            manager.SetVariable(variable);
            Parameter parameter = manager.Parameters[variable.Id].parameter;

            // WHEN
            GraphVariable newVariable = new(variable)
            {
                IsLaunchParameter = false
            };
            manager.SetVariable(newVariable);

            // THEN
            Assert.IsFalse(manager.Parameters.ContainsKey(variable.Id));
            this.parametersManagerMock.Verify(p => p.RemoveRequiredParameter(It.IsAny<Parameter>()), Times.Once);

            int newValue = 14;
            JSONObject json = new();
            json.AddField("name", string.Empty);
            json.AddField("value", newValue.ToString());
            Assert.IsNull(parameter.callback);
            Assert.IsNull(parameter.update);
            this.graphEditorControllerMock.Verify(c => c.GlobalVariableChanged(variable.Id, newValue), Times.Never);
        }

        /// <summary>
        /// GIVEN : a variable which is defined as a launch parameter and registered to the manager
        /// 
        /// WHEN : the variable name is modified
        /// 
        /// THEN : the parameter name is modified
        /// 
        /// </summary>
        [Test]
        public void UpdateVariable_Name()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            GraphVariable variable = new() { Id = 1, IsLaunchParameter = true, Type = typeof(int).AssemblyQualifiedName };
            manager.SetVariable(variable);

            // WHEN
            GraphVariable newVariable = new(variable)
            {
                Name = "New name"
            };
            manager.SetVariable(newVariable);

            // THEN
            Assert.IsTrue(manager.Parameters.ContainsKey(variable.Id));
            this.parametersManagerMock.Verify(p => p.RemoveRequiredParameter(It.IsAny<Parameter>()), Times.Never);
            this.parametersManagerMock.Verify(p => p.AddRequiredParameter(It.IsAny<Parameter>()), Times.Once);

            Parameter parameter = manager.Parameters[variable.Id].parameter;
            Assert.AreEqual(newVariable.Name, parameter.name);
            int newValue = 14;
            JSONObject json = new();
            json.AddField("name", string.Empty);
            json.AddField("value", newValue.ToString());
            parameter?.update(new StringParameterValue(json));
            parameter?.callback(new StringParameterValue(json));
            this.graphEditorControllerMock.Verify(c => c.GlobalVariableChanged(variable.Id, newValue), Times.Exactly(2));
        }

        #endregion

        #region Reset

        [Test]
        public void Reset()
        {
            // GIVEN
            GraphVariableParametersManager manager = new(this.loggerMock.Object,
                this.graphEditorControllerMock.Object,
                this.parametersManagerMock.Object);

            ulong count = 10UL;
            for (ulong i = 0; i < count; i++)
            {
                GraphVariable variable = new() { Id = i + 1, IsLaunchParameter = true, Type = typeof(int).AssemblyQualifiedName };
                manager.SetVariable(variable);
            }

            // WHEN
            manager.Reset();
            this.parametersManagerMock.Verify(p => p.RemoveRequiredParameter(It.IsAny<Parameter>()), Times.Exactly((int)count));
        }

        #endregion
    }
}