using DigitalTwinMaker;
using Moq;
using NUnit.Framework;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.Back
{
    public abstract class AbstractIntraverseBackTester
    {
        protected UMI3DEnvironment environmentFake;

        protected Mock<IUMI3DServer> serverMock;

        protected Mock<IIntraverseLogger> loggerMock;

        [SetUp]
        public virtual void Setup()
        {
            this.environmentFake = new GameObject("environment mock").AddComponent<UMI3DEnvironment>();
            _ = UMI3DEnvironment.Instance; // cannot always inject mock and init method is not always public

            this.serverMock = new();
            this.loggerMock = new();
        }

        [TearDown]
        public virtual void TearDown()
        {
            Object.DestroyImmediate(this.environmentFake.gameObject);
        }
    }
}
