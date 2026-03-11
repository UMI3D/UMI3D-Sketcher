#if UNITY_REFERENCES
using Intraverse.Common.Commands.Component;
using Intraverse.Common.GenericUIElement.CustomElement;
using Intraverse.Common.Serialization;
using NUnit.Framework;
using UnityEngine;

namespace Intraverse.Tests.Back.Component
{
    public partial class Test_GenericComponent
    {
        /// <summary>
        /// GIVEN : a default component
        /// 
        /// WHEN : send a message to set TestComponent.LongAndPositive value to 2100.
        /// 
        /// THEN : TestComponent.LongAndPositive is equals to 2100.
        /// </summary>
        [Test]
        public void SetUlong()
        {
            TestComponent component = new(this.loggerMock.Object);

            component.ReceiveMessage(new SetGenericComponentPropertyMessage()
            {
                PropertyName = nameof(TestComponent.LongAndPositive),
                NewValue = (ulong)2100
            });
            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(ObjectSerializer.Serialize((ulong)2100), message.properties[nameof(TestComponent.LongAndPositive)].SerializedValue);
        }

        /// <summary>
        /// GIVEN : a default component
        /// 
        /// WHEN : send a message to set TestComponent.LongAndPositive value to -2.
        /// 
        /// THEN : TestComponent.LongAndPositive is equals to 1994 because -2 is not valid.
        /// </summary>
        [Test]
        public void SetUlongNonValid()
        {
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error, "Impossible to set component property LongAndPositive");
            UnityEngine.TestTools.LogAssert.Expect(LogType.Exception, "ArgumentException: Object of type 'System.Int32' cannot be converted to type 'System.UInt64'.");

            TestComponent component = new(this.loggerMock.Object);

            component.ReceiveMessage(new SetGenericComponentPropertyMessage()
            {
                PropertyName = nameof(TestComponent.LongAndPositive),
                NewValue = -2
            });
            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(ObjectSerializer.Serialize((ulong)1994),
                message.properties[nameof(TestComponent.LongAndPositive)].SerializedValue);
        }

        /// <summary>
        /// GIVEN : a default component
        /// 
        /// WHEN : send a message to set TestComponent.LongAndPositive value to (37, 14, 0).
        /// 
        /// THEN : TestComponent.LongAndPositive is equals to (37, 14, 0).
        /// </summary>
        [Test]
        public void SetVector3Field()
        {
            Vector3 newValue = new(37, 14, 0);

            TestComponent component = new(this.loggerMock.Object);

            component.ReceiveMessage(new SetGenericComponentPropertyMessage()
            {
                PropertyName = nameof(TestComponent.Aim),
                NewValue = newValue
            });
            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(ObjectSerializer.Serialize(newValue),
                message.properties[nameof(TestComponent.Aim)].SerializedValue);
        }

        /// <summary>
        /// GIVEN : a default component
        /// 
        /// WHEN : send a message to set TestComponent.LongAndPositive value to (undefined, 14, undefined).
        /// 
        /// THEN : TestComponent.LongAndPositive is equals to (17, 14, 94).
        /// </summary>
        [Test]
        public void SetVector3Field_UndefinedComponents()
        {
            Vector3 newValue = new(IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 14, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD);
            Vector3 expectedValue = new(17, 14, 94);

            TestComponent component = new(this.loggerMock.Object);

            component.ReceiveMessage(new SetGenericComponentPropertyMessage()
            {
                PropertyName = nameof(TestComponent.Aim),
                NewValue = newValue
            });
            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(ObjectSerializer.Serialize(expectedValue),
                message.properties[nameof(TestComponent.Aim)].SerializedValue);
        }

        /// <summary>
        /// GIVEN : a default component
        /// 
        /// WHEN : send a message to set TestComponent.LongAndPositive value to (37, 14, 0).
        /// 
        /// THEN : TestComponent.LongAndPositive is equals to (37, 14, 0).
        /// </summary>
        [Test]
        public void SetColor()
        {
            Color newValue = Color.green;

            TestComponent component = new(this.loggerMock.Object);

            component.ReceiveMessage(new SetGenericComponentPropertyMessage()
            {
                PropertyName = nameof(TestComponent.OutOfSpace),
                NewValue = newValue
            });
            var message = component.GetInformation() as InformationGenericComponentMessage;

            Assert.IsNotNull(message);
            Assert.AreEqual(ObjectSerializer.Serialize(newValue),
                message.properties[nameof(TestComponent.OutOfSpace)].SerializedValue);
        }
    }
}
#endif