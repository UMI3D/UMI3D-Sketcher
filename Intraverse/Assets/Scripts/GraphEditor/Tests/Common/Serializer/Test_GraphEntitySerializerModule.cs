using Intraverse.Common.Logging;
using Intraverse.Common.Services;
using Intraverse.EventModule.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Common.Serializer;
using Moq;
using NUnit.Framework;

namespace Common.Serializer
{
    [TestOf(typeof(GraphEntitySerializerModule))]
    public class Test_GraphEntitySerializerModule
    {
        private GraphEntitySerializerModule module;
        private Mock<IGenericLogger> mockLogger;
        private Mock<IEventController> mockEventController;
        private Mock<IFilesService> mockFileService;

        [SetUp]
        public void SetUp()
        {
            this.mockLogger = new();
            this.mockEventController = new();
            this.mockFileService = new();

            this.module = new GraphEntitySerializerModule(this.mockLogger.Object, this.mockEventController.Object, this.mockFileService.Object);
        }

        [Test]
        public void CanHandle_NotSupportedType()
        {
            Assert.IsFalse(this.module.CanHandle(typeof(string)));
        }

        [Test]
        public void Deserialize_NotSupportedType()
        {
            Assert.IsNull(this.module.Deserialize(typeof(string), ""));
        }

        #region (ulong, ulong)

        [Test]
        public void CanHandle_UlongUlong()
        {
            Assert.IsTrue(this.module.CanHandle(typeof((ulong, ulong))));
        }

