using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericVector4Field
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector4Field with a single Vector4.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void Vector4FieldSingleValue()
        {
            GenericVector4Field vector4Field = new();
            vector4Field.SetValueWithoutNotify(Vector4.one);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(Vector4.one, vector4Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector4Field with a list of different Vector4.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void Vector4FieldMultipleValueDifferent()
        {
            List<Vector4> values = new() { new Vector4(1, 1, 1, 1), new Vector4(2, 2, 2, 2), new Vector4(3, 3, 3, 3) };
            GenericVector4Field vector4Field = new();
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsFalse(vector4Field.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector4Field with a list of different Vector4 but sharing a same component.
        /// 
        /// Expected : field value is defined.
        /// </summary>
        [Test]
        public void Vector4FieldMultipleValueOneComponentEqual()
        {
            List<Vector4> values = new() { new Vector4(1, 1, 1, 1), new Vector4(1, 2, 2, 2), new Vector4(1, 3, 3, 3) };
            GenericVector4Field vector4Field = new();
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(vector4Field.Value, new Vector4(1, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD,
                IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector4(1, 1, 1, 1), new Vector4(2, 1, 2, 2), new Vector4(3, 1, 3, 3) };
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(vector4Field.Value, new Vector4(IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, 1,
                IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector4(1, 1, 1, 1), new Vector4(2, 2, 1, 2), new Vector4(3, 3, 1, 3) };
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(vector4Field.Value, new Vector4(IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD,
                1, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector4(1, 1, 1, 1), new Vector4(2, 2, 2, 1), new Vector4(3, 3, 3, 1) };
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(vector4Field.Value, new Vector4(IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD,
                IMultiValueField<Vector4>.UNKNOWN_VALUE_NUMBER_FIELD, 1));
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector4Field with a list of same Vector4.
        /// 
        /// Expected : field value is defined and its value is equal to this same Vector4.
        /// </summary>
        /// 
        [Test]
        public void Vector4FieldMultipleValueEqual()
        {
            List<Vector4> values = new() { Vector4.one, Vector4.one, Vector4.one };
            GenericVector4Field vector4Field = new();
            vector4Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector4Field.IsValueDefined);
            Assert.AreEqual(Vector4.one, vector4Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector4Field with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void Vector4FieldNullValue()
        {
            GenericVector4Field vector4Field = new();
            Assert.Throws<NullValuesException>(() => vector4Field.SetValueWithoutNotify(null));
        }
    }
}
