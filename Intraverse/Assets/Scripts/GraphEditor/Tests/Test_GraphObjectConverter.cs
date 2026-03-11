using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Converter;
using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Intraverse.GraphEditor.Common.GraphObjectConverter;

namespace Converter
{
    public class Test_GraphObjectConverter : MonoBehaviour
    {
        List<GraphObjectConverterModule> modules = new();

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

            foreach (GraphObjectConverterModule module in this.modules)
            {
                GraphObjectConverter.AddModule(module);
            }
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

        [Test]
        public void Test_CanCreateLink_Null()
        {
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(null, null));
        }

        [Test]
        public void Test_CanCreateLink_AnchorType()
        {
            GraphAnchor fromVal = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor toVal = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(fromVal, fromVal));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toVal, toVal));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toVal, fromVal));
            Assert.IsTrue(GraphObjectConverter.CanCreateLink(fromVal, toVal));

            GraphAnchor fromTrigger = new GraphAnchorBuilder("Out", typeof(object), new(), AnchorType.TriggerOut).Build();
            GraphAnchor toTrigger = new GraphAnchorBuilder("In", typeof(object), new(), AnchorType.TriggerIn).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(fromTrigger, fromTrigger));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toTrigger, toTrigger));
            Assert.IsFalse(GraphObjectConverter.CanCreateLink(toTrigger, fromTrigger));
            Assert.IsTrue(GraphObjectConverter.CanCreateLink(fromTrigger, toTrigger));
        }

        [Test]
        public void Test_CanCreateLink_Type()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(string), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(int), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsFalse(GraphObjectConverter.CanCreateLink(from, to));

            from = new GraphAnchorBuilder("Out", typeof(string), new GraphNode(), AnchorType.ValueOut).Build();
            to = new GraphAnchorBuilder("In", typeof(object), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_Number()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(float), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(int), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(int).AssemblyQualifiedName;
            to.Type = typeof(float).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_Vector()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(Vector3), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(Vector2), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(Vector2).AssemblyQualifiedName;
            to.Type = typeof(Color).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_List()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(string), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(string).AssemblyQualifiedName;
            to.Type = typeof(IEnumerable<string>).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

        [Test]
        public void Test_CanCreateLink_List2()
        {
            GraphAnchor from = new GraphAnchorBuilder("Out", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueOut).Build();
            GraphAnchor to = new GraphAnchorBuilder("In", typeof(IEnumerable<string>), new GraphNode(), AnchorType.ValueIn).Build();

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));

            from.Type = typeof(IEnumerable).AssemblyQualifiedName;
            to.Type = typeof(IEnumerable).AssemblyQualifiedName;

            Assert.IsTrue(GraphObjectConverter.CanCreateLink(from, to));
        }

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
    }
}

