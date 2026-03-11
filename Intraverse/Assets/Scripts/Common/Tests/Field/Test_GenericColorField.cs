using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericColorField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericColorField with a single Color.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void ColorFieldSingleValue()
        {
            GenericColorField colorField = new();
            colorField.SetValueWithoutNotify(Color.red);

            Assert.IsTrue(colorField.IsValueDefined);
            Assert.AreEqual(Color.red, colorField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericColorField with a list of different Color.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void ColorFieldMultipleValueDifferent()
        {
            List<Color> values = new() { Color.red, Color.blue, Color.yellow };
            GenericColorField colorField = new();
            colorField.SetValueWithoutNotify(values);

            Assert.IsFalse(colorField.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericColorField with a list of same Color.
        /// 
        /// Expected : field value is defined and its value is equal to this same Color.
        /// </summary>
        /// 
        [Test]
        public void ColorFieldMultipleValueEqual()
        {
            List<Color> values = new() { Color.red, Color.red, Color.red };
            GenericColorField colorField = new();
            colorField.SetValueWithoutNotify(values);

            Assert.IsTrue(colorField.IsValueDefined);
            Assert.AreEqual(Color.red, colorField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericColorField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void ColorFieldNullValue()
        {
            GenericColorField colorField = new();
            Assert.Throws<NullValuesException>(() => colorField.SetValueWithoutNotify(null));
        }
    }
}