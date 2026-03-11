
using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using UnityEngine;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_IMultiValueField
    {
        /// <summary>
        /// Situation : 
        ///     - new value (10, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>
        ///     - old value (9, 11)
        ///     
        /// Expected : returns (10, 11)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector2_X()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector2),
                new Vector2(10, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD),
                new Vector2(9, 11));

            Assert.IsTrue(newValue is Vector2);
            Assert.AreEqual(new Vector2(10, 11), (Vector2)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (<see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 10)
        ///     - old value (9, 11)
        ///     
        /// Expected : returns (9, 10)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector2_Y()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector2),
                new Vector2(IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 10),
                new Vector2(9, 11));

            Assert.IsTrue(newValue is Vector2);
            Assert.AreEqual(new Vector2(9, 10), (Vector2)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (4, 10)
        ///     - old value (9, 11)
        ///     
        /// Expected : returns (4, 10)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector2_TotallyDefined()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector2),
                new Vector2(4, 10),
                new Vector2(9, 11));

            Assert.IsTrue(newValue is Vector2);
            Assert.AreEqual(new Vector2(4, 10), (Vector2)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (<see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 10, 11)
        ///     - old value (12, 13, 14)
        ///     
        /// Expected : returns (12, 10, 11)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector3_X()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector3),
                new Vector3(IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 10, 11),
                new Vector3(12, 13, 14));

            Assert.IsTrue(newValue is Vector3);
            Assert.AreEqual(new Vector3(12, 10, 11), (Vector3)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 11)
        ///     - old value (12, 13, 14)
        ///     
        /// Expected : returns (9, 13, 11)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector3_Y()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector3),
                new Vector3(9, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 11),
                new Vector3(12, 13, 14));

            Assert.IsTrue(newValue is Vector3);
            Assert.AreEqual(new Vector3(9, 13, 11), (Vector3)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, 10, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>)
        ///     - old value (9, 13, 14)
        ///     
        /// Expected : returns (9, 10, 14)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector3_Z()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector3),
                new Vector3(9, 10, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD),
                new Vector3(12, 13, 14));

            Assert.IsTrue(newValue is Vector3);
            Assert.AreEqual(new Vector3(9, 10, 14), (Vector3)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, 10, 11)
        ///     - old value (9, 13, 14)
        ///     
        /// Expected : returns (9, 10, 11)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector3_TotallyDefined()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector2),
                new Vector3(9, 10, 11),
                new Vector3(12, 13, 14));

            Assert.IsTrue(newValue is Vector3);
            Assert.AreEqual(new Vector3(9, 10, 11), (Vector3)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (<see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 10, 11, 12)
        ///     - old value (13, 14, 15, 16)
        ///     
        /// Expected : returns (13, 10, 11, 12)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector4_X()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector4),
                new Vector4(IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 10, 11, 12),
                new Vector4(13, 14, 15, 16));

            Assert.IsTrue(newValue is Vector4);
            Assert.AreEqual(new Vector4(13, 10, 11, 12), (Vector4)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 11, 12)
        ///     - old value (13, 14, 15, 16)
        ///     
        /// Expected : returns (9, 14, 11, 12)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector4_Y()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector4),
                new Vector4(9, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 11, 12),
                new Vector4(13, 14, 15, 16));

            Assert.IsTrue(newValue is Vector4);
            Assert.AreEqual(new Vector4(9, 14, 11, 12), (Vector4)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, 10, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>, 12)
        ///     - old value (13, 14, 15, 16)
        ///     
        /// Expected : returns (9, 10, 15, 12)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector4_Z()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector4),
                new Vector4(9, 10, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD, 12),
                new Vector4(13, 14, 15, 16));

            Assert.IsTrue(newValue is Vector4);
            Assert.AreEqual(new Vector4(9, 10, 15, 12), (Vector4)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, 10, 12, <see cref="IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD"/>)
        ///     - old value (13, 14, 15, 16)
        ///     
        /// Expected : returns (9, 10, 12, 16)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector4_W()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector4),
                new Vector4(9, 10, 12, IMultiValueField.UNKNOWN_VALUE_NUMBER_FIELD),
                new Vector4(13, 14, 15, 16));

            Assert.IsTrue(newValue is Vector4);
            Assert.AreEqual(new Vector4(9, 10, 12, 16), (Vector4)newValue);
        }

        /// <summary>
        /// Situation : 
        ///     - new value (9, 10, 12, 13)
        ///     - old value (13, 14, 15, 16)
        ///     
        /// Expected : returns (9, 10, 12, 13)
        /// </summary>
        [Test]
        public void GetVectorValue_Vector4_TotallyDefined()
        {
            object newValue = IMultiValueField.GetVectorValue(typeof(Vector4),
                new Vector4(9, 10, 12, 13),
                new Vector4(13, 14, 15, 16));

            Assert.IsTrue(newValue is Vector4);
            Assert.AreEqual(new Vector4(9, 10, 12, 13), (Vector4)newValue);
        }
    }
}

