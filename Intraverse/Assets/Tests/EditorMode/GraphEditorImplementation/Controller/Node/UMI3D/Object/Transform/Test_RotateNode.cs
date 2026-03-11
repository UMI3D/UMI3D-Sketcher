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
    [TestOf(typeof(RotateNode))]
    public class Test_RotateNode : Test_AbstractMovementNode<Quaternion>
    {
        protected override AbstractNodeController CreateNode()
            => new RotateNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object);

        protected override UMI3DAsyncProperty<Quaternion> GetProperty(UMI3DNode node) => node.objectRotation;

        protected override Quaternion ValueToSet() => Quaternion.Euler(45f, 0, 0);

        protected override Quaternion GetDefaultValue() => Quaternion.identity;

        protected override bool CheckProperty(SetEntityProperty property, Quaternion expectedValue, UMI3DNode node)
        {
            if (property.entityId != node.Id())
                return false;
            if (property.value is not Vector4Dto v4dto || Quaternion.Angle(expectedValue, v4dto.Quaternion()) > 0.1f)
                return false;
            if (property.property != node.objectRotation.propertyId)
                return false;

            return true;
        }

        [Test]
        public void Trigger_WorldSpace()
        {
            // GIVEN
            AbstractNodeController node = CreateNode();
            node.Inputs[1].Trigger(this.umi3dNode);
            Quaternion newValue = ValueToSet();
            node.Inputs[2].Trigger(newValue);
            node.Inputs[3].Trigger(Space.World);
            List<UMI3DUser> users = null;
            node.Inputs[4].Trigger(users);
            bool trigger = false;
            node.Outputs[0].AddTriggerOutputListener(() => trigger = true);
            this.parent.transform.Rotate(0, 90, 0);
            Quaternion newLocalValue = Quaternion.Euler(0, 0, 45);

            // WHEN
            node.Inputs[0].Trigger(null);

            // THEN
            Assert.IsTrue(trigger);
            Assert.AreEqual(newLocalValue, GetProperty(this.umi3dNode).GetValue());
            Assert.IsTrue(Quaternion.Angle(newLocalValue, GetProperty(this.umi3dNode).GetValue()) < 0.01);

            this.transactionDispatcherMock.Verify(t => t.AddIfNotNull(It.Is<IEnumerable<Operation>>(ops =>
                ops != null
                && ops.Count() == 1
                && CheckProperty(ops.ElementAt(0) as SetEntityProperty, newLocalValue, this.umi3dNode)
            ), true), Times.Once);
        }
    }
}
