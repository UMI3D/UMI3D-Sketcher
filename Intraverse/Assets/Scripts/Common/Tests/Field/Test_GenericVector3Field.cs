using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericVector3Field
    {
        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector3Field with a single Vector3.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void Vector3FieldSingleValue()
        {
            GenericVector3Field vector3Field = new();
            vector3Field.SetValueWithoutNotify(Vector3.one);

            Assert.IsTrue(vector3Field.IsValueDefined);
            Assert.AreEqual(Vector3.one, vector3Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector3Field with a list of different Vector3.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void Vector3FieldMultipleValueDifferent()
        {
            List<Vector3> values = new() { new Vector3(1, 1, 1), new Vector3(2, 2, 2), new Vector3(3, 3, 3) };
            GenericVector3Field vector3Field = new();
            vector3Field.SetValueWithoutNotify(values);

            Assert.IsFalse(vector3Field.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector3Field with a list of different Vector3 but sharing a same component.
        /// 
        /// Expected : field value is defined.
        /// </summary>
        [Test]
        public void Vector3FieldMultipleValueOneComponentEqual()
        {
            List<Vector3> values = new() { new Vector3(1, 1, 1), new Vector3(1, 2, 2), new Vector3(1, 3, 3) };
            GenericVector3Field vector3Field = new();
            vector3Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector3Field.IsValueDefined);
            Assert.AreEqual(vector3Field.Value, new Vector3(1, IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector3(1, 1, 1), new Vector3(2, 1, 2), new Vector3(3, 1, 3) };
            vector3Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector3Field.IsValueDefined);
            Assert.AreEqual(vector3Field.Value, new Vector3(IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD, 1, IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD));

            values = new() { new Vector3(1, 1, 1), new Vector3(2, 2, 1), new Vector3(3, 3, 1) };
            vector3Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector3Field.IsValueDefined);
            Assert.AreEqual(vector3Field.Value, new Vector3(IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD, IMultiValueField<Vector3>.UNKNOWN_VALUE_NUMBER_FIELD, 1));
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector3Field with a list of same Vector3.
        /// 
        /// Expected : field value is defined and its value is equal to this same Vector3.
        /// </summary>
        /// 
        [Test]
        public void Vector3FieldMultipleValueEqual()
        {
            List<Vector3> values = new() { Vector3.one, Vector3.one, Vector3.one };
            GenericVector3Field vector3Field = new();
            vector3Field.SetValueWithoutNotify(values);

            Assert.IsTrue(vector3Field.IsValueDefined);
            Assert.AreEqual(Vector3.one, vector3Field.Value);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericVector3Field with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void Vector3FieldNullValue()
        {
            GenericVector3Field vector3Field = new();
            Assert.Throws<NullValuesException>(() => vector3Field.SetValueWithoutNotify(null));
        }
    }
}
