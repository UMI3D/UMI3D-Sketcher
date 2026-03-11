using Intraverse.Common.Commands.Component;
using Moq;
using NUnit.Framework;

namespace Intraverse.Tests.Back.Component
{
    public partial class Test_GenericComponent
    {
        #region Execute Action

        [Test]
        public void ExecuteAction_Public_Valid()
        {
            // GIVEN
            TestComponent component = new(this.loggerMock.Object);

            // WHEN
            ExecuteGenericComponentActionMessage executeMessage = new() { actionName = nameof(TestComponent.Action) };
            TestDelegate action = () => component.ReceiveMessage(executeMessage);

            // THEN
            Assert.DoesNotThrow(action);
            this.loggerMock.Verify(l => l.Log(It.IsAny<string>(), It.IsAny<bool>()));
        }

        [Test]
        public void ExecuteAction_NotValid_NonExistingAction()
        {
            // GIVEN
            TestComponent component = new(this.loggerMock.Object);

            // WHEN
            ExecuteGenericComponentActionMessage executeMessage = new() { actionName = "NonExistingMethod" };
            TestDelegate action = () => component.ReceiveMessage(executeMessage);

            // THEN
            Assert.DoesNotThrow(action);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), true));
        }

        [Test]
        public void ExecuteAction_Private_Valid_ThrowException()
        {
            // GIVEN
            TestComponent component = new(this.loggerMock.Object);

            // WHEN
            ExecuteGenericComponentActionMessage executeMessage = new() { actionName = "ActionException" };
            TestDelegate action = () => component.ReceiveMessage(executeMessage);

            // THEN
            Assert.DoesNotThrow(action);
            this.loggerMock.Verify(l => l.LogError(It.IsAny<string>(), true));
        }

        #endregion
    }
}
