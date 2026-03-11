using DigitalTwinMaker;
using Intraverse.Back.Component;
using Intraverse.Common.Serialization;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Tests.Back.Component
{
    [TestOf(typeof(AbstractGenericComponent))]
    public partial class Test_GenericComponent
    {
        private class TestComponent : AbstractGenericComponent
        {
            public ulong LongAndPositive { get; set; } = 1994;

            public Vector3 Aim { get; set; } = new Vector3(17, 11, 94);

            public Color OutOfSpace { get; set; } = Color.red;

            public TestComponent(IIntraverseLogger logger) : base(logger)
            {
            }

            [ComponentAction("Action")]
            public void Action() => this.logger.Log("Action");

            [ComponentAction("ActionException")]
            private void ActionException() => throw new System.Exception();
        }

        private Mock<IIntraverseLogger> loggerMock;

        public static List<ObjectSerializerModule> modules;

        [SetUp]
        public void SetUp() => this.loggerMock = new Mock<IIntraverseLogger>();

        [OneTimeSetUp]
        public void OnTimeSetUp()
        {
            modules = new()
            {
                new BaseObjectSerializerModule(),
                new EnumSerializerModule()
            };

            foreach (ObjectSerializerModule module in modules)
                ObjectSerializer.AddModule(module);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            foreach (ObjectSerializerModule module in modules)
                ObjectSerializer.RemoveModule(module);

            modules.Clear();
        }
    }
}

