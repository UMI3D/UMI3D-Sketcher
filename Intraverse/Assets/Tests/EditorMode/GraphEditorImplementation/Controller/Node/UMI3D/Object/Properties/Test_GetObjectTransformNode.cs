using Intraverse.GraphEditor.Controller.Node.Umi3d.Properties;
using Intraverse.GraphEditor.TestUtils;
using NUnit.Framework;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Properties
{
    [TestOf(typeof(GetObjectTransformNode))]
    public class Test_GetObjectTransformNode : AbstractIntraverseNodeTester
    {
        #region Setup

        private GameObject parent, child;

        private UMI3DNode umi3dNode;

        public override void SetUp()
        {
            base.SetUp();

            this.parent = new();
            this.child = new();
            this.child.transform.SetParent(this.parent.transform);
            this.umi3dNode = this.child.AddComponent<UMI3DNode>();

            this.parent.transform.localScale = Vector3.one * .4f;
            this.parent.transform.Rotate(45, 67, 89);
            this.parent.transform.Translate(1, 2, 5);

            this.child.transform.localScale = Vector3.one * .5f;
            this.child.transform.Rotate(34, 12, 9);
            this.child.transform.Translate(1, 0, -4);
        }

        public override void TearDown()
        {
            base.TearDown();
            GameObject.DestroyImmediate(this.parent);
            GameObject.DestroyImmediate(this.child);
        }

        #endregion

        [Test]
        public void Trigger()
        {
            // GIVEN
            GetObjectTransformNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.IsTrue(Vector3.Distance(this.child.transform.position, (Vector3)node.Outputs[1].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(this.child.transform.localPosition, (Vector3)node.Outputs[2].Value) < Mathf.Epsilon);
            Assert.IsTrue(Quaternion.Angle(this.child.transform.rotation, (Quaternion)node.Outputs[3].Value) < Mathf.Epsilon);
            Assert.IsTrue(Quaternion.Angle(this.child.transform.localRotation, (Quaternion)node.Outputs[4].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(this.child.transform.lossyScale, (Vector3)node.Outputs[5].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(this.child.transform.localScale, (Vector3)node.Outputs[6].Value) < Mathf.Epsilon);
        }

        [Test]
        public void Trigger_NodeNull()
        {
            // GIVEN
            GetObjectTransformNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(null);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
            Assert.IsTrue(Vector3.Distance(Vector3.zero, (Vector3)node.Outputs[1].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(Vector3.zero, (Vector3)node.Outputs[2].Value) < Mathf.Epsilon);
            Assert.IsTrue(Quaternion.Angle(Quaternion.identity, (Quaternion)node.Outputs[3].Value) < Mathf.Epsilon);
            Assert.IsTrue(Quaternion.Angle(Quaternion.identity, (Quaternion)node.Outputs[4].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(Vector3.one, (Vector3)node.Outputs[5].Value) < Mathf.Epsilon);
            Assert.IsTrue(Vector3.Distance(Vector3.one, (Vector3)node.Outputs[6].Value) < Mathf.Epsilon);
        }

        [Test]
        public void Trigger_ContextNull()
        {
            // GIVEN
            GetObjectTransformNode node = new(this.graphControllerMock.Object);
            node.Inputs[1].Trigger(this.umi3dNode);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.graphControllerMock.Setup(g => g.Context).Returns(null);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsFalse(trigger);
        }
    }
}
