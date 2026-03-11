#if UNITY_REFERENCES
using Intraverse.GraphEditor.Common.Model;
using NUnit.Framework;
using UnityEngine;

namespace Common.Model
{
    [TestOf(typeof(GraphNode))]
    public class Test_GraphNode
    {
        [Test]
        public void SetFrom()
        {
            // GIVEN
            GraphNode template = new()
            {
                GraphId = 1,
                CustomViewType = "CustomView",
                Color = (Color.red, Color.green),
                Inputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
                Outputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueOut}
                },
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };
            GraphNode node = new();

            // WHEN
            node.SetFrom(template);

            // THEN
            Assert.IsTrue(node.ContentEquals(template));
        }

        [Test]
        public void ContentEquals_Equals()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                GraphId = 1,
                CustomViewType = "CustomView",
                Color = (Color.red, Color.green),
                Inputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
                Outputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueOut}
                },
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };
            GraphNode node2 = new()
            {
                GraphId = 1,
                CustomViewType = "CustomView",
                Color = (Color.red, Color.green),
                Inputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
                Outputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueOut}
                },
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsTrue(equals);
        }

        [Test]
        public void ContentEquals_DifferentGraphId()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                GraphId = 1
            };
            GraphNode node2 = new()
            {
                GraphId = 2
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentCustomViewType()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                CustomViewType = "CustomView",
            };
            GraphNode node2 = new()
            {
                CustomViewType = "CustomView1",
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentColor()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                Color = (Color.red, Color.green),
            };
            GraphNode node2 = new()
            {
                Color = (Color.red, Color.blue),
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentInputs()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                Inputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };
            GraphNode node2 = new()
            {
                Inputs = new()
                {
                    new GraphAnchor() { Name = "Anchor1", AnchorType = AnchorType.ValueIn}
                },
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentOutputs()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                Outputs = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueOut}
                },
            };
            GraphNode node2 = new()
            {
                Outputs = new()
                {
                    new GraphAnchor() { Name = "Anchor1", AnchorType = AnchorType.ValueOut}
                },
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentInternals()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };
            GraphNode node2 = new()
            {
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor1", AnchorType = AnchorType.ValueIn}
                },
            };

            // WHEN
            bool equals = node1.ContentEquals(node2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentObject()
        {
            // GIVEN
            GraphNode node1 = new()
            {
                Internal = new()
                {
                    new GraphAnchor() { Name = "Anchor", AnchorType = AnchorType.ValueIn}
                },
            };

            // WHEN
            bool equals = node1.ContentEquals(new GraphAnchor());

            // THEN
            Assert.IsFalse(equals);
        }
    }
}
#endif