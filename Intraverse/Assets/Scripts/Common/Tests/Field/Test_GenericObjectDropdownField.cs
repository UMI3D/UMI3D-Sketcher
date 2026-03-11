using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System.Collections.Generic;

namespace Intraverse.Common.Tests.GenericUIElement.CustomElement
{
    public class Test_GenericObjectDropdownField
    {
        private class TestClass
        {

        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericObjectDropdownField with a single object.
        /// 
        /// Expected : field value is defined and its value is equal to the input.
        /// </summary>
        [Test]
        public void SearchFieldSingleValue()
        {
            TestClass obj = new();

            GenericObjectDropdownField searchField = new();
            searchField.SetChoices(new List<(string, object)> { ("---", null), ("Test", obj) });
            searchField.SetValueWithoutNotify(obj);

            Assert.IsTrue(searchField.IsValueDefined);
            Assert.AreEqual(searchField.Value, obj);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericObjectDropdownField with a list of different object.
        /// 
        /// Expected : field value is not defined.
        /// </summary>
        [Test]
        public void SearchFieldMultipleValueDifferent()
        {
            TestClass obj = new();

            GenericObjectDropdownField searchField = new();
            searchField.SetChoices(new List<(string, object)> { ("---", null), ("Test", obj) });
            searchField.SetValueWithoutNotify(new List<TestClass>() { new(), new(), obj });

            Assert.IsFalse(searchField.IsValueDefined);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericObjectDropdownField with a list of same object.
        /// 
        /// Expected : field value is defined and its value is equal to this same float.
        /// </summary>
        /// 
        [Test]
        public void SearchFieldMultipleValueEqual()
        {
            TestClass obj = new();

            GenericObjectDropdownField searchField = new();
            searchField.SetChoices(new List<(string, object)> { ("---", null), ("Test", obj) });
            searchField.SetValueWithoutNotify(new List<TestClass>() { obj, obj, obj });

            Assert.IsTrue(searchField.IsValueDefined);
            Assert.AreEqual(searchField.Value, obj);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericObjectDropdownField with a list of null objects.
        /// 
        /// Expected : field value is defined and its value is equal to this same float.
        /// </summary>
        /// 
        [Test]
        public void SearchFieldMultipleValueEqualNull()
        {
            TestClass obj = new();

            GenericObjectDropdownField searchField = new();
            searchField.SetChoices(new List<(string, object)> { ("---", null), ("Test", obj) });
            searchField.SetValueWithoutNotify(new List<TestClass>() { null, null, null });

            Assert.IsTrue(searchField.IsValueDefined);
            Assert.AreEqual(searchField.Value, null);
        }

        /// <summary>
        /// Situation : Call SetValueWithoutNotify on a GenericObjectDropdownField with a null list.
        /// 
        /// Expected : exception <see cref="NullValuesException"/> throw.
        /// </summary>
        [Test]
        public void SearchFieldNullValue()
        {
            GenericFloatField searchField = new();
            Assert.Throws<NullValuesException>(() => searchField.SetValueWithoutNotify(null));
        }
    }
}
