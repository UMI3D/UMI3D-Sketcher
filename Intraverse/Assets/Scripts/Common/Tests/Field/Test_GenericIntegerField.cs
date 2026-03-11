using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericIntegerField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericIntegerField with a single int.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void IntegerField_SingleValue()
        {
            GenericIntegerField integerField = new();
            integerField.SetValueWithoutNotify(4);

            Assert.IsTrue(integerField.IsValueDefined);
            Assert.AreEqual(4, integerField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericIntegerField with a list of different int.
        /// 
        /// Expected : field value is not defined and its value is equal to int.MaxValue
        /// </summary>
        [Test]
        public void IntegerField_MultipleValueDifferent()
        {
            List<int> values = new() { 6, 363, 727, 15 };
            GenericIntegerField integerField = new();
            integerField.SetValueWithoutNotify(values);

            Assert.IsFalse(integerField.IsValueDefined);
            Assert.AreEqual(int.MaxValue, integerField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericIntegerField with a list of same int.
        /// 
        /// Expected : field value is defined and its value is equal to this same int.
        /// </summary>
        /// 
        [Test]
        public void IntegerField_MultipleValueEqual()
        {
            List<int> values = new() { 6, 6, 6, 6 };
            GenericIntegerField integerField = new();
            integerField.SetValueWithoutNotify(values);

            Assert.IsTrue(integerField.IsValueDefined);
            Assert.AreEqual(6, integerField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericIntegerField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void IntegerField_NullValue()
        {
            GenericIntegerField integerField = new();
            Assert.Throws<NullValuesException>(() => integerField.SetValueWithoutNotify(null));
        }
    }
}
