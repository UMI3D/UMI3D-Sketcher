using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode;
using Intraverse.GraphEditor.TestUtils;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Transform
{
    [TestOf(typeof(ScaleNode))]
    public class Test_ScaleNode : Test_AbstractMovementNode<Vector3>
    {
        protected override AbstractNodeController CreateNode()
            => new ScaleNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

        protected override UMI3DAsyncProperty<Vector3> GetProperty(UMI3DNode node) => node.objectScale;

        protected override Vector3 ValueToSet() => Vector3.one * 2f;

        protected override Vector3 GetDefaultValue() => Vector3.one;

        protected override bool CheckProperty(SetEntityProperty property, Vector3 expectedValue, UMI3DNode node)
        {
            if (property.entityId != node.Id())
                return false;
            if (property.value is not Vector3Dto v3dto || Vector3.Distance(expectedValue, v3dto.Struct()) > 0.1f)
                return false;
            if (property.property != node.objectScale.propertyId)
                return false;

            return true;
        }

        [Test]
        public void Trigger_WorldSpace()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            Vector3 newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.World);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.parent.transform.localScale *= .5f;
            Vector3 newLocalValue = newValue * 2;

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newLocalValue, GetProperty(this.umi3dNode).GetValue());
            Assert.IsTrue(Vector3.Distance(newLocalValue, GetProperty(this.umi3dNode).GetValue()) < 0.01);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newLocalValue, this.umi3dNode)
            ), true), Times.Once);
        }
    }
}
