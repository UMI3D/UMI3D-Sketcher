using DigitalTwinMaker;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node.Umi3d.User.Pose;
using Moq;
using NUnit.Framework;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.edk;
using umi3d.edk.userCapture.pose;
using UnityEngine;

namespace Intraverse.Tests.GraphEditorImplementation.Controller.Node.Umi3d.User.Pose.Conditions
{
    [TestFixture, TestOf(typeof(CreateDistancePoseConditionNode))]
    public class CreateDistancePoseConditionNode_Test : AbstractUMI3DBusinessNodeTest
    {
        private CreateDistancePoseConditionNode createDistancePoseConditionNode;

        private GraphAnchor triggerInput;
        private GraphAnchor nodeInput;
        private GraphAnchor boneInput;
        private GraphAnchor distanceInput;
        private GraphAnchor useCylindricInput;

        private GraphAnchor triggerOutput;
        private bool wasTriggerOutputCalled;

        private GraphAnchor poseConditionOutput;

        #region Setup

        public override void SetUp()
        {
            base.SetUp();
            createDistancePoseConditionNode = new(graphControllerMock.Object, loggerMock.Object);

            triggerInput = createDistancePoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.TriggerIn && x.Name == "");

            nodeInput = createDistancePoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateDistancePoseConditionNode.OBJECT_3D_ANCHOR_LABEL);
            boneInput = createDistancePoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateDistancePoseConditionNode.BONE_ANCHOR_LABEL);
            distanceInput = createDistancePoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateDistancePoseConditionNode.DISTANCE_ANCHOR_LABEL);
            useCylindricInput = createDistancePoseConditionNode.Inputs.First(x => x.AnchorType is AnchorType.ValueIn && x.Name == CreateDistancePoseConditionNode.USE_XZ_DISTANCE_ANCHOR_LABEL);

            triggerOutput = createDistancePoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.TriggerOut && x.Name == "");
            wasTriggerOutputCalled = false;
            triggerOutput.AddTriggerOutputListener(() => { wasTriggerOutputCalled = true; });

            poseConditionOutput = createDistancePoseConditionNode.Outputs.First(x => x.AnchorType is AnchorType.ValueOut && x.Name == CreateDistancePoseConditionNode.POSE_CONDITION_OUT_ANCHOR_LABEL);
        }

        #endregion Setup

        #region OnTrigger

        /// <summary>
        /// Given a null pose as input, when the node is trigged, nothing is done and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NullNode()
        {
            // GIVEN
            UMI3DNode node = null;
            nodeInput.Value = node;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNull(poseConditionOutput.Value);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);
        }

        /// <summary>
        /// Given a null pose as input, when the node is trigged, nothing is done and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_DefaultBoneType()
        {
            // GIVEN
            UMI3DNode node = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeInput.Value = node;

            uint boneType = BoneType.None;
            boneInput.Value = boneType;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNull(poseConditionOutput.Value);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);

            // teardown
            UnityEngine.Object.DestroyImmediate(node);
        }

        /// <summary>
        /// Given a null pose conditions as input, when the node is trigged, the pose animator is created with an empty list of conditions and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_NegativeDistance()
        {
            // GIVEN
            UMI3DNode node = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeInput.Value = node;

            uint boneType = BoneType.Hips;
            boneInput.Value = boneType;

            float distance = -1;
            distanceInput.Value = distance;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNull(poseConditionOutput.Value);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);

            // teardown
            UnityEngine.Object.DestroyImmediate(node);
        }

        /// <summary>
        /// Given a null pose conditions as input, when the node is trigged, the pose animator is created with an empty list of conditions and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_DefaultDistance()
        {
            // GIVEN
            UMI3DNode node = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeInput.Value = node;

            uint boneType = BoneType.Hips;
            boneInput.Value = boneType;

            float distance = 0;
            distanceInput.Value = distance;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNull(poseConditionOutput.Value);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Once);

            // teardown
            UnityEngine.Object.DestroyImmediate(node);
        }

        /// <summary>
        /// Given valid inputs, when the node is triggered, the pose animator is created with corresponding values and output are called.
        /// </summary>
        [Test]
        public void OnTrigger()
        {
            // GIVEN
            UMI3DNode node = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeInput.Value = node;

            uint boneType = BoneType.Hips;
            boneInput.Value = boneType;

            float distance = 1;
            distanceInput.Value = distance;

            bool useXZDistance = false;
            useCylindricInput.Value = useXZDistance;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(poseConditionOutput.Value);

            MagnitudeCondition outputCondition = (MagnitudeCondition)poseConditionOutput.Value;

            Assert.AreEqual(node, outputCondition.RelativeNode);
            Assert.AreEqual(boneType, outputCondition.Bone);
            Assert.AreEqual(distance, outputCondition.Distance);
            Assert.AreEqual(useXZDistance, outputCondition.IgnoreHeight);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

            // teardown
            UnityEngine.Object.DestroyImmediate(node);
        }

        /// <summary>
        /// Given valid inputs, when the node is triggered, the pose animator is created with corresponding values and output are called.
        /// </summary>
        [Test]
        public void OnTrigger_UseXZDistance()
        {
            // GIVEN
            UMI3DNode node = new GameObject("Node mock").AddComponent<UMI3DNode>();
            nodeInput.Value = node;

            uint boneType = BoneType.Hips;
            boneInput.Value = boneType;

            float distance = 1;
            distanceInput.Value = distance;

            bool useXZDistance = false;
            useCylindricInput.Value = useXZDistance;

            loggerMock.Setup(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false)).Verifiable();

            // WHEN
            TestDelegate action = () => triggerInput.OnTrigger?.Invoke(triggerInput, null);

            // THEN
            Assert.DoesNotThrow(action);
            Assert.IsTrue(wasTriggerOutputCalled);
            Assert.IsNotNull(poseConditionOutput.Value);

            MagnitudeCondition outputCondition = (MagnitudeCondition)poseConditionOutput.Value;

            Assert.AreEqual(node, outputCondition.RelativeNode);
            Assert.AreEqual(boneType, outputCondition.Bone);
            Assert.AreEqual(distance, outputCondition.Distance);
            Assert.AreEqual(useXZDistance, outputCondition.IgnoreHeight);
            loggerMock.Verify(x => x.Log(It.IsAny<string>(), It.IsAny<LOG_SEVERITY>(), false), Times.Never);

            // teardown
            UnityEngine.Object.DestroyImmediate(node);
        }

        #endregion OnTrigger
    }
}