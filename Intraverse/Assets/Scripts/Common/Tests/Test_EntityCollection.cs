using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Common.Tests
{
    [TestOf(typeof(EntityCollection<>))]
    public class Test_EntityCollection
    {
        private class Foo { }

        private class Bar : Foo { }

        #region Register

        [Test]
        public void Register_ValidEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();

            // WHEN
            ulong id = collection.Register(foo);

            // THEN
            Assert.GreaterOrEqual(id, EntityCollection<Foo>.STARTING_ID);
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.AreEqual(foo, collection.GetEntity(id));
        }

        [Test]
        public void Register_NullEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();

            // WHEN
            ulong id = collection.Register(null);

            // THEN
            Assert.GreaterOrEqual(id, EntityCollection<Foo>.STARTING_ID);
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.IsNull(collection.GetEntity(id));
        }

        [Test]
        public void Register_ValidKey_ValidEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = 55UL;

            // WHEN
            ulong resId = collection.Register(id, foo);

            // THEN
            Assert.GreaterOrEqual(id, resId);
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.AreEqual(foo, collection.GetEntity(id));
        }

        [Test]
        public void Register_ValidKey_NullEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            ulong id = 55UL;

            // WHEN
            ulong resId = collection.Register(id, null);

            // THEN
            Assert.GreaterOrEqual(id, resId);
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.IsNull(collection.GetEntity(id));
        }

        [Test]
        public void Register_AlreadyUsedKey_ValidEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo1 = new(), foo2 = new();
            ulong id = 55UL;
            _ = collection.Register(id, foo1);

            // WHEN
            TestDelegate action = () => _ = collection.Register(id, foo2);

            // THEN
            Assert.Throws<ImpossibleToRegisterEntityException>(action);
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.AreEqual(foo1, collection.GetEntity(id));
        }

        #endregion

        #region Unregister

        [Test]
        public void Unregister_ValidKey()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = collection.Register(foo);

            // WHEN
            collection.Unregister(id);

            // THEN
            Assert.AreEqual(0, collection.GetEntities().Count());
            Assert.IsNull(collection.GetEntity(id));
        }

        [Test]
        public void Unregister_NonExistingKey()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = collection.Register(foo);

            // WHEN
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Error, $"Impossible to unregister entity with key 2");
            collection.Unregister(id + 1);

            // THEN
            Assert.AreEqual(1, collection.GetEntities().Count());
            Assert.AreEqual(foo, collection.GetEntity(id));
        }

        #endregion

        #region GetEntity

        [Test]
        public void GetEntity()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = collection.Register(foo);

            // WHEN
            Foo res = collection.GetEntity(id);

            // THEN
            Assert.AreEqual(foo, res);
        }

        [Test]
        public void GetEntity_NonExistingKey()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = collection.Register(foo);

            // WHEN
            Foo res = collection.GetEntity(id + 1);

            // THEN
            Assert.IsNull(res);
        }

        [Test]
        public void GetEntityAs()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Bar bar = new();
            ulong id = collection.Register(bar);

            // WHEN
            Bar res = collection.GetEntity<Bar>(id);

            // THEN
            Assert.IsNotNull(res);
            Assert.AreEqual(bar, res);
        }

        [Test]
        public void GetEntityAs_NonExistingKey()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Bar bar = new();
            ulong id = collection.Register(bar);

            // WHEN
            Bar res = collection.GetEntity<Bar>(id + 1);

            // THEN
            Assert.IsNull(res);
        }

        #endregion

        #region GetEntities

        [Test]
        public void GetEntities()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            List<Foo> foos = new();
            for (int i = 0; i < 10; i++)
            {
                Foo foo = new();
                foos.Add(foo);
                collection.Register(foo);
            }

            // WHEN
            IEnumerable<Foo> entities = collection.GetEntities<Foo>();

            // THEN
            Assert.IsNotNull(entities);
            Assert.AreEqual(foos.Count, entities.Count());
            IEnumerable<Foo> intersection = entities.Intersect(foos);
            Assert.AreEqual(foos.Count, intersection.Count());
        }

        [Test]
        public void GetEntitiesAs()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            List<Bar> bars = new();
            for (int i = 0; i < 10; i++)
            {
                Bar bar = new();
                bars.Add(bar);
                collection.Register(bar);
            }

            // WHEN
            IEnumerable<Bar> entities = collection.GetEntities<Bar>();

            // THEN
            Assert.IsNotNull(entities);
            Assert.AreEqual(bars.Count, entities.Count());
            IEnumerable<Bar> intersection = entities.Intersect(bars);
            Assert.AreEqual(bars.Count, intersection.Count());
        }

        #endregion

        #region Clear

        [Test]
        public void Clear()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            List<ulong> ids = new();
            for (int i = 0; i < 10; i++)
            {
                Foo foo = new();
                ids.Add(collection.Register(foo));
            }

            // WHEN
            collection.Clear();

            // THEN
            Assert.AreEqual(0, collection.GetEntities().Count());
            foreach (ulong id in ids)
            {
                Assert.IsNull(collection.GetEntity(id));
            }
        }

        #endregion

        #region GenerateUniqueKey

        [Test]
        public void GenerateUniqueKey()
        {
            // GIVEN
            EntityCollection<Foo> collection = new();
            Foo foo = new();
            ulong id = collection.Register(foo);
            List<ulong> ids = new();

            // WHEN
            for (int i = 0; i < 100; i++)
            {
                ids.Add(collection.Register(foo));
            }

            // THEN
            Assert.IsFalse(ids.Contains(id));
        }

        #endregion
    }
}
