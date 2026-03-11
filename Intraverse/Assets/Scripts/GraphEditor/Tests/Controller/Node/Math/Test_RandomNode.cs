using Intraverse.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller.Node.Math;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using UnityEngine;

#if !UNITY_REFERENCES
using Vector2 = Intraverse.Common.Common.Vector2;
using Vector3 = Intraverse.Common.Common.Vector3;
using Vector4 = Intraverse.Common.Common.Vector4;
using Quaternion = Intraverse.Common.Common.Quaternion;
#endif

namespace Controller.Node.Math
{
    [TestOf(typeof(RandomNode))]
    public class Test_RandomNode : AbstractNodeTester
    {
        [Test]
        public void CanLink()
        {
            RandomNode node = new(this.graphControllerMock.Object);

            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(bool).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(float).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(int).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(short).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(uint).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(ulong).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(ushort).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(Vector2).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(Vector3).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(Vector4).AssemblyQualifiedName }).Value);
            Assert.IsTrue(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(Quaternion).AssemblyQualifiedName }).Value);

            Assert.IsFalse(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(string).AssemblyQualifiedName }).Value);
            Assert.IsFalse(node.Outputs[1].CanLink(node.Outputs[0], new GraphAnchor() { Type = typeof(object).AssemblyQualifiedName }).Value);
        }

        [Test]
        public void Link()
        {
            // GIVEN
            RandomNode node = new(this.graphControllerMock.Object);

            GraphAnchor to = new() { Id = 1, Type = typeof(float).AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(1, to);
            this.graphControllerMock.Setup(g => g.Entities).Returns(entities);

            // WHEN
            node.Outputs[1].NotifyLinkCreated(new GraphLink() { To = to.Id });

            // THEN
            string expectedType = typeof(float).AssemblyQualifiedName;
            Assert.AreEqual(expectedType, node.Outputs[1].Type);
            Assert.AreEqual(expectedType, node.Inputs[2].Type);
            Assert.AreEqual(expectedType, node.Inputs[3].Type);
        }

        private object Test<T, G>(bool useRange, G min, G max)
        {
            // GIVEN
            RandomNode node = new(this.graphControllerMock.Object);

            GraphAnchor to = new() { Id = 1, Type = typeof(T).AssemblyQualifiedName };
            EntityCollection<GraphEntity> entities = new();
            entities.Register(1, to);
            this.graphControllerMock.Setup(g => g.Entities).Returns(entities);
            node.Outputs[1].NotifyLinkCreated(new GraphLink() { To = to.Id });
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            node.Inputs[1].Trigger(useRange);
            node.Inputs[2].Trigger(min);
            node.Inputs[3].Trigger(max);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);

            return node.Outputs[1].Value;
        }

        [Test]
        public void Generate_Float_NoRange()
        {
            object f = Test<float, float>(false, 0f, 0f);

            Assert.IsTrue(f is float);
        }

        [Test]
        public void Generate_Float_Range()
        {
            object o = Test<float, float>(true, -10, 10);

            Assert.IsTrue(o is float);
            float f = (float)o;
            Assert.IsTrue(f >= -10, f.ToString());
            Assert.IsTrue(f < 10, f.ToString());
        }

        [Test]
        public void Generate_Int_NoRange()
        {
            object f = Test<int, int>(false, 0, 0);

            Assert.IsTrue(f is int);
        }

        [Test]
        public void Generate_Int_Range()
        {
            object o = Test<int, int>(true, -4, 4);

            Assert.IsTrue(o is int);
            int n = (int)o;
            Assert.IsTrue(n >= -4);
            Assert.IsTrue(n < 4);
        }

        [Test]
        public void Generate_Long_NoRange()
        {
            object f = Test<long, long>(false, 0, 0);

            Assert.IsTrue(f is long);
        }

        [Test]
        public void Generate_Long_Range()
        {
            object o = Test<long, long>(true, -4, 4);

            Assert.IsTrue(o is long);
            long n = (long)o;
            Assert.IsTrue(n >= -4);
            Assert.IsTrue(n < 4);
        }

        [Test]
        public void Generate_Short_NoRange()
        {
            object f = Test<short, short>(false, 0, 0);

            Assert.IsTrue(f is short);
        }

        [Test]
        public void Generate_Short_Range()
        {
            object o = Test<short, short>(true, -4, 4);

            Assert.IsTrue(o is short);
            short n = (short)o;
            Assert.IsTrue(n >= -4);
            Assert.IsTrue(n < 4);
        }

        [Test]
        public void Generate_UInt_NoRange()
        {
            object f = Test<uint, uint>(false, 0, 0);

            Assert.IsTrue(f is uint);
        }

        [Test]
        public void Generate_UInt_Range()
        {
            object o = Test<uint, uint>(true, 0, 4);

            Assert.IsTrue(o is uint);
            uint n = (uint)o;
            Assert.IsTrue(n >= 0);
            Assert.IsTrue(n < 4, n.ToString() + " was supposed to be in range [0; 4[");
        }

        [Test]
        public void Generate_ULong_NoRange()
        {
            object f = Test<ulong, ulong>(false, 0, 0);

            Assert.IsTrue(f is ulong);
        }

        [Test]
        public void Generate_ULong_Range()
        {
            object o = Test<ulong, ulong>(true, 0, 4);

            Assert.IsTrue(o is ulong);
            ulong n = (ulong)o;
            Assert.IsTrue(n >= 0);
            Assert.IsTrue(n < 4);
        }

        [Test]
        public void Generate_UShort_NoRange()
        {
            object f = Test<ushort, ushort>(false, 0, 0);

            Assert.IsTrue(f is ushort);
        }

        [Test]
        public void Generate_UShort_Range()
        {
            object o = Test<ushort, ushort>(true, 0, 4);

            Assert.IsTrue(o is ushort);
            ushort n = (ushort)o;
            Assert.IsTrue(n >= 0);
            Assert.IsTrue(n < 4);
        }

        [Test]
        public void Generate_Vector2_NoRange()
        {
            object f = Test<Vector2, float>(false, 0, 0);

            Assert.IsTrue(f is Vector2);
        }

        [Test]
        public void Generate_Vector2_Range()
        {
            object o = Test<Vector2, float>(true, -4, 4);

            Assert.IsTrue(o is Vector2);
            Vector2 v = (Vector2)o;
            Assert.IsTrue(v.x >= -4);
            Assert.IsTrue(v.x < 4);
            Assert.IsTrue(v.y >= -4);
            Assert.IsTrue(v.y < 4);
        }

        [Test]
        public void Generate_Vector3_NoRange()
        {
            object f = Test<Vector3, float>(false, 0, 0);

            Assert.IsTrue(f is Vector3);
        }

        [Test]
        public void Generate_Vector3_Range()
        {
            object o = Test<Vector3, float>(true, -4, 4);

            Assert.IsTrue(o is Vector3);
            Vector3 v = (Vector3)o;
            Assert.IsTrue(v.x >= -4);
            Assert.IsTrue(v.x < 4);
            Assert.IsTrue(v.y >= -4);
            Assert.IsTrue(v.y < 4);
            Assert.IsTrue(v.z >= -4);
            Assert.IsTrue(v.z < 4);
        }

        [Test]
        public void Generate_Vector4_NoRange()
        {
            object f = Test<Vector4, float>(false, 0, 0);

            Assert.IsTrue(f is Vector4);
        }

        [Test]
        public void Generate_Vector4_Range()
        {
            object o = Test<Vector4, float>(true, -4, 4);

            Assert.IsTrue(o is Vector4);
            Vector4 v = (Vector4)o;
            Assert.IsTrue(v.x >= -4);
            Assert.IsTrue(v.x < 4);
            Assert.IsTrue(v.y >= -4);
            Assert.IsTrue(v.y < 4);
            Assert.IsTrue(v.z >= -4);
            Assert.IsTrue(v.z < 4);
            Assert.IsTrue(v.w >= -4);
            Assert.IsTrue(v.w < 4);
        }

        [Test]
        public void Generate_Quaternion_NoRange()
        {
            object f = Test<Quaternion, float>(false, 0, 0);

            Assert.IsTrue(f is Quaternion);
        }

        [Test]
        public void Generate_Bool_NoRange()
        {
            object f = Test<bool, float>(true, 0, 0);

            Assert.IsTrue(f is bool);
        }
    }
}
