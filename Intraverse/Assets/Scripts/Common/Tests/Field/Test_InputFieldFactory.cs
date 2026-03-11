using Intraverse.Common.GenericUIElement;
using Intraverse.Common.GenericUIElement.CustomElement;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Common.Tests.GenericUIElement
{
    public class Test_InputFieldFactory
    {
        public static List<InputFieldFactoryModule> modules;

        [SetUp]
        public void SetUp()
        {
            modules = new()
            {
                new BaseInputFactoryModule(),
                new ListInputFactoryModule()
            };

            foreach (InputFieldFactoryModule module in modules)
                InputFieldFactory.AddModule(module);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (InputFieldFactoryModule module in modules)
                InputFieldFactory.RemoveModule(module);

            modules.Clear();
        }

        [Test]
        public void GenerateStringInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(string), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.NotNull(input.Q<GenericTextField>());

            InputFieldFactory.SetDataInput(typeof(string), input, "Pomme");

            Assert.AreEqual("Pomme", input.Q<GenericTextField>().Value);
        }

        [Test]
        public void GenerateStringDropdownInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(string),
                null,
                InputFieldFactory.GetOptionsFilter("Test", "Foo", "Bar"),
                null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericObjectDropdownField);
            Assert.AreEqual(3, (input as GenericObjectDropdownField).Choices.Count);

            InputFieldFactory.SetDataInput(typeof(string), input, "Foo");

            Assert.AreEqual("Foo", (input as GenericObjectDropdownField).Value);
        }

        [Test]
        public void GenerateIntegerInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(int), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericIntegerField);

            InputFieldFactory.SetDataInput(typeof(int), input, 1);

            Assert.AreEqual(1, (input as GenericIntegerField).Value);
        }

        [Test]
        public void GenerateFloatInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(float), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericFloatField);

            InputFieldFactory.SetDataInput(typeof(float), input, 2f);

            Assert.AreEqual(2f, (input as GenericFloatField).Value);
        }

        [Test]
        public void GenerateBooleanInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(bool), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericToggleField);

            InputFieldFactory.SetDataInput(typeof(bool), input, true);

            Assert.AreEqual(true, (input as GenericToggleField).Value);
        }

        [Test]
        public void GenerateVector2Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector2), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector2Field);

            InputFieldFactory.SetDataInput(typeof(Vector2), input, Vector2.one);

            Assert.AreEqual(Vector2.one, (input as GenericVector2Field).Value);
        }

        [Test]
        public void GenerateVector3Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector3), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector3Field);

            InputFieldFactory.SetDataInput(typeof(Vector3), input, Vector3.one);

            Assert.AreEqual(Vector3.one, (input as GenericVector3Field).Value);
        }

        [Test]
        public void GenerateVector4Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector4), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector4Field);

            InputFieldFactory.SetDataInput(typeof(Vector4), input, Vector4.one);

            Assert.AreEqual(Vector4.one, (input as GenericVector4Field).Value);
        }

        [Test]
        public void GenerateQuaternionInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Quaternion), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector3Field);

            InputFieldFactory.SetDataInput(typeof(Quaternion), input, Quaternion.Euler(0, 45, 0));

            Assert.IsTrue(Vector3.Distance(new Vector3(0, 45, 0), (input as GenericVector3Field).Value) < 1e-5);
        }

        [Test]
        public void GenerateColorInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Color), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericColorField);

            InputFieldFactory.SetDataInput(typeof(Color), input, Color.red);

            Assert.AreEqual(Color.red, (input as GenericColorField).Value);
        }

        [Test]
        public void GenerateTypeInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Type), null, typeof(GameObject).AssemblyQualifiedName, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericObjectDropdownField);

            InputFieldFactory.SetDataInput(typeof(Type), input, typeof(GameObject));

            Assert.AreEqual(typeof(GameObject), (input as GenericObjectDropdownField).Value);
        }

        [Test]
        public void GenerateEnumInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(ShadowQuality), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericEnumField);

            InputFieldFactory.SetDataInput(typeof(ShadowQuality), input, ShadowQuality.HardOnly);

            Assert.AreEqual(ShadowQuality.HardOnly, (input as GenericEnumField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a List of string parameter and fill it with a list of string.
        /// 
        /// Expected : a ListInputFactoryModule.ListInputFactoryModuleElement is returned and has a value of { "Pomme" }.
        /// </summary>
        [Test]
        public void GenerateListStringInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(List<string>), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.NotNull(input.Q<ListInputFactoryModule.ListInputFactoryModuleElement>());

            InputFieldFactory.SetDataInput(typeof(List<string>), input, new List<string>() { "Pomme" });

            var testList = new List<string>() { "Pomme" };
            var inputList = input.Q<ListInputFactoryModule.ListInputFactoryModuleElement>().Value as List<string>;

            Assert.IsNotNull(inputList);
            Assert.AreEqual(testList.Count, inputList.Count);
            foreach((string a, string b) in testList.Zip(inputList, (a,b) => (a,b)))
                Assert.AreEqual(a,b);
        }
    }
}