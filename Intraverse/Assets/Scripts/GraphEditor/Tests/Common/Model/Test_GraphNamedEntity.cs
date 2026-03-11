using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;
using System.Reflection;

namespace Common.Model
{
    [TestOf(typeof(GraphNamedEntity))]
    public class Test_GraphNamedEntity
    {
        [Test]
        public void SetFrom()
        {
            // GIVEN
            GraphNamedEntity template = new()
            {
                Name = "Name",
                Type = "Type",
                Data = "Data",
                Position = new Intraverse.GraphEditor.Common.Serializer.SerializableVector2(),
                Tooltip = "Tooltip",
                Filter = "Filter"
            };
            GraphNamedEntity entity = new();

            // WHEN
            entity.SetFrom(template);

            // THEN
            PropertyInfo[] properties = typeof(GraphNamedEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public);

            foreach (PropertyInfo property in properties)
            {
                Assert.AreEqual(property.GetValue(template), property.GetValue(entity), property.Name + " are not equal.");
            }
        }

        #region ContentEquals

        [Test]
        public void ContentEquals_Equals()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Name = "Name",
                Type = "Type",
                Data = "Data",
                Position = new Intraverse.GraphEditor.Common.Serializer.SerializableVector2(),
                Tooltip = "Tooltip",
                Filter = "Filter"
            };

            GraphNamedEntity entity2 = new()
            {
                Name = "Name",
                Type = "Type",
                Data = "Data",
                Position = new Intraverse.GraphEditor.Common.Serializer.SerializableVector2(),
                Tooltip = "Tooltip",
                Filter = "Filter"
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.True(equals);
        }

        [Test]
        public void ContentEquals_DifferentName()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Name = "Name",
            };

            GraphNamedEntity entity2 = new()
            {
                Name = "Name1",
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentType()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Type = "Type",
            };

            GraphNamedEntity entity2 = new()
            {
                Type = "Type1",
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentData()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Data = "Data",
            };

            GraphNamedEntity entity2 = new()
            {
                Data = "Data1",
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentPosition()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Position = new Intraverse.GraphEditor.Common.Serializer.SerializableVector2() { x = 1f, y = 2f },
            };

            GraphNamedEntity entity2 = new()
            {
                Position = new Intraverse.GraphEditor.Common.Serializer.SerializableVector2() { x = 2f, y = 2f },
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentTooltip()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Tooltip = "Tooltip",
            };

            GraphNamedEntity entity2 = new()
            {
                Tooltip = "Tooltip1",
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentFilter()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Filter = "Filter",
            };

            GraphNamedEntity entity2 = new()
            {
                Filter = "Filter1",
            };

            // WHEN
            bool equals = entity1.ContentEquals(entity2);

            // THEN
            Assert.False(equals);
        }

        [Test]
        public void ContentEquals_DifferentObject()
        {
            // GIVEN
            GraphNamedEntity entity1 = new()
            {
                Filter = "Filter",
            };

            // WHEN
            bool equals = entity1.ContentEquals(new GraphEntity());

            // THEN
            Assert.False(equals);
        }

        #endregion
    }
}