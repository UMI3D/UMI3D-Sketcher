using Intraverse.GraphEditor.Controller.Node.Utility;
using NUnit.Framework;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Utility
{
    [TestOf(typeof(BoneTypeEnumNode))]
    public class Test_BoneTypeEnumNode : AbstractUMI3DBusinessNodeTest
    {
        [Test]
        public void SetBoneType()
        {
            // GIVEN
            BoneTypeEnumNode node = new(this.graphControllerMock.Object);
            BoneTypeEnumNode.BoneTypeEnum bone = BoneTypeEnumNode.BoneTypeEnum.Spine;

            // WHEN
            node.Inputs[0].Trigger(bone);

            // THEN
            Assert.AreEqual((uint)bone, node.Outputs[0].Value);
        }

        [Test]
        public void SetObject()
        {
            // GIVEN
            BoneTypeEnumNode node = new(this.graphControllerMock.Object);

            // WHEN
            node.Inputs[0].Trigger(new object());

            // THEN
            Assert.AreEqual((uint)0, node.Outputs[0].Value);
        }
    }
}
