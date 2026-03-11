using Intraverse.Common.Logging;
using Intraverse.Common.Serialization;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Serializer;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Intraverse.GraphEditor.TestUtils
{
    public abstract class AbstractGraphTester
    {
        protected Mock<IGenericLogger> loggerMock;

        protected Mock<IInternalEventController> eventModuleControllerMock;
        protected Mock<IFilesService> fileServiceMock;

        private List<GraphObjectConverterModule> modules = new();

        private List<ObjectSerializerModule> serializerModules = new();

        [SetUp]
        public virtual void SetUp()
        {
            this.loggerMock = new Mock<IGenericLogger>();

            this.eventModuleControllerMock = new Mock<IInternalEventController>();
            this.eventModuleControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
            this.eventModuleControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
            this.eventModuleControllerMock.SetupAdd(m => m.OnEventUpdated += It.IsAny<Action<IntraverseEvent>>()).Verifiable();
            this.eventModuleControllerMock.SetupRemove(m => m.OnEventUpdated -= It.IsAny<Action<IntraverseEvent>>()).Verifiable();
            this.eventModuleControllerMock.SetupAdd(m => m.OnEventRemoved += It.IsAny<Action<ulong>>()).Verifiable();
            this.eventModuleControllerMock.SetupRemove(m => m.OnEventRemoved -= It.IsAny<Action<ulong>>()).Verifiable();
            this.eventModuleControllerMock.SetupAdd(m => m.OnCollectionChanged += It.IsAny<Action>()).Verifiable();
            this.eventModuleControllerMock.SetupRemove(m => m.OnCollectionChanged -= It.IsAny<Action>()).Verifiable();

            this.fileServiceMock = new Mock<IFilesService>();

            this.serializerModules = new()
            {
                new BaseObjectSerializerModule(),
                new GraphEntitySerializerModule(
                    this.loggerMock.Object,
                    this.eventModuleControllerMock.Object,
                    this.fileServiceMock.Object
                    ),
                new EnumSerializerModule()
            };

            foreach (ObjectSerializerModule module in this.serializerModules)
                ObjectSerializer.AddModule(module);
        }

        [OneTimeSetUp]
        public virtual void OneTimeSetUp()
        {
            this.modules.Add(new IntConverterModule());
            this.modules.Add(new FloatConverterModule());
            this.modules.Add(new Vector2ConverterModule());
            this.modules.Add(new Vector3ConverterModule());
            this.modules.Add(new Vector4ConverterModule());
            this.modules.Add(new QuaternionConverterModule());
            this.modules.Add(new ColorConverterModule());
            this.modules.Add(new BoolConverterModule());

            foreach (GraphObjectConverterModule module in this.modules)
            {
                GraphObjectConverter.AddModule(module);
            }
        }

        [TearDown]
        public virtual void TearDown()
        {
            foreach (ObjectSerializerModule module in this.serializerModules)
                ObjectSerializer.RemoveModule(module);

            this.serializerModules.Clear();
        }

        [OneTimeTearDown]
        public virtual void OneTimeTearDown()
        {
            foreach (GraphObjectConverterModule module in this.modules)
            {
                GraphObjectConverter.RemoveModule(module);
            }

            this.modules.Clear();
        }
    }
}
