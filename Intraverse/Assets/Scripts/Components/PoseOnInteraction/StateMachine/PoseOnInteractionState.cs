using Dreamtime.Utils.AsyncAnimator;
using System;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture.pose;
using umi3d.edk;
using umi3d.edk.userCapture.pose;

namespace Dreamtime.Pose
{
    /// <summary>
    /// State that enabled the application of a pose when activated.
    /// </summary>
    public class PoseOnInteractionState : AsyncAnimator.AbstractState
    {
        /// <summary>
        /// UMI3D Controller of the pose application.
        /// </summary>
        public List<UMI3DPoseAnimator> poseAnimators;

        /// <summary>
        /// True when the state is active.
        /// </summary>
        public UMI3DEnvironmentPoseCondition PoseCondition => this.poseCondition;

        private UMI3DEnvironmentPoseCondition poseCondition;

        private PoseOnInteractionState(string stateName, List<UMI3DPoseAnimator> poseAnimators, UMI3DEnvironmentPoseCondition poseCondition)
            : base(stateName)
        {
            this.poseAnimators = poseAnimators;
            this.poseCondition = poseCondition;
        }

        public override IEnumerable<Operation> Activate(UMI3DUser user)
        {
            var operations = new List<Operation>()
            {
                this.poseCondition.Validate(user)
            };

            operations.AddRange(this.poseAnimators
                                .Where(x => x.ActivationMode.GetValue() != PoseAnimatorActivationMode.AUTO)
                                .Select(x => new CheckPoseAnimatorConditionsRequest(x.Id()) { users = new() { user }, ShouldActivate = true }));

            return operations;
        }

        public override IEnumerable<Operation> Deactivate(UMI3DUser user)
        {
            var operations = new List<Operation>()
            {
                this.poseCondition.Invalidate(user)
            };

            operations.AddRange(this.poseAnimators
                                .Where(x => x.ActivationMode.GetValue() != PoseAnimatorActivationMode.AUTO)
                                .Select(x => new CheckPoseAnimatorConditionsRequest(x.Id()) { users = new() { user }, ShouldActivate = false }));

            return operations;
        }

        /// <summary>
        /// Add another pose condition.
        /// </summary>
        /// Use it not to break the state by not being able to be active/inactive.
        /// <param name="condition"></param>
        public void AddCondition(IPoseAnimatorActivationCondition condition)
        {
            foreach (UMI3DPoseAnimator poseAnimator in this.poseAnimators)
                poseAnimator.ActivationConditions.Add(condition);
        }

        public void RemoveCondition(IPoseAnimatorActivationCondition condition)
        {
            foreach (UMI3DPoseAnimator poseAnimator in this.poseAnimators)
                poseAnimator.ActivationConditions.SetValue(poseAnimator.ActivationConditions.GetValue().Where(x => x != condition).ToList());
        }

        /// <summary>
        /// Create a correctly set up state.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="node"></param>
        /// <param name="poseAnimation"></param>
        /// <returns></returns>
        public static PoseOnInteractionState Create(string name, UMI3DNode node, UMI3DPoseAnimator poseAnimator)
        {
            return Create(name, node, new List<UMI3DPoseAnimator>() { poseAnimator });
        }

        /// <summary>
        /// Create a correctly set up state.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="node"></param>
        /// <param name="poseAnimation"></param>
        /// <returns></returns>
        public static PoseOnInteractionState Create(string name, UMI3DNode node, List<UMI3DPoseAnimator> poseAnimators)
        {
            UMI3DEnvironmentPoseCondition poseCondition = new();

            foreach (UMI3DPoseAnimator poseAnimator in poseAnimators)
            {
                poseAnimator.RelativeNode = node;
                poseAnimator.ActivationConditions.SetValue(new List<IPoseAnimatorActivationCondition>() { poseCondition });
                poseAnimator.Id();
            }

            PoseOnInteractionState state = new(name, poseAnimators, poseCondition);

            return state;
        }

        internal static PoseOnInteractionState Create(object sTATE_NAME, UMI3DNode node, List<UMI3DPoseAnimator> list)
        {
            throw new NotImplementedException();
        }
    }
}