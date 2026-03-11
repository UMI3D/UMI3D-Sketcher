using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;

namespace Common.Model
{
    [TestOf(typeof(GraphLink))]
    public class Test_GraphLink
    {
        [Test]
        public void SetContentFrom()
        {
            // GIVEN
            GraphLink template = new()
            {
                From = 1,
                To = 3,
                IsDisplayedAsLine = true,
            };
            GraphLink link = new();

            // WHEN
            template.SetContentFrom(link);

            // THEN
            Assert.IsTrue(template.ContentEquals(link));
        }

        [Test]
        public void ContentEquals_Equals()
        {
            // GIVEN
            GraphLink link1 = new()
            {
                From = 1,
                To = 3,
                IsDisplayedAsLine = true,
            };

            GraphLink link2 = new()
            {
                From = 1,
                To = 3,
                IsDisplayedAsLine = true,
            };

            // WHEN
            bool equals = link1.ContentEquals(link2);

            // THEN
            Assert.IsTrue(equals);
        }

        [Test]
        public void ContentEquals_DifferentFrom()
        {
            // GIVEN
            GraphLink link1 = new()
            {
                From = 1
            };

            GraphLink link2 = new()
            {
                From = 2
            };

            // WHEN
            bool equals = link1.ContentEquals(link2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentTo()
        {
            // GIVEN
            GraphLink link1 = new()
            {
                To = 1
            };

            GraphLink link2 = new()
            {
                To = 2
            };

            // WHEN
            bool equals = link1.ContentEquals(link2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentIsDisplayedAsLine()
        {
            // GIVEN
            GraphLink link1 = new()
            {
                IsDisplayedAsLine = true
            };

            GraphLink link2 = new()
            {
                IsDisplayedAsLine = false
            };

            // WHEN
            bool equals = link1.ContentEquals(link2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentObject()
        {
            // GIVEN
            GraphLink link1 = new()
            {
                IsDisplayedAsLine = true
            };

            // WHEN
            bool equals = link1.ContentEquals(new GraphNode());

            // THEN
            Assert.IsFalse(equals);
        }
    }
}
