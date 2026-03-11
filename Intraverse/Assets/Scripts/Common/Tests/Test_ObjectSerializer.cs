using Intraverse.Common.Serialization;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Intraverse.Common.Tests.Serialization
{
    public class Test_ObjectSerializer
    {
        public static List<ObjectSerializerModule> modules;

        [SetUp]
        public void SetUp()
        {
            modules = new()
            {
                new BaseObjectSerializerModule(),
                new EnumSerializerModule()
            };

            foreach (ObjectSerializerModule module in modules)
                ObjectSerializer.AddModule(module);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (ObjectSerializerModule module in modules)
                ObjectSerializer.RemoveModule(module);

            modules.Clear();
        }

        [Test]
        public void SerializeListColor()
        {
            List<Color> colors = new() { Color.blue, Color.red };

            string serialized = ObjectSerializer.Serialize(colors);
            List<Color> result = ObjectSerializer.Deserialize<List<Color>>(serialized);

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

            string serialized = ObjectSerializer.Serialize(type);
            Type result = ObjectSerializer.Deserialize<Type>(serialized);

            Assert.AreEqual(type, result);
        }

        [Test]
        public void SerializeEnum()
        {
            string serialized = ObjectSerializer.Serialize(ShadowQuality.HardOnly);
            ShadowQuality result = ObjectSerializer.Deserialize<ShadowQuality>(serialized);

            Assert.AreEqual(ShadowQuality.HardOnly, result);
        }

        [Test]
        public void SerializeString()
        {
            Assert.AreEqual("pomme", ObjectSerializer.Deserialize<string>("pomme"));
        }

        [Test]
        public void SerializeInt()
        {
            Assert.AreEqual(4, ObjectSerializer.Deserialize<int>("4"));
        }

        [Test]
        public void SerializeUlong()
        {
            Assert.AreEqual((ulong)4, ObjectSerializer.Deserialize<ulong>("4"));
        }

        [Test]
        public void SerializeUint()
        {
            Assert.AreEqual((uint)4, ObjectSerializer.Deserialize<uint>("4"));
        }

        [Test]
        public void SerializeFloat()
        {
            Assert.AreEqual(4f, ObjectSerializer.Deserialize<uint>("4"));
        }

        [Test]
        public void SerializeBool()
        {
            Assert.AreEqual(true, ObjectSerializer.Deserialize<bool>("true"));
        }

        [Test]
        public void SerializeVector2()
        {
            Vector2 data = new(UnityEngine.Random.Range(-100f, 100f), UnityEngine.Random.Range(-100f, 100f));
            string serialized = ObjectSerializer.Serialize(data);

            Assert.IsTrue(Vector2.Distance(data, ObjectSerializer.Deserialize<Vector2>(serialized)) < 0.01f);
        }

        [Test]
        public void SerializeVector3()
        {
            Vector3 data = new(UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f));
            string serialized = ObjectSerializer.Serialize(data);

            Assert.IsTrue(Vector3.Distance(data, ObjectSerializer.Deserialize<Vector3>(serialized)) < 0.01f);
        }

        [Test]
        public void SerializeQuaternion()
        {
            Quaternion data = new(UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f));

            string serialized = ObjectSerializer.Serialize(data);

            Assert.IsTrue(Quaternion.Angle(data, ObjectSerializer.Deserialize<Quaternion>(serialized)) < 0.01f);
        }

        [Test]
        public void SerializeColor()
        {
            Color data = new(UnityEngine.Random.Range(0f, 1f),
                UnityEngine.Random.Range(0f, 1f),
                UnityEngine.Random.Range(0f, 1f),
                UnityEngine.Random.Range(0f, 1f));

            string serialized = ObjectSerializer.Serialize(data);

            Assert.IsTrue(data == ObjectSerializer.Deserialize<Color>(serialized));
        }
    }
}

