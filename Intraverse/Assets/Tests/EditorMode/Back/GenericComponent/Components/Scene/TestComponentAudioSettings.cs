using NUnit.Framework;

namespace Intraverse.Tests.Back.Component
{
    [TestOf(typeof(ComponentAudioSettings))]
    public class TestComponentAudioSettings : AbstractGenericComponentTest
    {
        [Test]
        public void DefaultValues()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            Assert.AreEqual(ComponentAudioSettings.DEFAULT_SPATIALIZED, component.Spatialized);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_END_FADING, component.EndFadingDistance);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_START_FADING, component.StartFadingDistance);
        }

        [Test]
        public void SetSpatialized()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;

            Assert.IsTrue(component.Spatialized);
        }

        [Test]
        public void SetSpatialized_Not()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = false;

            Assert.IsFalse(component.Spatialized);
        }

        [Test]
        public void SetFadingDistances()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;
            component.StartFadingDistance = 5f;
            component.EndFadingDistance = 10f;

            Assert.IsTrue(component.Spatialized);
            Assert.AreEqual(5f, component.StartFadingDistance);
            Assert.AreEqual(10f, component.EndFadingDistance);
        }

        [Test]
        public void SetFadingDistances_StartGreaterThanEnd()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;
            component.StartFadingDistance = ComponentAudioSettings.DEFAULT_END_FADING + 1;

            Assert.IsTrue(component.Spatialized);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_END_FADING, component.StartFadingDistance);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_END_FADING, component.EndFadingDistance);
        }

        [Test]
        public void SetFadingDistances_EndLowerThanEnd()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;

            component.EndFadingDistance = ComponentAudioSettings.DEFAULT_START_FADING - 1;

            Assert.IsTrue(component.Spatialized);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_START_FADING, component.StartFadingDistance);
            Assert.AreEqual(ComponentAudioSettings.DEFAULT_START_FADING, component.EndFadingDistance);
        }

        [Test]
        public void SetFadingDistances_NegativeDistances()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;

            component.StartFadingDistance = -5f;
            component.EndFadingDistance = -4f;

            Assert.IsTrue(component.Spatialized);
            Assert.AreEqual(0f, component.StartFadingDistance);
            Assert.AreEqual(0f, component.EndFadingDistance);
        }

        [Test]
        public void SetDebug()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Debug = true;
            Assert.IsTrue(component.Debug);
        }

        [Test]
        public void SetDebug_Not()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Debug = false;
            Assert.IsFalse(component.Debug);
        }

        [Test]
        public void SetSpatialized_Not_ResetDebug()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.Spatialized = true;
            component.Debug = true;
            component.DebugPlayMode = true;
            component.Spatialized = false;

            Assert.IsFalse(component.Spatialized);
            Assert.IsFalse(component.Debug);
            Assert.IsFalse(component.DebugPlayMode);
        }

        [Test]
        public void SetDebugPlayMode()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.DebugPlayMode = true;
            Assert.IsTrue(component.DebugPlayMode);
        }

        [Test]
        public void SetDebugPlayMode_Not()
        {
            ComponentAudioSettings component = new(this.loggerMock.Object);

            component.DebugPlayMode = false;
            Assert.IsFalse(component.DebugPlayMode);
        }
    }
}
