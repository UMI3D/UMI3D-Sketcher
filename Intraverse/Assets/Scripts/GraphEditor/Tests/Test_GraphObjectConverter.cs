using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Moq;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Converter
{
    [TestOf(typeof(GraphObjectConverter))]
    public class Test_GraphObjectConverter
    {
        List<GraphObjectConverterModule> modules = new();
        private Mock<IGraphEditorController> graphEditorControllerMock;

        [SetUp]
        public void Init()
        {
            this.modules.Add(new IntConverterModule());
            this.modules.Add(new FloatConverterModule());
            this.modules.Add(new Vector2ConverterModule());
            this.modules.Add(new Vector3ConverterModule());
            this.modules.Add(new Vector4ConverterModule());
            this.modules.Add(new QuaternionConverterModule());
            this.modules.Add(new ColorConverterModule());
            this.modules.Add(new BoolConverterModule());
            this.modules.Add(new FakeObjectConverter());

            foreach (GraphObjectConverterModule module in this.modules)
            {
                GraphObjectConverter.AddModule(module);
            }

            this.graphEditorControllerMock = new();
        }

        [TearDown]
        public void Clear()
        {
            foreach (GraphObjectConverterModule module in this.modules)
            {
                GraphObjectConverter.RemoveModule(module);
            }

            this.modules.Clear();
        }

        #region Can Create Link

        [Test]
        public void Test_CanCreateLink_Null()
        {
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(null, null));
        }

        [Test]
        public void Test_CanCreateLink_AnchorType()
        {
            GraphAnchor fromVal = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor toVal = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(fromVal, fromVal));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toVal, toVal));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toVal, fromVal));
            Assert.IsTrue(GraphObjectConverter.CanCreateLink(fromVal, toVal));

            GraphAnchor fromTrigger = new GraphAnchorBuilder("Out", typeof(object), new(), AnchorType.TriggerOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor toTrigger = new GraphAnchorBuilder("In", typeof(object), new(), AnchorType.TriggerIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(fromTrigger, fromTrigger));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toTrigger, toTrigger));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toTrigger, fromTrigger));
            Assert.IsTrue(GraphObjectConverter.CanCreateLink(fromTrigger, toTrigger));
        }

        [Test]
        public void Test_CanCreateLink_Type()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(string), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(int), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(from, to));

            from = new GraphAnchorBuilder("Out", typeof(string), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            to = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_Number()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(float), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(int), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(int).AssemblyQualifiedName;
            to.Type = typeof(float).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_Vector()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(Vector3), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(Vector2), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(Vector2).AssemblyQualifiedName;
            to.Type = typeof(Color).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_List()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(string), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(string).AssemblyQualifiedName;
            to.Type = typeof(IEnumerable<string>).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_List2()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(IEnumerable).AssemblyQualifiedName;
            to.Type = typeof(IEnumerable).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        /// <summary>
        /// Test if a link can be created between a sub class to a class
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_SubClass()
        {
            Test_CanCreateLink_TEST_ALL<FakeSubClass, FakeClass>(true);
        }

        /// <summary>
        /// Test if a link can not be created between a class to a sub class
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_SubClassInvert()
        {
            Test_CanCreateLink_TEST_ALL<FakeClass, FakeSubClass>(false);
        }

        /// <summary>
        /// Test if a link can be created between a class to an other when a converter exist
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_ConverterClass()
        {
            Test_CanCreateLink_TEST_ALL<FakeClassFrom, FakeClassTo>(true);
        }

        /// <summary>
        /// Test if a link can not be created between a class to an other when a converter exist for the other way
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_ConverterClassInvert()
        {
            Test_CanCreateLink_TEST_ALL<FakeClassTo, FakeClassFrom>(false);
        }

        /// <summary>
        /// Test if a link can be created between a class to an other when a converter exist for base classes
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_ConverterSubClass()
        {
            Test_CanCreateLink_TEST_ALL<FakeSubClassFrom, FakeSubClassTo>(true);
            Test_CanCreateLink_TEST_ALL<FakeClassFrom, FakeSubClassTo>(true);
            Test_CanCreateLink_TEST_ALL<FakeSubClassFrom, FakeClassTo>(true);
        }

        /// <summary>
        /// Test if a link can not be created between a class to an other when a converter exist for base classes for the other way
        /// and all combination of list and simple
        /// </summary>
        [Test]
        public void Test_CanCreateLink_ConverterSubClassInvert()
        {
            Test_CanCreateLink_TEST_ALL<FakeSubClassTo, FakeSubClassFrom>(false);
            Test_CanCreateLink_TEST_ALL<FakeClassTo, FakeSubClassFrom>(false);
            Test_CanCreateLink_TEST_ALL<FakeSubClassTo, FakeClassFrom>(false);
        }

        private void Test_CanCreateLink_TEST_ALL<F, T>(bool shouldSucceed)
        {
            Test_CanCreateLink_TEST<F, T>(shouldSucceed);
            Test_CanCreateLink_TEST<IEnumerable<F>, T>(shouldSucceed);
            Test_CanCreateLink_TEST<F, IEnumerable<T>>(shouldSucceed);
            Test_CanCreateLink_TEST<IEnumerable<F>, IEnumerable<T>>(shouldSucceed);
        }

        private void Test_CanCreateLink_TEST<F, T>(bool shouldSucceed)
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(F), new GraphNode(), AnchorType.ValueOut, this.graphEditorControllerMock.Object).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(T), new GraphNode(), AnchorType.ValueIn, this.graphEditorControllerMock.Object).Build();

            if (shouldSucceed)
                Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
            else
                Assert.IsFalse(GraphObjectConverter.CanCreateLink(from, to));
        }

        #endregion Can Create Link

        #region Try Convert

        [Test]
        public void Test_TryConvert_Simple()
        {
            object data = "Pomme";

            string res = GraphObjectConverter.TryConvert<string>(data);
            Assert.AreEqual("Pomme", res);
        }

        [Test]
        public void Test_TryConvert_ListToValue()
        {
            object data = new List<string> { "Pomme", "Poire" };

            string res = GraphObjectConverter.TryConvert<string>(data);

            Assert.AreEqual("Pomme", res);
        }

        [Test]
        public void Test_TryConvert_ValueToList()
        {
            object data = "Pomme";

            IEnumerable<string> res = GraphObjectConverter.TryConvert<IEnumerable<string>>(data);

            Assert.AreNotEqual(null, res);
            Assert.AreEqual(1, res.Count());
        }

        [Test]
        public void Test_TryConvert_IntToFloat()
        {
            int x = 98;

            float res = GraphObjectConverter.TryConvert<float>(x);

            Assert.AreEqual(98f, res);
        }

        [Test]
        public void Test_TryConvert_FloatToInt()
        {
            float x = 98f;

            int res = GraphObjectConverter.TryConvert<int>(x);

            Assert.AreEqual(98, res);
        }

        [Test]
        public void Test_TryConvert_Vector2To3()
        {
            Vector2 vec2 = Vector2.one;

            Vector3 res = GraphObjectConverter.TryConvert<Vector3>(vec2);

            Assert.AreEqual(new Vector3(1, 1, 0), res);
        }

        [Test]
        public void Test_TryConvert_Vector3To2()
        {
            var vec3 = new Vector3(1, 2, 3);

            Vector2 res = GraphObjectConverter.TryConvert<Vector2>(vec3);

            Assert.AreEqual(new Vector2(1, 2), res);
        }

        [Test]
        public void Test_TryConvert_Bool()
        {
            bool res = GraphObjectConverter.TryConvert<bool>(true);
            Assert.IsTrue(res);

            res = GraphObjectConverter.TryConvert<bool>(new GraphNode());
            Assert.IsFalse(res);

            res = GraphObjectConverter.TryConvert<bool>(1);
            Assert.IsTrue(res);
        }

        /// <summary>
        /// Check if a IEnumerable<B> can be converted to an IEnumerable<A> if B implements A
        /// </summary>
        [Test]
        public void Test_TryConvert_ListOfBToListOfA()
        {
            List<FakeSubClass> listOfB = new() { new FakeSubClass(), new FakeSubClass() };

            IEnumerable<FakeClass> listOfA = GraphObjectConverter.TryConvert<IEnumerable<FakeClass>>(listOfB);
            Assert.NotNull(listOfA);
            Assert.AreEqual(listOfA.Count(), listOfB.Count);

            for (int i = 0; i < listOfB.Count; i++)
                Assert.AreEqual(listOfB[i], listOfA.ElementAt(i));
        }

        /// <summary>
        /// Check if a IEnumerable<B> can be converted to an IEnumerable<A> if B implements A
        /// </summary>
        [Test]
        public void Test_TryConvert_ListOfnull()
        {
            List<FakeSubClass> listOfB = null;

            IEnumerable<FakeClass> listOfA = GraphObjectConverter.TryConvert<IEnumerable<FakeClass>>(listOfB);
            Assert.Null(listOfA);
        }

        /// <summary>
        /// Check if a IEnumerable<B> can be converted to an IEnumerable<A> if B implements A
        /// </summary>
        [Test]
        public void Test_TryConvert_ListEmpty()
        {
            List<FakeSubClass> listOfB = new();

            IEnumerable<FakeClass> listOfA = GraphObjectConverter.TryConvert<IEnumerable<FakeClass>>(listOfB);
            Assert.NotNull(listOfA);
            Assert.AreEqual(listOfA.Count(), listOfB.Count);
        }

        /// <summary>
        /// Check if a IEnumerable<B> can be converted to an IEnumerable<A> if B implements A
        /// </summary>
        [Test]
        public void Test_TryConvert_Converter()
        {
            Test_TryConvert_Converter<FakeClassFrom, FakeClassFrom, FakeClassTo>();
            Test_TryConvert_Converter<FakeClassFrom, FakeSubClassFrom, FakeClassTo>();
            Test_TryConvert_Converter<FakeClassFrom, FakeClassFrom, FakeSubClassTo>();
            Test_TryConvert_Converter<FakeClassFrom, FakeSubClassFrom, FakeSubClassTo>();
        }

        private void Test_TryConvert_Converter<F, F2, T>() where F : class where F2 : F, new()
        {
            //TODO
            F Felement = new F2();
            T listOfA = GraphObjectConverter.TryConvert<T>(Felement);
            Assert.NotNull(listOfA);
        }

        [Test]
        public void Test_TryConvert_Converter_ListToValue()
        {
            object data = new List<FakeClassFrom> { new(), new() };

            FakeClassTo res = GraphObjectConverter.TryConvert<FakeClassTo>(data);
            Assert.NotNull(res);
        }

        [Test]
        public void Test_TryConvert_Converter_ValueToList()
        {
            FakeClassFrom data = new();

            IEnumerable<FakeClassTo> res = GraphObjectConverter.TryConvert<IEnumerable<FakeClassTo>>(data);

            Assert.IsNotNull(res);
            Assert.AreEqual(1, res.Count());
        }

        /// <summary>
        /// Check if a IEnumerable<B> can be converted to an IEnumerable<A> if B implements A
        /// </summary>
        [Test]
        public void Test_TryConvert_ListConverter()
        {
            Test_TryConvert_ListConverter<FakeClassFrom, FakeClassFrom, FakeClassTo>();
            Test_TryConvert_ListConverter<FakeClassFrom, FakeSubClassFrom, FakeClassTo>();
            Test_TryConvert_ListConverter<FakeClassFrom, FakeClassFrom, FakeSubClassTo>();
            Test_TryConvert_ListConverter<FakeClassFrom, FakeSubClassFrom, FakeSubClassTo>();
        }

        private void Test_TryConvert_ListConverter<F, F2, T>() where F : class where F2 : F, new()
        {
            //TODO
            List<F> listOfB = new() { new F2(), new F2() };

            IEnumerable<T> listOfA = GraphObjectConverter.TryConvert<IEnumerable<T>>(listOfB);
            Assert.NotNull(listOfA);
            Assert.AreEqual(listOfA.Count(), listOfB.Count);
        }

        #endregion Try Convert

        #region Try Convert Specific Conversion

        #region BoolConverterModule

        [Test]
        public void FloatToBool()
        {
            Assert.AreEqual(true, GraphObjectConverter.TryConvert<bool>(1f));
            Assert.AreEqual(false, GraphObjectConverter.TryConvert<bool>(0f));
        }

        [Test]
        public void DoubleToBool()
        {
            Assert.AreEqual(true, GraphObjectConverter.TryConvert<bool>(1.0));
            Assert.AreEqual(false, GraphObjectConverter.TryConvert<bool>(0.0));
        }

        [Test]
        public void ObjectToBool()
        {
            Assert.AreEqual(false, GraphObjectConverter.TryConvert<bool>(new object()));
        }

        #endregion

        #region ColorConverterModule

        [Test]
        public void Vector2ToColor()
        {
            Assert.AreEqual(new Color(.2f, .3f, 0f), GraphObjectConverter.TryConvert<Color>(new Vector2(.2f, .3f)));
        }

        [Test]
        public void Vector3ToColor()
        {
            Assert.AreEqual(new Color(.2f, .3f, .4f),
                GraphObjectConverter.TryConvert<Color>(new Vector3(.2f, .3f, .4f)));
        }

        [Test]
        public void Vector4ToColor()
        {
            Assert.AreEqual(new Color(.2f, .3f, .4f, .5f),
                GraphObjectConverter.TryConvert<Color>(new Vector4(.2f, .3f, .4f, .5f)));
        }

        [Test]
        public void ObjectToColor()
        {
            Assert.AreEqual(new Color(0f, 0f, 0f, 0f), GraphObjectConverter.TryConvert<Color>(new object()));
        }

        #endregion

        #region FloatConverterModule

        [Test]
        public void IntToFloat()
        {
            Assert.AreEqual(1f, GraphObjectConverter.TryConvert<float>(1));
        }

        [Test]
        public void DoubleToFloat()
        {
            Assert.AreEqual(1f, GraphObjectConverter.TryConvert<float>(1.0));
        }

        [Test]
        public void BoolToFloat()
        {
            Assert.AreEqual(1f, GraphObjectConverter.TryConvert<float>(true));
            Assert.AreEqual(0f, GraphObjectConverter.TryConvert<float>(false));
        }

        [Test]
        public void ObjectToFloat()
        {
            Assert.AreEqual(0f, GraphObjectConverter.TryConvert<float>(new object()));
        }

        #endregion

        #region IntConverterModule

        [Test]
        public void FloatToInt()
        {
            Assert.AreEqual(1, GraphObjectConverter.TryConvert<int>(1f));
        }

        [Test]
        public void DoubleToInt()
        {
            Assert.AreEqual(1, GraphObjectConverter.TryConvert<int>(1.0));
        }

        [Test]
        public void BoolToInt()
        {
            Assert.AreEqual(1, GraphObjectConverter.TryConvert<int>(true));
            Assert.AreEqual(0, GraphObjectConverter.TryConvert<int>(false));
        }

        [Test]
        public void ObjectToInt()
        {
            Assert.AreEqual(0, GraphObjectConverter.TryConvert<int>(new object()));
        }

        #endregion

        #region QuaternionConverterModule

        [Test]
        public void Vector2ToQuaternion()
        {
            Vector2 euler = new(45, 90);
            Quaternion quat = Quaternion.Euler(euler);
            Assert.AreEqual(quat, GraphObjectConverter.TryConvert<Quaternion>(euler));
        }

        [Test]
        public void Vector3ToQuaternion()
        {
            Vector3 euler = new(45, 90, 180);
            Quaternion quat = Quaternion.Euler(euler);
            Assert.AreEqual(quat, GraphObjectConverter.TryConvert<Quaternion>(euler));
        }

        [Test]
        public void Vector4ToQuaternion()
        {
            Vector4 euler = new(45, 90, 180);
            Quaternion quat = Quaternion.Euler(euler);
            Assert.IsTrue(Quaternion.Angle(quat, GraphObjectConverter.TryConvert<Quaternion>(new Vector4(quat.x, quat.y, quat.z, quat.z))) < .1f);
        }

        #endregion

        #region Vector2ConverterModule

        [Test]
        public void Vector4ToVector2([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z,
            [Random(-100f, 100f, 1)] float w)
        {
            Vector4 v4 = new(x, y, z, w);
            Vector2 v2 = new(x, y);

            Assert.IsTrue(Vector2.Distance(v2, GraphObjectConverter.TryConvert<Vector2>(v4)) <= Mathf.Epsilon);
        }

        [Test]
        public void Vector3ToVector2([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            Vector3 v3 = new(x, y, z);
            Vector2 v2 = new(x, y);

            Assert.IsTrue(Vector2.Distance(v2, GraphObjectConverter.TryConvert<Vector2>(v3)) <= Mathf.Epsilon);
        }

        [Test]
        public void ColorToVector2([Random(0f, 1f, 1)] float r,
            [Random(0f, 1f, 1)] float g,
            [Random(0f, 1f, 1)] float b,
            [Random(0f, 1f, 1)] float a)
        {
            Color c = new(r, g, b, a);
            Vector2 v2 = new(r, g);

            Assert.IsTrue(Vector2.Distance(v2, GraphObjectConverter.TryConvert<Vector2>(c)) <= Mathf.Epsilon);
        }

        [Test]
        public void QuaternionToVector2([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            Quaternion q = Quaternion.Euler(x, y, z);
            Vector2 v2 = GraphObjectConverter.TryConvert<Vector2>(q);

            Assert.IsTrue(Mathf.Abs(v2.x - q.x) <= Mathf.Epsilon);
            Assert.IsTrue(Mathf.Abs(v2.y - q.y) <= Mathf.Epsilon);
        }

        #endregion

        #region Vector3ConverterModule

        [Test]
        public void Vector2ToVector3([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y)
        {
            Vector2 v2 = new(x, y);
            Vector3 v3 = new(x, y, 0f);

            Assert.IsTrue(Vector3.Distance(v3, GraphObjectConverter.TryConvert<Vector3>(v2)) <= Mathf.Epsilon);
        }

        [Test]
        public void Vector4ToVector3([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z,
            [Random(-100f, 100f, 1)] float w)
        {
            Vector4 v4 = new(x, y, z, w);
            Vector3 v3 = new(x, y, z);

            Assert.IsTrue(Vector2.Distance(v3, GraphObjectConverter.TryConvert<Vector3>(v4)) <= Mathf.Epsilon);
        }

        [Test]
        public void ColorToVector3([Random(0f, 1f, 1)] float r,
            [Random(0f, 1f, 1)] float g,
            [Random(0f, 1f, 1)] float b,
            [Random(0f, 1f, 1)] float a)
        {
            Color c = new(r, g, b, a);
            Vector3 v3 = new(r, g, b);

            Assert.IsTrue(Vector3.Distance(v3, GraphObjectConverter.TryConvert<Vector3>(c)) <= Mathf.Epsilon);
        }

        [Test]
        public void QuaternionToVector3([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            Quaternion q = Quaternion.Euler(x, y, z);
            Vector3 v3 = new(x, y, z);
            Vector3 res = GraphObjectConverter.TryConvert<Vector3>(q);

            Assert.IsTrue(Quaternion.Angle(q, Quaternion.Euler(res)) <= Mathf.Epsilon, v3 + " vs " + res + " -> Angle : " + Quaternion.Angle(q, Quaternion.Euler(res)));
        }

        #endregion

        #region Vector4ConverterModule

        [Test]
        public void Vector2ToVector4([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y)
        {
            Vector2 v2 = new(x, y);
            Vector4 v4 = new(x, y, 0f, 0f);

            Assert.IsTrue(Vector4.Distance(v4, GraphObjectConverter.TryConvert<Vector4>(v2)) <= Mathf.Epsilon);
        }

        [Test]
        public void Vector3ToVector4([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            Vector3 v3 = new(x, y, z);
            Vector4 v4 = new(x, y, z, 0f);

            Assert.IsTrue(Vector2.Distance(v4, GraphObjectConverter.TryConvert<Vector4>(v3)) <= Mathf.Epsilon);
        }

        [Test]
        public void ColorToVector4([Random(0f, 1f, 1)] float r,
            [Random(0f, 1f, 1)] float g,
            [Random(0f, 1f, 1)] float b,
            [Random(0f, 1f, 1)] float a)
        {
            Color c = new(r, g, b, a);
            Vector4 v4 = new(r, g, b, a);

            Assert.IsTrue(Vector3.Distance(v4, GraphObjectConverter.TryConvert<Vector4>(c)) <= Mathf.Epsilon);
        }

        [Test]
        public void QuaternionToVector4([Random(-100f, 100f, 1)] float x,
            [Random(-100f, 100f, 1)] float y,
            [Random(-100f, 100f, 1)] float z)
        {
            Quaternion q = Quaternion.Euler(x, y, z);
            Vector4 v4 = GraphObjectConverter.TryConvert<Vector4>(q);

            Assert.IsTrue(Mathf.Abs(v4.x - q.x) <= Mathf.Epsilon);
            Assert.IsTrue(Mathf.Abs(v4.y - q.y) <= Mathf.Epsilon);
            Assert.IsTrue(Mathf.Abs(v4.z - q.z) <= Mathf.Epsilon);
            Assert.IsTrue(Mathf.Abs(v4.w - q.w) <= Mathf.Epsilon);
        }

        #endregion

        #endregion

        public class FakeClass
        {

        }

        public class FakeSubClass : FakeClass
        {

        }

        public class FakeClassFrom
        {

        }

        public class FakeSubClassFrom : FakeClassFrom
        {

        }

        public class FakeClassTo
        {

        }

        public class FakeSubClassTo : FakeClassTo
        {

        }

        public class FakeObjectConverter : GraphObjectConverterModule
        {
            public override bool CanHandle(Type from, Type to)
            {
                if (!typeof(FakeClassTo).IsAssignableFrom(to)) return false;

                return typeof(FakeClassFrom).IsAssignableFrom(from);
            }

            public override object TryConvert(object value)
            {
                return new FakeSubClassTo();
            }
        }
    }
}

