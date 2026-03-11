using Intraverse.GraphEditor.Controller.Node;
using Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode;
using NUnit.Framework;
using System.Threading.Tasks;
using umi3d.common;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.Object.Transform
{
    [TestOf(typeof(SetRotationNode))]
    public class Test_SetRotationNode : Test_AbstractSetTransformNode<Quaternion, Vector4Dto>
    {
        public Test_SetRotationNode() : base(UMI3DPropertyKeys.Rotation)
        {
        }

        protected override AbstractNodeController CreateNode()
            => new SetRotationNode(this.graphControllerMock.Object, this.transactionDispatcherMock.Object, this.umi3dServerMock.Object);

        protected override bool CompareSetEntityValue(Vector3 expected, object value)
            => ((Vector4Dto)value).Quaternion() == Quaternion.Euler(expected);

        protected override bool ValueEquals(Quaternion a, Quaternion b)
            => Quaternion.Angle(a, b) < 0.001f;

        #region Trigger

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid rotation different from object rotation
        ///     - Space : WorldSpace
        ///     - Users : null
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to move the object is send, the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_WorldSpace_NullUsers_NoAnimation()
        {
            Vector3 targetEuler = GetRandomNonZeroVector3();

            Trigger_Valid_NullUsers_NoAnimation_Template(Space.World, this.objectNode, targetEuler, this.objectNode.objectRotation, Quaternion.Euler(targetEuler));
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid rotation different from object rotation
        ///     - Space : LocalSpace
        ///     - Users : null
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to move the object is send, the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_LocalSpace_NullUsers_NoAnimation()
        {
            Vector3 targetEuler = GetRandomNonZeroVector3();
            Quaternion offset = Quaternion.Euler(0, 90, 0);

            this.objectNode.transform.rotation = offset;

            Trigger_Valid_NullUsers_NoAnimation_Template(Space.Self, this.childNode, targetEuler, this.childNode.objectRotation, Quaternion.Euler(targetEuler));

            Assert.IsTrue(ValueEquals(offset * Quaternion.Euler(targetEuler), this.childNode.transform.rotation));
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid rotation different from object rotation
        ///     - Space : WorldSpace
        ///     - Users : list of users
        ///     - Animation : false
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : a transaction to move the object is send with an operation for each user,
        /// the object property is set and the default output is triggered immediatly.
        /// </summary>
        [Test]
        public void Trigger_Valid_WorldSpace_Users_NoAnimation()
        {
            Vector3 targetEuler = GetRandomNonZeroVector3();

            Trigger_Valid_WorldSpace_Users_NoAnimation_Template(targetEuler, this.objectNode.objectRotation, Quaternion.Euler(targetEuler));
        }

        /// <summary>
        /// GIVEN :
        /// Inputs :
        ///     - Object : UMI3DNode
        ///     - Value : valid rotation different from object rotation
        ///     - Space : WorldSpace
        ///     - Users : null
        ///     - Animation : true
        ///     - Animation time : 0.2s
        /// 
        /// WHEN : node is triggered
        /// 
        /// THEN : several transactions to move the object are send,
        /// the object property is set and the default output is triggered immediatly
        /// and then the end animation output.
        /// </summary>
        [Test]
        public async Task Trigger_Valid_WorldSpace_NullUsers_Animation()
        {
            Vector3 targetEuler = GetRandomNonZeroVector3();

            await Trigger_Valid_WorldSpace_NullUsers_Animation_Template(targetEuler, this.objectNode.objectRotation, Quaternion.Euler(targetEuler));
        }

        #endregion
    }
}