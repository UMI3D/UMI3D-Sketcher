using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode;
using NUnit.Framework;
using System.Threading.Tasks;
using umi3d.common;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Transform
{
    [TestOf(typeof(SetScaleNode))]
    public class Test_SetScaleNode : Test_AbstractSetTransformNode<Vector3, Vector3Dto>
    {
        public Test_SetScaleNode() : base(UMI3DPropertyKeys.Scale)
        {
        }

        protected override AbstractNodeController CreateNode()
            => new SetScaleNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);

        protected override bool CompareSetEntityValue(Vector3 expected, object value)
            => ((Vector3Dto)value).Struct() == expected;

        protected override bool ValueEquals(Vector3 a, Vector3 b) => Vector3.SqrMagnitude(a - b) <= 0.001f;

        #region Trigger

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid scale different from object scale
        ///     - Space : WorldSpace
        ///     - Users : null
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to scale the object is send, the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_WorldSpace_NullUsers_NoAnimation()
        {
            Vector3 target = GetRandomNonZeroVector3();

            Trigger_Valid_NullUsers_NoAnimation_Template(Space.World, this.objectNode, target, this.objectNode.objectScale, target);
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid scale different from object scale
        ///     - Space : LocalSpace
        ///     - Users : null
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to scale the object is send, the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_LocalSpace_NullUsers_NoAnimation()
        {
            Vector3 target = GetRandomNonZeroVector3();
            Vector3 parentScale = Vector3.one * .5f;
            this.objectNode.transform.localScale = parentScale;

            Trigger_Valid_NullUsers_NoAnimation_Template(Space.Self, this.childNode, target, this.childNode.objectScale, target);

            Assert.AreEqual(Vector3.Scale(parentScale, target), this.childNode.transform.lossyScale);
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid scale different from object scale
        ///     - Space : WorldSpace
        ///     - Users : list of users
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to scale the object is send with an operation for each user,
        /// the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_WorldSpace_Users_NoAnimation()
        {
            Vector3 target = GetRandomNonZeroVector3();

            Trigger_Valid_WorldSpace_Users_NoAnimation_Template(target, this.objectNode.objectScale, target);
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid scale different from object scale
        ///     - Space : WorldSpace
        ///     - Users : null
        ///     - Animation : true
        ///     - Animation time : 0.2s
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : several transactions to scale the object are send,
        /// the object property is set and the default output is triggered immediatly
        /// and then the end animation output.
        /// </summary>
        [Test]
        public async Task Trigger_Valid_WorldSpace_NullUsers_Animation()
        {
            Vector3 target = GetRandomNonZeroVector3();

            await Trigger_Valid_WorldSpace_NullUsers_Animation_Template(target, this.objectNode.objectScale, target);
        }

        #endregion
    }
}