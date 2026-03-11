
using Intraverse.EventModule.Common;
using Moq;
using NUnit.Framework;
using System;

namespace Common
{
    [TestOf(typeof(EventModuleController))]

    public class Test_EventModuleController
    {
        [SetUp]
        public void SetUp()
        {
            EventModuleController.SetController(null);
        }

        [TearDown]
        public void TearDown()
        {
            EventModuleController.SetController(null);
        }

        [Test]
        public void SetController()
        {
            // GIVEN
            Mock<IInternalEventController> mockController = new();

            // WHEN
            EventModuleController.SetController(mockController.Object);

            // THEN
            Assert.AreEqual(mockController.Object, EventModuleController.Controller);
        }

        [Test]
        public void SetController_AlreadySet()
        {
            // GIVEN
            Mock<IInternalEventController> mockController = new();
            EventModuleController.SetController(mockController.Object);

            // WHEN
            TestDelegate action = () => EventModuleController.SetController(new Mock<IInternalEventController>().Object);

            // THEN
            Assert.Throws<InvalidOperationException>(action);
        }
    }
}