        [Test]
        public void Serialize_Deserialized_UlongUlong()
        {
            // GIVEN
            (ulong, ulong) value = (123UL, 456UL);

            // WHEN
            this.module.Serialize(value, out string serializedValue);

            // THEN
            Assert.AreEqual("123;456", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof((ulong, ulong)), serializedValue);

            // THEN
            Assert.AreEqual(value, deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_UlongUlong_Null()
        {
            // GIVEN
            string serializedValue = null;

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof((ulong, ulong)), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_UlongUlong_NotFormatted()
        {
            // GIVEN
            string serializedValue = "invalid_value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof((ulong, ulong)), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Deserialize_Invalid_UlongUlong_NotANumber()
        {
            // GIVEN
            string serializedValue = "invalid;value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof((ulong, ulong)), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region GraphFunction

        [Test]
        public void CanHandle_Function()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(GraphFunction)));
        }

        [Test]
        public void Serialize_Deserialized_Function()
        {
            // GIVEN
            (ulong graphId, ulong fctId) value = (123UL, 456UL);

            // WHEN
            this.module.Serialize(value, out string serializedValue);

            // THEN
            Assert.AreEqual("123;456", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphFunction), serializedValue);

            // THEN
            Assert.AreEqual(value, deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_Function_NotFormatted()
        {
            // GIVEN
            string serializedValue = "invalid_value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphFunction), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Deserialize_Invalid_Function_NotANumber()
        {
            // GIVEN
            string serializedValue = "invalid;value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphFunction), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region GraphVariable

        [Test]
        public void CanHandle_Variable()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(GraphVariable)));
        }

        [Test]
        public void Serialize_Deserialized_Variable()
        {
            // GIVEN
            (ulong graphId, ulong varId) value = (123UL, 456UL);

            // WHEN
            this.module.Serialize(value, out string serializedValue);

            // THEN
            Assert.AreEqual("123;456", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphVariable), serializedValue);

            // THEN
            Assert.AreEqual(value, deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_Variable_NotFormatted()
        {
            // GIVEN
            string serializedValue = "invalid_value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphVariable), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        [Test]
        public void Deserialize_Invalid_Variable_NotANumber()
        {
            // GIVEN
            string serializedValue = "invalid;value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(GraphVariable), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Graph

        [Test]
        public void CanHandle_Graph()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(Graph)));
        }

        [Test]
        public void Serialize_Deserialized_Graph()
        {
            // GIVEN
            Graph graph = new() { Id = 123UL };

            // WHEN
            this.module.Serialize(graph, out string serializedValue);

            // THEN
            Assert.AreEqual("123", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(Graph), serializedValue);

            // THEN
            Assert.AreEqual(graph.Id, deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_Graph_Null()
        {
            // GIVEN
            string serializedValue = null;

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(Graph), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_Graph_NotNumber()
        {
            // GIVEN
            string serializedValue = "invalid_value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(Graph), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Event

        [Test]
        public void CanHandle_IntraverseEvent()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(IntraverseEvent)));
        }

        [Test]
        public void Serialize_Deserialized_IntraverseEvent()
        {
            // GIVEN
            IntraverseEvent ev = new() { Id = 123UL };
            this.mockEventController.Setup(m => m.GetEvent(ev.Id.Value)).Returns(ev);

            // WHEN
            this.module.Serialize(ev, out string serializedValue);

            // THEN
            Assert.AreEqual("123", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(IntraverseEvent), serializedValue);

            // THEN
            Assert.AreEqual(ev, deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_IntraverseEvent_Null()
        {
            // GIVEN
            string serializedValue = null;

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(IntraverseEvent), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
        }

        [Test]
        public void Deserialize_Invalid_IntraverseEvent_NotNumber()
        {
            // GIVEN
            string serializedValue = "invalid_value";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(IntraverseEvent), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region TriggerType

        [Test]
        public void CanHandle_TriggerType()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(TriggerType)));
        }

        [Test]
        public void Serialize_Deserialized_TriggerType()
        {
            // GIVEN
            TriggerType value = new();

            // WHEN
            this.module.Serialize(value, out string serializedValue);

            // THEN
            Assert.AreEqual("", serializedValue);

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(TriggerType), serializedValue);

            // THEN
            Assert.IsNull(deserializedValue);
        }

        #endregion

        #region RemoteGraphDescription

        [Test]
        public void CanHandle_RemoteGraphDescription()
        {
            Assert.IsTrue(this.module.CanHandle(typeof(RemoteGraphDescription)));
        }

        [Test]
        public void Serialize_Deserialized_RemoteGraphDescription()
        {
            // GIVEN
            RemoteGraphDescription description = new()
            {
                name = "TestGraph",
                id = "guid",
                inputs = new() {
                    new() { name = "Input1", type = "int", id = 1UL  },
                    new() { name = "Input2", type = "int", id = 2UL  },
                },
                outputs = new() {
                    new() { name = "Output1", type = "int", id = 3UL  },
                    new() { name = "Output2", type = "int", id = 4UL  },

                },
            };

            // WHEN
            this.module.Serialize(description, out string serializedValue);
            object deserializedValue = this.module.Deserialize(typeof(RemoteGraphDescription), serializedValue);

            // THEN
            RemoteGraphDescription res = deserializedValue as RemoteGraphDescription;
            Assert.IsNotNull(res);
            Assert.AreEqual(description.name, res.name);
            Assert.AreEqual(description.id, res.id);

            Assert.AreEqual(description.inputs.Count, res.inputs.Count);
            for (int i = 0; i < description.inputs.Count; i++)
            {
                Assert.AreEqual(description.inputs[i].name, res.inputs[i].name);
                Assert.AreEqual(description.inputs[i].type, res.inputs[i].type);
                Assert.AreEqual(description.inputs[i].id, res.inputs[i].id);
            }

            Assert.AreEqual(description.outputs.Count, res.outputs.Count);
            for (int i = 0; i < description.outputs.Count; i++)
            {
                Assert.AreEqual(description.outputs[i].name, res.outputs[i].name);
                Assert.AreEqual(description.outputs[i].type, res.outputs[i].type);
                Assert.AreEqual(description.outputs[i].id, res.outputs[i].id);
            }
        }

        [Test]
        public void Serialize_Deserialized_RemoteGraphDescription_NonValidData()
        {
            // GIVEN
            string data = " {?/%}";

            // WHEN
            object deserializedValue = this.module.Deserialize(typeof(RemoteGraphDescription), data);

            // THEN
            Assert.IsNull(deserializedValue);
            this.mockLogger.Verify(m => m.LogError(It.IsAny<string>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion
    }
}
