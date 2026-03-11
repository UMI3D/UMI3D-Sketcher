using Intraverse.GraphEditor.Common.Serializer;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Graph.Serialization
{
    public class Test_GraphObjectSerializer
    {
        public static List<GraphObjectSerializerModule> modules;

        [SetUp]
        public void SetUp()
        {
            modules = new()
            {
                new BaseGraphObjectSerializerModule(),
                new EnumSerializerModule(),
                new DropdownTypeSerializerModule()
            };

            foreach (GraphObjectSerializerModule module in modules)
                GraphObjectSerializer.AddModule(module);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GraphObjectSerializerModule module in modules)
                GraphObjectSerializer.RemoveModule(module);

            modules.Clear();
        }

        [Test]
        public void SerializeListColor()
        {
            List<Color> colors = new() { Color.blue, Color.red };

            string serialized = GraphObjectSerializer.TrySerialize(colors);
            List<Color> result = GraphObjectSerializer.TryDeserialize<List<Color>>(serialized);

            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(typeof(List<Color>), result.GetType());
            Assert.AreEqual(result[0], Color.blue);
            Assert.AreEqual(result[1], Color.red);
        }

        [Test]
        public void SerializeType()
        {
            Type type = typeof(GameObject);

            string serialized = GraphObjectSerializer.TrySerialize(type);
            Type result = GraphObjectSerializer.TryDeserialize<Type>(serialized);

            Debug.Log("SERIALIED" + serialized);

            Assert.AreEqual(type, result);
        }
    }
}

