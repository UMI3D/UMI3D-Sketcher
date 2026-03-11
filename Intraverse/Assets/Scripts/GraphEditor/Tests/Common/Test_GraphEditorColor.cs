#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    [TestOf(typeof(GraphEditorColor))]
    public class Test_GraphEditorColor
    {
        [TearDown]
        public void TearDown()
        {
            GraphEditorColor.Clear();
        }

        [Test]
        public void AddColorForType_Valid()
        {
            // GIVEN
            Type type = typeof(string);

            // WHEN
            GraphEditorColor.AddColorForType(type, new());

            // THEN
            Assert.IsTrue(GraphEditorColor.ColorByTypes.ContainsKey(type));
        }

        [Test]
        public void AddColorForType_Null()
        {
            int defaultCount = GraphEditorColor.ColorByTypes.Count;

            // WHEN
            TestDelegate action = () => GraphEditorColor.AddColorForType(null, new());
            Assert.Throws<ArgumentException>(action);

            // THEN
            Assert.AreEqual(defaultCount, GraphEditorColor.ColorByTypes.Count);
        }

        [Test]
        public void GetColorForType_CustomType()
        {
            // GIVEN
            Color color = Color.red;
            Color hoverColor = Color.blue;
            Type type = typeof(string);
            GraphEditorColor.AddColorForType(type, (color, hoverColor));

            // WHEN
            (Color resColor, Color resHoverColor) = GraphEditorColor.GetColorForType(type);

            // THEN
            Assert.AreEqual(color, resColor);
            Assert.AreEqual(hoverColor, resHoverColor);
        }

        [Test]
        public void GetColorForType_NullType()
        {
            // WHEN
            (Color resColor, Color resHoverColor) = GraphEditorColor.GetColorForType(null);

            // THEN
            Assert.AreEqual(GraphEditorColor.defaultColor.bckColor, resColor);
            Assert.AreEqual(GraphEditorColor.defaultColor.hoverColor, resHoverColor);
        }

        [Test]
        public void GetColorForType_Enum()
        {
            // GIVEN
            Type type = typeof(TestEnum);

            // WHEN
            (Color resColor, Color resHoverColor) = GraphEditorColor.GetColorForType(type);

            // THEN
            Assert.AreEqual(GraphEditorColor.enumColor.bckColor, resColor);
            Assert.AreEqual(GraphEditorColor.enumColor.hoverColor, resHoverColor);
        }

        [Test]
        public void GetColorForType_IEnumerable()
        {
            // GIVEN
            Color color = Color.red;
            Color hoverColor = Color.blue;
            Type type = typeof(string);
            GraphEditorColor.AddColorForType(type, (color, hoverColor));

            // WHEN
            (Color resColor, Color resHoverColor) = GraphEditorColor.GetColorForType(typeof(IEnumerable<string>));

            // THEN
            Assert.AreEqual(color, resColor);
            Assert.AreEqual(hoverColor, resHoverColor);
        }

        [Test]
        public void GetColorForType_Inheritance()
        {
            // GIVEN
            Color color = Color.red;
            Color hoverColor = Color.blue;
            Type type = typeof(Foo);
            GraphEditorColor.AddColorForType(type, (color, hoverColor));

            // WHEN
            (Color resColor, Color resHoverColor) = GraphEditorColor.GetColorForType(typeof(Bar));

            // THEN
            Assert.AreEqual(color, resColor);
            Assert.AreEqual(hoverColor, resHoverColor);
        }

        #region Helper

        private enum TestEnum { Foo, Bar }

        private class Foo { }

        private class Bar : Foo { }

        #endregion
    }
}
#endif