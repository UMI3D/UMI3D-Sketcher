using DigitalTwinMaker.Scene;
using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using Intraverse.GraphEditor.Controller;
using Intraverse.GraphEditor.Controller.Node;
using System;
using System.Linq;
using System.Threading.Tasks;
using umi3d.edk.collaboration;

namespace Intraverse.GraphEditor.Implementation.Controller.Node.Component.BasicInteraction
{
    public abstract class AbstractSetBasicInteractionValueNode<T> : AbstractNodeController
    {
        protected bool IsAnimated { get; private set; } = false;

        protected float AnimationSpeed => GraphObjectConverter.TryConvert<float>(this.Inputs.Last().Value);

        protected const float animationFrameRate = 1/10f;

        #region Methods

        protected AbstractSetBasicInteractionValueNode(GraphController controller) : base(controller)
        {
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(OnTrigger)
                    .Tooltip("Set Basic Interaction component value")
                    .Build(),
                CreateValueInAnchor("Component", typeof(AbstractComponent))
                    .ValueInteractable()
                    .Tooltip("Basic Interaction component")
                    .Filter(GraphEditorFilter.GetFilterForType(GetAssociateComponentType()))
                    .Build(),
                CreateValueInAnchor(GetValueName(), typeof(T))
                    .Tooltip(GetValueTooltip())
                    .ValueInteractable()
                    .Build(),
                CreateValueInAnchor("Animation", typeof(bool))
                    .Tooltip("If true, movement will be animated")
                    .DefaultValue(false)
                    .OnTrigger(SetAnimationMode)
                    .ValueInteractable()
                    .Build()
            };

            this.InternalOutputs = new()
            {
                CreateTriggerOutAnchor("").Build()
            };
        }

        private async void OnTrigger(GraphAnchor anchor, object _)
        {
            if (!UMI3DCollaborationServer.Instance.isRunning || this.GraphController.Context is null)
                return;

            try
            {
                if (this.Inputs[1].Value is not AbstractManipulationComponent manipulation)
                    return;

                if (this.IsAnimated)
                    this.Outputs[0].TriggerObservers();

                await PerformOperation(manipulation, GraphObjectConverter.TryConvert<T>(this.Inputs[2].Value), this.IsAnimated ? this.AnimationSpeed : -1);

                if (this.IsAnimated)
                    this.Outputs[1].TriggerObservers();
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError(nameof(SetPivotAngleNode) + " Exception");
                UnityEngine.Debug.LogException(ex);
            }

            if (!this.IsAnimated)
                this.Outputs[0].TriggerObservers();
        }

        private void SetAnimationMode(GraphAnchor anchor, object value)
        {
            this.IsAnimated = GraphObjectConverter.TryConvert<bool>(value);
            anchor.Value = this.IsAnimated;

            if (this.IsAnimated)
            {
                GraphAnchor animationTimeAnchor = CreateValueInAnchor(GetSpeedName(), typeof(float))
                    .DefaultValue(1f)
                    .ValueInteractable()
                    .Build();
                animationTimeAnchor.Id = this.GraphController.RegisterEntity(animationTimeAnchor);
                this.InternalInputs.Add(animationTimeAnchor);

                GraphAnchor onAnimationCompletedAnchor = CreateTriggerOutAnchor("On Animation Completed")
                    .Tooltip("Trigger when setting value is done")
                     .Build();

                onAnimationCompletedAnchor.Id = this.GraphController.RegisterEntity(onAnimationCompletedAnchor);

                this.InternalOutputs.Add(onAnimationCompletedAnchor);
            }
            else
            {
                if (this.Inputs.Count == 5)
                {
                    foreach (GraphLink link in this.Inputs[4].Links)
                    {
                        Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                    }

                    this.GraphController.Unregister(this.Inputs[4].Id);
                    this.InternalInputs.RemoveAt(4);
                }

                if (this.Outputs.Count == 2)
                {
                    foreach (GraphLink link in this.Outputs[1].Links.ToArray())
                    {
                        Common.GraphEditor.controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                    }

                    this.GraphController.Unregister(this.Outputs[1].Id);
                    this.InternalOutputs.RemoveAt(1);
                }
            }

            Common.GraphEditor.NotifyViewSetEntity(this.GraphController.Graph.Id, this.Node);
        }

        /// <summary>
        /// Performs component modification.
        /// </summary>
        /// <param name="component"></param>
        /// <param name="target"></param>
        /// <param name="speed"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        protected abstract Task PerformOperation(AbstractManipulationComponent component, T target, float speed);

        /// <summary>
        /// Returns label for target value.
        /// </summary>
        /// <returns></returns>
        protected abstract string GetValueName();

        /// <summary>
        /// Returns name for animation speed.
        /// </summary>
        /// <returns></returns>
        protected abstract string GetSpeedName();

        /// <summary>
        /// Returns target value tooltip.
        /// </summary>
        /// <returns></returns>
        protected abstract string GetValueTooltip();

        protected abstract Type GetAssociateComponentType();

        #endregion
    }
}