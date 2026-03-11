using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;

namespace Common.Model
{
    [TestOf(typeof(GraphVariable))]
    public class Test_GraphVariable
    {
        [Test]
        public void ContentEquals_Equals()
        {
            // GIVEN
            GraphVariable var1 = new()
            {
                GraphVariableType = GraphVariableType.Input,
                Editable = false,
                IsLaunchParameter = true,
            };
            GraphVariable var2 = new()
            {
                GraphVariableType = GraphVariableType.Input,
                Editable = false,
                IsLaunchParameter = true,
            };

            // WHEN
            bool equals = var1.ContentEquals(var2);

            // THEN
            Assert.IsTrue(equals);
        }

        [Test]
        public void ContentEquals_DifferentObject()
        {
            // GIVEN
            GraphVariable var1 = new()
            {
                GraphVariableType = GraphVariableType.Input
            };

            // WHEN
            bool equals = var1.ContentEquals(new GraphNode());

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentType()
        {
            // GIVEN
            GraphVariable var1 = new()
            {
                GraphVariableType = GraphVariableType.Input
            };
            GraphVariable var2 = new()
            {
                GraphVariableType = GraphVariableType.Output
            };

            // WHEN
            bool equals = var1.ContentEquals(var2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentEditable()
        {
            // GIVEN
            GraphVariable var1 = new()
            {
                Editable = true
            };
            GraphVariable var2 = new()
            {
                Editable = false
            };

            // WHEN
            bool equals = var1.ContentEquals(var2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentIsLaunchParameter()
        {
            // GIVEN
            GraphVariable var1 = new()
            {
                IsLaunchParameter = true
            };
            GraphVariable var2 = new()
            {
                IsLaunchParameter = false
            };

            // WHEN
            bool equals = var1.ContentEquals(var2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void SetFrom()
        {
            // GIVEN
            GraphVariable template = new()
            {
                GraphVariableType = GraphVariableType.Input,
                Editable = true,
                IsLaunchParameter = true
            };
            GraphVariable var2 = new();

            // WHEN
            var2.SetFrom(template);

            // THEN
            Assert.IsTrue(var2.ContentEquals(template));
        }
    }
}
