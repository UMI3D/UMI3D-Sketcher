using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericEnumField
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericEnumField with a single Enum.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void EnumField_SingleValue()
        {
            GenericEnumField enumField = new();
            enumField.SetValueWithoutNotify(ShadowQuality.HardOnly);

            Assert.IsTrue(enumField.IsValueDefined);
            Assert.AreEqual(ShadowQuality.HardOnly, enumField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericEnumField with a list of different Enum.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void EnumField_MultipleValueDifferent()
        {
            List<Enum> values = new() { ShadowQuality.HardOnly, ShadowQuality.Disable, ShadowQuality.HardOnly, ShadowQuality.All };
            GenericEnumField enumField = new();
            enumField.SetValueWithoutNotify(values);

            Assert.IsFalse(enumField.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericEnumField with a list of same Enum.
        /// 
        /// Expected : field value is defined and its value is equal to this same Enum.
        /// </summary>
        /// 
        [Test]
        public void EnumField_MultipleValueEqual()
        {
            List<Enum> values = new() { ShadowQuality.HardOnly, ShadowQuality.HardOnly, ShadowQuality.HardOnly };
            GenericEnumField enumField = new();
            enumField.SetValueWithoutNotify(values);

            Assert.IsTrue(enumField.IsValueDefined);
            Assert.AreEqual(ShadowQuality.HardOnly, enumField.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericEnumField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void EnumField_NullValue()
        {
            GenericEnumField enumField = new();
            Assert.Throws<NullValuesException>(() => enumField.SetValueWithoutNotify(null));
        }
    }
}
