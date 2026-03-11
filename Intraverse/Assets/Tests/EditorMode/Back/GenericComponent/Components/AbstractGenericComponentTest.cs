using DigitalTwinMaker;
using Moq;
using NUnit.Framework;

namespace Intraverse.Tests.Back.Component
{
    public class AbstractGenericComponentTest
    {
        protected Mock<IIntraverseLogger> loggerMock;

        [SetUp]
        public virtual void SetUp()
        {
            this.loggerMock = new();
        }

        [TearDown]
        public virtual void TearDown()
        {
        }
    }
}
