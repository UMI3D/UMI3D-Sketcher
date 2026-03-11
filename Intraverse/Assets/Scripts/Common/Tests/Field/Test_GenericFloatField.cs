using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericFloatField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericFloatField with a single float.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void FloatField_SingleValue()
        {
            GenericFloatField floatField = new();
            floatField.SetValueWithoutNotify(4.0f);

            Assert.IsTrue(floatField.IsValueDefined);
            Assert.AreEqual(4.0f, floatField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericFloatField with a list of different float.
        /// 
        /// Expected : field value is not defined and its value is equal to IMultiValueField<float>.UNKNOWN_VALUE_NUMBER_FIELD.
        /// </summary>
        [Test]
        public void FloatField_MultipleValueDifferent()
        {
            List<float> values = new() { 6f, 363.7f, 727.3f, 15f };
            GenericFloatField floatField = new();
            floatField.SetValueWithoutNotify(values);

            Assert.IsFalse(floatField.IsValueDefined);
            Assert.AreEqual(IMultiValueField<float>.UNKNOWN_VALUE_NUMBER_FIELD, floatField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericFloatField with a list of same float.
        /// 
        /// Expected : field value is defined and its value is equal to this same float.
        /// </summary>
        /// 
        [Test]
        public void FloatField_MultipleValueEqual()
        {
            List<float> values = new() { 6f, 6f, 6f, 6f, };
            GenericFloatField floatField = new();
            floatField.SetValueWithoutNotify(values);

            Assert.IsTrue(floatField.IsValueDefined);
            Assert.AreEqual(6f, floatField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericFloatField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void FloatField_NullValue()
        {
            GenericFloatField floatField = new();
            Assert.Throws<NullValuesException>(() => floatField.SetValueWithoutNotify(null));
        }
    }
}
