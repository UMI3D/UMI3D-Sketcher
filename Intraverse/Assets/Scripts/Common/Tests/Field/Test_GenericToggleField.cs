using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericToggleField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericToggleField with a single bool.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void ToggleField_SingleValue()
        {
            GenericToggleField toggleField = new();
            toggleField.SetValueWithoutNotify(true);

            Assert.IsTrue(toggleField.IsValueDefined);
            Assert.AreEqual(true, toggleField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericToggleField with a list of different bool.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void ToggleField_MultipleValueDifferent()
        {
            List<bool> values = new() { true, true, false, true };
            GenericToggleField toggleField = new();
            toggleField.SetValueWithoutNotify(values);

            Assert.IsFalse(toggleField.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericToggleField with a list of same bool.
        /// 
        /// Expected : field value is defined and its value is equal to this same bool.
        /// </summary>
        /// 
        [Test]
        public void ToggleField_MultipleValueEqual()
        {
            List<bool> values = new() { true, true, true };
            GenericToggleField toggleField = new();
            toggleField.SetValueWithoutNotify(values);

            Assert.IsTrue(toggleField.IsValueDefined);
            Assert.AreEqual(true, toggleField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericToggleField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void ToggleField_NullValue()
        {
            GenericToggleField toggleField = new();
            Assert.Throws<NullValuesException>(() => toggleField.SetValueWithoutNotify(null));
        }
    }
}
