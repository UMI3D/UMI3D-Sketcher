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
    /// <summary>
    /// Only test with a list of the same value. Filling inputs with different values is already tested in specific input tests.
    /// </summary>
    public class Test_InputFieldFactory_FromMultipleValues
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

        /// <summary>
        /// Situation : generate an input field for a string parameter and fill it with a list of string.
        /// 
        /// Expected : a GenericTextField is returned and has a value of "Pomme".
        /// </summary>
        [Test]
        public void GenerateStringInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(string), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.NotNull(input.Q<GenericTextField>());

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(string), input, new List<object> { "Pomme", "Pomme" });

            Assert.AreEqual("Pomme", input.Q<GenericTextField>().Value);
        }

        /// <summary>
        /// Situation : generate a string dropdown field for a string parameter and fill it with a list of string.
        /// 
        /// Expected : a GenericDropdownField is returned and has a value of "Foo".
        /// </summary>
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

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(string), input, new List<object> { "Foo", "Foo" });

            Assert.AreEqual("Foo", (input as GenericObjectDropdownField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for an int parameter and fill it with a list of int.
        /// 
        /// Expected : a GenericIntegerField is returned and has a value of 1.
        /// </summary>
        [Test]
        public void GenerateIntegerInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(int), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericIntegerField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(int), input, new List<object> { 1, 1, 1 });

            Assert.AreEqual(1, (input as GenericIntegerField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a float parameter and fill it with a list of float.
        /// 
        /// Expected : a GenericFloatField is returned and has a value of 1f.
        /// </summary>
        [Test]
        public void GenerateFloatInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(float), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericFloatField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(float), input, new List<object> { 1f, 1f, 1f });

            Assert.AreEqual(1f, (input as GenericFloatField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a bool parameter and fill it with a list of bool.
        /// 
        /// Expected : a GenericToggleField is returned and has a value of true.
        /// </summary>
        [Test]
        public void GenerateBooleanInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(bool), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericToggleField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(bool), input, new List<object>() { true, true, true });

            Assert.AreEqual(true, (input as GenericToggleField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a Vector2 parameter and fill it with a list of Vector2.
        /// 
        /// Expected : a GenericVector2Field is returned and has a value of Vector2.one.
        /// </summary>
        [Test]
        public void GenerateVector2Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector2), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector2Field);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Vector2), input, new List<object>() { Vector2.one, Vector2.one });

            Assert.AreEqual(Vector2.one, (input as GenericVector2Field).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a Vector3 parameter and fill it with a list of Vector3.
        /// 
        /// Expected : a GenericVector3Field is returned and has a value of Vector3.one.
        /// </summary>
        [Test]
        public void GenerateVector3Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector3), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector3Field);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Vector3), input, new List<object>() { Vector3.one, Vector3.one });

            Assert.AreEqual(Vector3.one, (input as GenericVector3Field).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a Vector4 parameter and fill it with a list of Vector4.
        /// 
        /// Expected : a GenericVector4Field is returned and has a value of Vector4.one.
        /// </summary>
        [Test]
        public void GenerateVector4Input()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Vector4), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector4Field);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Vector4), input, new List<object>() { Vector4.one, Vector4.one });

            Assert.AreEqual(Vector4.one, (input as GenericVector4Field).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a Quaternion parameter and fill it with a list of Quaternion.
        /// 
        /// Expected : a GenericVector3Field is returned and has a value of Quaternion.identity.
        /// </summary>
        [Test]
        public void GenerateQuaternionInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Quaternion), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericVector3Field);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Quaternion), input, new List<object>() { Quaternion.identity, Quaternion.identity, Quaternion.identity });

            Assert.IsTrue(Vector3.Distance(new Vector3(0, 0, 0), (input as GenericVector3Field).Value) < 1e-5);
        }

        /// <summary>
        /// Situation : generate an input field for a Color parameter and fill it with a list of Color.
        /// 
        /// Expected : a GenericColorField is returned and has a value of Color.red.
        /// </summary>
        [Test]
        public void GenerateColorInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Color), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericColorField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Color), input, new List<object>() { Color.red, Color.red, Color.red });

            Assert.AreEqual(Color.red, (input as GenericColorField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a Type parameter and fill it with a list of Type.
        /// 
        /// Expected : a GenericObjectDropdownField is returned and has a value of typeof(GameObject).
        /// </summary>
        [Test]
        public void GenerateTypeInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(Type), null, typeof(GameObject).AssemblyQualifiedName, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericObjectDropdownField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(Type), input, new List<object>() { typeof(GameObject), typeof(GameObject), typeof(GameObject) });

            Assert.AreEqual(typeof(GameObject), (input as GenericObjectDropdownField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a enum parameter and fill it with a list of ShadowQuality.HardOnly.
        /// 
        /// Expected : a GenericEnumField is returned and has a value of ShadowQuality.HardOnly.
        /// </summary>
        [Test]
        public void GenerateEnumInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(ShadowQuality), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.IsTrue(input is GenericEnumField);

            InputFieldFactory.SetDataInputFromMultipleValues(typeof(ShadowQuality), input, new List<object>() { ShadowQuality.HardOnly, ShadowQuality.HardOnly, ShadowQuality.HardOnly });

            Assert.AreEqual(ShadowQuality.HardOnly, (input as GenericEnumField).Value);
        }

        /// <summary>
        /// Situation : generate an input field for a List of int parameter and fill it with a list of list of int.
        /// 
        /// Expected : a ListInputFactoryModule.ListInputFactoryModuleElement is returned and has a value of { 11, 22 }.
        /// </summary>
        [Test]
        public void GenerateListIntegerInput()
        {
            VisualElement input = InputFieldFactory.GetInputForType(typeof(List<int>), null, string.Empty, null);

            Assert.NotNull(input);
            Assert.NotNull(input.Q<ListInputFactoryModule.ListInputFactoryModuleElement>());

            UnityEngine.Debug.Log("<color='red'>TODO</color> : implement multi edition for list");

            //var testList = new List<int> { 11, 22 };

            //InputFieldFactory.SetDataInputFromMultipleValues(typeof(List<int>), input, new List<object> { testList.ToList(), testList.ToList(), testList.ToList()});

            //var inputList = input.Q<ListInputFactoryModule.ListInputFactoryModuleElement>().Value as List<int>;

            //Assert.IsNotNull(inputList);
            //Assert.AreEqual(testList.Count, inputList.Count);
            //foreach ((int a, int b) in testList.Zip(inputList, (a, b) => (a, b)))
            //    Assert.AreEqual(a, b);
        }
    }
}