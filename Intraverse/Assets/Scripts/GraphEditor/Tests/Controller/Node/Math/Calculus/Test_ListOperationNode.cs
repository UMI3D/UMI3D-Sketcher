using Intraverse.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Math.Calculus;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;

namespace Controller.Node.Math.Calculus
{
    [TestOf(typeof(ListOperationNode))]
    public class Test_ListOperationNode : AbstractNodeTester
    {
        #region SetList

        [Test]
        public void SetListA()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            List<int> list = new() { 1, 2, 3 };
            GraphAnchor from = new() { Type = list.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, from);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);

            // WHEN
            node.Inputs[2].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[2].Trigger(list);

            // THEN
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        [Test]
        public void SetListB()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            List<int> list = new() { 1, 2, 3 };
            GraphAnchor from = new() { Type = list.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, from);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);

            // WHEN
            node.Inputs[3].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[3].Trigger(list);

            // THEN
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        [Test]
        public void SetListA_And_B()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            List<int> listA = new() { 1, 2, 3 };
            List<int> listB = new() { 1, 2, 3 };
            GraphAnchor fromA = new() { Type = listA.GetType().AssemblyQualifiedName };
            GraphAnchor fromB = new() { Type = listA.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, fromA);
            entities.Register(3, fromB);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);

            // WHEN
            node.Inputs[2].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[2].Trigger(listA);
            node.Inputs[2].Links.Add(new());
            node.Inputs[3].NotifyLinkCreated(new GraphLink() { From = 3 });
            node.Inputs[3].Trigger(listB);

            // THEN
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        [Test]
        public void ResetList_OtherNotLinked()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            List<int> listA = new() { 1, 2, 3 };
            GraphAnchor from = new() { Type = listA.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, from);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);
            node.Inputs[2].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[2].Trigger(listA);

            // WHEN
            node.Inputs[2].NotifyLinkDeleted();

            // THEN
            Assert.AreEqual(typeof(IEnumerable<object>).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(IEnumerable<object>).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual(typeof(IEnumerable<object>).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        [Test]
        public void ResetList_OtherLinked()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            List<int> listA = new() { 1, 2, 3 };
            List<int> listB = new() { 1, 2, 3 };
            GraphAnchor fromA = new() { Type = listA.GetType().AssemblyQualifiedName };
            GraphAnchor fromB = new() { Type = listA.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, fromA);
            entities.Register(3, fromB);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);
            node.Inputs[2].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[2].Trigger(listA);
            node.Inputs[2].Links.Add(new());
            node.Inputs[3].NotifyLinkCreated(new GraphLink() { From = 3 });
            node.Inputs[3].Trigger(listB);
            node.Inputs[3].Links.Add(new());

            // WHEN
            node.Inputs[3].NotifyLinkDeleted();

            // THEN
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[2].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Inputs[3].Type);
            Assert.AreEqual(typeof(IEnumerable<int>).AssemblyQualifiedName, node.Outputs[1].Type);
        }

        #endregion

        #region CanLink

        [Test]
        public void CanLink_Valid_OtherAnchorEmpty()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(List<int>).AssemblyQualifiedName
            };

            // WHEN
            bool? canLink = node.Inputs[2].CanLink.Invoke(from, node.Inputs[2]);

            Assert.IsTrue(canLink.HasValue);
            Assert.IsTrue(canLink.Value);
        }

        [Test]
        public void CanLink_NonValid_NonGenericType()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(int).AssemblyQualifiedName
            };

            // WHEN
            bool? canLink = node.Inputs[2].CanLink.Invoke(from, node.Inputs[2]);

            Assert.IsTrue(canLink.HasValue);
            Assert.IsFalse(canLink.Value);
        }

        [Test]
        public void CanLink_Valid_OtherAnchorSet()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(List<int>).AssemblyQualifiedName
            };
            node.Inputs[3].Type = typeof(IEnumerable<int>).AssemblyQualifiedName;
            node.Inputs[3].Trigger(new List<int>());

            // WHEN
            bool? canLink = node.Inputs[2].CanLink.Invoke(from, node.Inputs[2]);

            Assert.IsTrue(canLink.HasValue);
            Assert.IsTrue(canLink.Value);
        }

        [Test]
        public void CanLink_NonValid_OtherAnchorSet()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);
            GraphAnchor from = new()
            {
                Type = typeof(List<int>).AssemblyQualifiedName
            };
            node.Inputs[3].Type = typeof(IEnumerable<string>).AssemblyQualifiedName;
            node.Inputs[3].Trigger(new List<string>());

            // WHEN
            bool? canLink = node.Inputs[2].CanLink.Invoke(from, node.Inputs[2]);

            Assert.IsTrue(canLink.HasValue);
            Assert.IsFalse(canLink.Value);
        }

        #endregion

        #region SetMode

        [Test]
        public void SetMode_Addition()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(ListOperationNode.ListOperationMode.Addition);

            // THEN
            Assert.AreEqual(ListOperationNode.ADDITION_LABEL, node.Outputs[1].Name);
        }

        [Test]
        public void SetMode_Subtraction()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(ListOperationNode.ListOperationMode.Subtraction);

            // THEN
            Assert.AreEqual(ListOperationNode.SUBSTRACTION_LABEL, node.Outputs[1].Name);
        }

        [Test]
        public void SetMode_Union()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(ListOperationNode.ListOperationMode.Union);

            // THEN
            Assert.AreEqual(ListOperationNode.UNION_LABEL, node.Outputs[1].Name);
        }

        [Test]
        public void SetMode_Intersection()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(ListOperationNode.ListOperationMode.Intersection);

            // THEN
            Assert.AreEqual(ListOperationNode.INTERSECTION_LABEL, node.Outputs[1].Name);
        }

        [Test]
        public void SetMode_Complement()
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[1].Trigger(ListOperationNode.ListOperationMode.Complement);

            // THEN
            Assert.AreEqual(ListOperationNode.COMPLEMENT_LABEL, node.Outputs[1].Name);
        }

        #endregion

        #region Trigger

        [Test]
        public void Trigger_Union()
        {
            Trigger_Test(ListOperationNode.ListOperationMode.Union,
                new List<int>() { 1, 2, 3 },
                new List<int>() { 3, 4, 5 },
                new List<int>() { 1, 2, 3, 4, 5 });
        }

        [Test]
        public void Trigger_Addition()
        {
            Trigger_Test(ListOperationNode.ListOperationMode.Addition,
                new List<int>() { 1, 2, 3 },
                new List<int>() { 3, 4, 5 },
                new List<int>() { 1, 2, 3, 3, 4, 5 });
        }

        [Test]
        public void Trigger_Subtraction()
        {
            Trigger_Test(ListOperationNode.ListOperationMode.Subtraction,
                new List<int>() { 1, 2, 3, 3 },
                new List<int>() { 3, 4, 5 },
                new List<int>() { 1, 2, 3 });
        }

        [Test]
        public void Trigger_Complement()
        {
            Trigger_Test(ListOperationNode.ListOperationMode.Complement,
                new List<int>() { 1, 2, 3, 3 },
                new List<int>() { 3, 4, 5 },
                new List<int>() { 1, 2 });
        }

        [Test]
        public void Trigger_Intersection()
        {
            Trigger_Test(ListOperationNode.ListOperationMode.Intersection,
                new List<int>() { 1, 2, 3 },
                new List<int>() { 3, 4, 5 },
                new List<int>() { 3 });
        }

        private void Trigger_Test<T>(ListOperationNode.ListOperationMode mode, List<T> listA, List<T> listB, List<T> expected)
        {
            // GIVEN
            ListOperationNode node = new(this.graphControllerMock.Object);

            GraphAnchor fromA = new() { Type = listA.GetType().AssemblyQualifiedName };
            GraphAnchor fromB = new() { Type = listB.GetType().AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(2, fromA);
            entities.Register(3, fromB);
            this.graphControllerMock.Setup(c => c.Entities).Returns(entities);

            node.Inputs[2].Links.Add(new());
            node.Inputs[2].NotifyLinkCreated(new GraphLink() { From = 2 });
            node.Inputs[2].Trigger(listA);
            node.Inputs[3].Links.Add(new());
            node.Inputs[3].NotifyLinkCreated(new GraphLink() { From = 3 });
            node.Inputs[3].Trigger(listB);
            bool output = false;
            node.Outputs[0].AddTriggerOutputListener(() => output = true);
            node.Inputs[1].Trigger(mode);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(output);
            IList res = node.Outputs[1].Value as IList;
            Assert.IsNotNull(res);
            Assert.AreEqual(expected.Count, res.Count);
            foreach (T item in expected)
            {
                Assert.IsTrue(res.Contains(item));
            }
        }

        #endregion
    }
}