using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Intraverse.Back.Component;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace Intraverse.Tests.Back.Component
{
    [TestOf(typeof(ComponentProvider))]
    public class Test_ComponentProvider : AbstractIntraverseBackTester
    {
        private class FooComponent : AbstractComponent
        {
            public override AbstractComponentMessage GetInformation() => throw new System.NotImplementedException();
            public override bool IsCompatibleWith(AbstractComponent otherComponent) => throw new System.NotImplementedException();
            public override void ReceiveMessage(AbstractComponentMessage message) => throw new System.NotImplementedException();
            protected override AbstractComponent Clone_CreateEmptyComponent() => throw new System.NotImplementedException();
        }

        private class BarComponent : AbstractGenericComponent
        {
            public BarComponent(IIntraverseLogger logger) : base(logger)
            {
            }
        }

        private class ConversionModule : IComponentProvider.IComponentConversionModule
        {
            public IReadOnlyDictionary<string, Type> ConvertComponentTypes()
            {
                return new Dictionary<string, Type>()
                {
                    { typeof(FooComponent).FullName, typeof(BarComponent) }
                };
            }
        }

        #region GetComponentFromTypeName

        [Test]
        public void GetComponentFromTypeName_ComponentExists_ReturnsComponent()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);

            // WHEN
            AbstractComponent component = provider.GetComponentFromTypeName(typeof(FooComponent).FullName);

            // THEN
            Assert.IsNotNull(component);
            Assert.AreEqual(typeof(FooComponent), component.GetType());
        }

        [Test]
        public void GetGenericComponentFromTypeName_ComponentExists_ReturnsComponent()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);

            // WHEN
            AbstractComponent component = provider.GetComponentFromTypeName(typeof(BarComponent).FullName);

            // THEN
            Assert.IsNotNull(component);
            Assert.AreEqual(typeof(BarComponent), component.GetType());
        }

        [Test]
        public void GetComponentFromTypeName_ComponentDontExist_ReturnsNull()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);

            // WHEN
            AbstractComponent component = provider.GetComponentFromTypeName("component.not.valid");

            // THEN
            Assert.IsNull(component);
        }

        #endregion

        #region AddConversionModule

        [Test]
        public void AddConversionModule_ConvertComponentTypes_ComponentTypeConverted()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);
            var module = new ConversionModule();
            provider.AddConversionModule(module);

            // WHEN
            AbstractComponent component = provider.GetComponentFromTypeName(typeof(FooComponent).FullName);

            // THEN
            Assert.IsNotNull(component);
            Assert.AreEqual(typeof(BarComponent), component.GetType());
        }

        [Test]
        public void AddConversionModule_DontConvertComponentTypes_ComponentTypeConverted()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);
            var module = new ConversionModule();
            provider.AddConversionModule(module);

            // WHEN
            AbstractComponent component = provider.GetComponentFromTypeName(typeof(BarComponent).FullName);

            // THEN
            Assert.IsNotNull(component);
            Assert.AreEqual(typeof(BarComponent), component.GetType());
        }

        #endregion

        #region RemoveConversionModule

        [Test]
        public void RemoveConversionModule_ConvertComponentTypes_ComponentTypeConverted()
        {
            // GIVEN
            var provider = new ComponentProvider(this.loggerMock.Object);
            var module = new ConversionModule();
            provider.AddConversionModule(module);

            // WHEN
            provider.RemoveConversionModule(module);
            AbstractComponent component = provider.GetComponentFromTypeName(typeof(FooComponent).FullName);

            // THEN
            Assert.IsNotNull(component);
            Assert.AreEqual(typeof(FooComponent), component.GetType());
        }

        #endregion
    }
}
