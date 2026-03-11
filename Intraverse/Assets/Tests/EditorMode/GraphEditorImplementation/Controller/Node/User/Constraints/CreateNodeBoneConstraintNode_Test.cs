using DigitalTwinMaker;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Constraints;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.userCapture.tracking.constraint;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Constraints
{
    [TestFixture, TestOf(typeof(CreateNodeBoneConstraintNode))]
    public class CreateNodeBoneConstraintNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private CreateNodeBoneConstraintNode createNodeBoneConstraintNode;

        private GraphAnchor triggerInput;
        private GraphAnchor boneConstrainedInput;
        private GraphAnchor nodeConstrainingInput;
        private GraphAnchor positionOffsetInput;
        private GraphAnchor rotationOffsetInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;
        private GraphAnchor constraintOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();

            createNodeBoneConstraintNode = new(graphControllerMock.Object, loggerMock.Object);

            triggerInput = createNodeBoneConstraintNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            boneConstrainedInput = createNodeBoneConstraintNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateNodeBoneConstraintNode.BONE_CONSTRAINED_ANCHOR_LABEL);
            nodeConstrainingInput = createNodeBoneConstraintNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateNodeBoneConstraintNode.NODE_CONSTRAINING_ANCHOR_LABEL);
            positionOffsetInput = createNodeBoneConstraintNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateNodeBoneConstraintNode.POSITION_OFFSET_ANCHOR_LABEL);
            rotationOffsetInput = createNodeBoneConstraintNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateNodeBoneConstraintNode.ROTATION_OFFSET_ANCHOR_LABEL);

            triggerOutput = createNodeBoneConstraintNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });

            constraintOutput = createNodeBoneConstraintNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == CreateNodeBoneConstraintNode.CONSTRAINT_OUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given an invalid bone
        /// When the node is triggered,
        /// Then no node logic should be executed, a log should be displayed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_InvalidBoneType([Values(BoneType.None, BoneType.LastBone)] uint boneTypeParameter)
        {
            // GIVEN
            uint boneType = boneTypeParameter;
            boneConstrainedInput.Value = boneType;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerInput.OnTrigger?.Invoke(triggerInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given a null node,
        /// When the node is triggered,
        /// Then no node logic should be executed, a log should be displayed and output triggers be invoked.
        /// </summary>
        [Test]
        public void OnTrigger_NullNode()
        {
            // GIVEN
            uint boneType = BoneType.Chest;
            boneConstrainedInput.Value = boneType;

            UMI3DNode constrainingNode = null;
            nodeConstrainingInput.Value = constrainingNode;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () =>
            {
                triggerInput.OnTrigger?.Invoke(triggerInput, null);
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given valid inputs,
        /// When the node is triggered,
        /// Then the node should create a new NodeBoneConstraint and invoke the output listeners.
        /// </summary>
        [Test]
        public void OnTrigger()
        {
            // GIVEN
            uint boneType = BoneType.Chest;
            boneConstrainedInput.Value = boneType;

            UMI3DNode constrainingNode = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeConstrainingInput.Value = constrainingNode;

            Vector3 positionOffset = new Vector3(15, 68, 94);
            positionOffsetInput.Value = positionOffset;

            Quaternion rotationOffset = Quaternion.Euler(new Vector3(1, 6, 94));
            rotationOffsetInput.Value = rotationOffset;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            UMI3DNodeBoneConstraint constraintCreated = null;
            TestDelegate action = () =>
            {
                triggerInput.OnTrigger?.Invoke(triggerInput, null);
                constraintCreated = (UMI3DNodeBoneConstraint)constraintOutput.Value;
            };

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(constraintCreated);
            Assert.AreEqual(boneType, constraintCreated.ConstrainedBone.GetValue());
            Assert.AreEqual(constrainingNode, constraintCreated.ConstrainingNode.GetValue());
            Assert.AreEqual(positionOffset, constraintCreated.PositionOffset.GetValue());
            Assert.AreEqual(rotationOffset, constraintCreated.RotationOffset.GetValue());

            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);
        }

        #endregion OnTrigger
    }
}