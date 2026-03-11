using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericTextField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericTextField with a single string.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void TextField_SingleValue()
        {
            GenericTextField textField = new();
            textField.SetValueWithoutNotify("Pomme");

            Assert.IsTrue(textField.IsValueDefined);
            Assert.AreEqual("Pomme", textField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericTextField with a list of different string.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void TextField_MultipleValueDifferent()
        {
            List<string> values = new() { "Pomme", "Poire", "Fraise" };
            GenericTextField textField = new();
            textField.SetValueWithoutNotify(values);

            Assert.IsFalse(textField.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericTextField with a list of same string.
        /// 
        /// Expected : field value is defined and its value is equal to this same string.
        /// </summary>
        /// 
        [Test]
        public void TextField_MultipleValueEqual()
        {
            List<string> values = new() { "Pomme", "Pomme", "Pomme" };
            GenericTextField textField = new();
            textField.SetValueWithoutNotify(values);

            Assert.IsTrue(textField.IsValueDefined);
            Assert.AreEqual("Pomme", textField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericTextField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void TextField_NullValue()
        {
            GenericTextField textField = new();
            Assert.Throws<NullValuesException>(() => textField.SetValueWithoutNotify(null as List<string>));
        }
    }
}
