using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericVector2Field
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector2Field with a single Vector2.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void Vector2FieldSingleValue()
        {
            GenericVector2Field vector2Field = new();
            vector2Field.SetValueWithoutNotify(Vector2.one);

            Assert.IsTrue(vector2Field.IsValueDefined);
            Assert.AreEqual(Vector2.one, vector2Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector2Field with a list of different Vector2.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void Vector2FieldMultipleValueDifferent()
        {
            List<Vector2> values = new() { new Vector2(1, 1), new Vector2(2, 2), new Vector2(3, 3) };
            GenericVector2Field vector2Field = new();
            vector2Field.SetValueWithoutNotify(values);

            Assert.IsFalse(vector2Field.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector2Field with a list of different Vector2 but sharing a same component.
        /// 
        /// Expected : field value is defined.
        /// </summary>
        [Test]
        public void Vector2FieldMultipleValueOneComponentEqual()
        {
            List<Vector2> values = new() { new Vector2(1, 1), new Vector2(1, 2), new Vector2(1, 3) };
            GenericVector2Field vector2Field = new();
            vector2Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector2Field.IsValueDefined);
            Assert.AreEqual(vector2Field.Value, new Vector2(1, IMultiValueField<Vector2>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector2(1, 1), new Vector2(2, 1), new Vector2(3, 1) };
            vector2Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector2Field.IsValueDefined);
            Assert.AreEqual(vector2Field.Value, new Vector2(IMultiValueField<Vector2>.UNKNOWN_VALUE_NUMBER_FIELD, 1));
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector2Field with a list of same Vector2.
        /// 
        /// Expected : field value is defined and its value is equal to this same Vector2.
        /// </summary>
        /// 
        [Test]
        public void Vector2FieldMultipleValueEqual()
        {
            List<Vector2> values = new() { Vector2.one, Vector2.one, Vector2.one };
            GenericVector2Field vector2Field = new();
            vector2Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector2Field.IsValueDefined);
            Assert.AreEqual(Vector2.one, vector2Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector2Field with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void Vector2FieldNullValue()
        {
            GenericVector2Field vector2Field = new();
            Assert.Throws<NullValuesException>(() => vector2Field.SetValueWithoutNotify(null));
        }
    }
}
