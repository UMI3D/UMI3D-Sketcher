using Intraverse.GraphEditor.Common.Interface;
using Intraverse.GraphEditor.Common.Model;
using Moq;
using NUnit.Framework;

namespace Common.Model
{
    [TestOf(typeof(GraphAnchor))]
    public class Test_GraphAnchor
    {
        private Mock<IGraphEditorController> controller;

        [SetUp]
        public void Setup()
        {
            this.controller = new Mock<IGraphEditorController>();
        }

        #region ContentEquals

        [Test]
        public void ContentEquals_Equals()
        {

            // GIVEN
            GraphAnchor anchor1 = new()
            {
                NodeId = 1,
                ValueDisplayed = true,
                MultipleLink = true,
                ValueInteractable = true,
                AnchorType = AnchorType.ValueIn,
                Value = 5
            };

            GraphAnchor anchor2 = new()
            {
                NodeId = 1,
                ValueDisplayed = true,
                MultipleLink = true,
                ValueInteractable = true,
                AnchorType = AnchorType.ValueIn,
                Value = 5
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsTrue(equals);
        }

        [Test]
        public void ContentEquals_DifferentNodeId()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                NodeId = 1,
            };

            GraphAnchor anchor2 = new()
            {
                NodeId = 2,
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentValueDisplayed()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                ValueDisplayed = true,
            };

            GraphAnchor anchor2 = new()
            {
                ValueDisplayed = false,
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentMultipleLink()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                MultipleLink = true,
            };

            GraphAnchor anchor2 = new()
            {
                MultipleLink = false,
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentValueInteractable()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                ValueInteractable = true,
            };

            GraphAnchor anchor2 = new()
            {
                ValueInteractable = false,
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentAnchorType()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                AnchorType = AnchorType.ValueIn,
            };

            GraphAnchor anchor2 = new()
            {
                AnchorType = AnchorType.ValueOut,
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentValue()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                Value = 5
            };

            GraphAnchor anchor2 = new()
            {
                Value = 6
            };

            // WHEN
            bool equals = anchor1.ContentEquals(anchor2);

            // THEN
            Assert.IsFalse(equals);
        }

        [Test]
        public void ContentEquals_DifferentObject()
        {
            // GIVEN
            GraphAnchor anchor1 = new()
            {
                Value = 5
            };

            // WHEN
            bool equals = anchor1.ContentEquals(new GraphNode());

            // THEN
            Assert.IsFalse(equals);
        }

        #endregion

        #region SetValue

        [Test]
        public void SetValue()
        {
            // GIVEN
            GraphAnchor observer = new();
            bool triggered = false;
            observer.OnTrigger = (GraphAnchor a, object newValue) => triggered = true;
            GraphAnchor anchor = new();
            anchor.Observers.Add(observer);

            // WHEN
            anchor.Value = 5;

            // THEN
            Assert.IsTrue(triggered);
        }

        [Test]
        public void SetValue_Same()
        {
            // GIVEN
            GraphAnchor anchor = new() { Value = 5 };
            GraphAnchor observer = new();
            bool triggered = false;
            observer.OnTrigger = (GraphAnchor a, object newValue) => triggered = true;
            anchor.Observers.Add(observer);

            // WHEN
            anchor.Value = 5;

            // THEN
            Assert.IsFalse(triggered);
        }

        [Test]
        public void TriggerObservers_StackOverflow()
        {
            // GIVEN
            Assert.IsNotNull(this.controller);
            this.controller.Setup(c => c.GetGraph(It.IsAny<ulong>())).Returns(new Graph());
            GraphAnchor anchor = new() { GraphId = 1 };
            anchor.SetEditorController(this.controller.Object);
            GraphAnchor observer = new();
            anchor.Observers.Add(observer);

            // WHEN
            TestDelegate action = () =>
            {
                for (int i = 0; i < GraphAnchor.MAX_ITERATION_BY_FRAME + 1; i++)
                {
                    anchor.TriggerObservers();
                }
            };

            // THEN
            Assert.DoesNotThrow(action);
#if UNITY_REFERENCES
            this.controller.Verify(c => c.NotifyError(It.IsAny<string>()), Times.Once());
#else
            UnityEngine.Debug.LogError("No stackOverflow error notification in non-Unity environment.");
#endif
        }

        [Test]
        public void TriggerObservers_NoStackOverflow()
        {
            // GIVEN
            GraphAnchor anchor = new();
            GraphAnchor observer = new();
            anchor.Observers.Add(observer);

            // WHEN
            TestDelegate action = () =>
            {
                for (int i = 0; i < GraphAnchor.MAX_ITERATION_BY_FRAME - 1; i++)
                {
                    anchor.TriggerObservers();
                }
            };

            // THEN
            Assert.DoesNotThrow(action);
            this.controller.Verify(c => c.NotifyError(It.IsAny<string>()), Times.Never());
        }

        #endregion
    }
}
