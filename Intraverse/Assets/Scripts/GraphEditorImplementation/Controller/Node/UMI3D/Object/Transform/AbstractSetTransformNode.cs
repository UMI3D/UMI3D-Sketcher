using Intraverse.GraphEditor.Common;
using Intraverse.GraphEditor.Common.Model;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using umi3d.edk;
using UnityEngine;

namespace Intraverse.GraphEditor.Controller.Node.Umi3d.TransformNode
{
    public abstract class AbstractSetTransformNode<T, G> : AbstractUMI3DNodeController
    {
        #region Fields

        private readonly IUMI3DServer server;

        protected bool IsAnimated => (bool)this.Inputs[5].Value;

        protected float AnimationTime => GraphObjectConverter.TryConvert<float>(this.Inputs[6].Value);

        protected Space Space => GraphObjectConverter.TryConvert<Space>(this.Inputs[3].Value);

        public const float ANIMATION_FRAMERATE = 10f;

        private CancellationTokenSource cancelToken = null;

        #endregion

        #region Methods

        protected AbstractSetTransformNode(IGraphController controller, ITransactionDispatcher dispatcher)
            : this(controller, dispatcher, UMI3DServer.Instance)
        {
        }

        protected AbstractSetTransformNode(IGraphController controller, ITransactionDispatcher dispatcher, IUMI3DServer server)
            : base(controller, dispatcher)
        {
            this.server = server;
        }

        protected override void DefineNode()
        {
            this.Node.Color = GraphEditorColor.vectorColor;
            this.Node.Tooltip = "Set object transform (position, rotation or scale).\n" + GraphEditorName.nodeOnlyWorkWhenServerLaunched + "\n" + GraphEditorName.nodeModificationsNotSaved;
        }

        protected override void DefineInputsAndOutputs()
        {
            this.InternalInputs = new List<GraphAnchor>()
            {
                CreateTriggerInAnchor("")
                    .OnTrigger(Trigger)
                    .Build(),
                CreateValueInAnchor(GraphEditorName.umi3dNodeName, typeof(UMI3DNode))
                    .Tooltip("3D object to modify")
                    .Build(),
                CreateValueInAnchor("Value", typeof(Vector3))
                    .ValueInteractable()
                    .DefaultValue(Vector3.zero)
                    .Build(),
                CreateValueInAnchor("Space", typeof(Space))
                    .ValueInteractable()
                    .Tooltip("Frame of reference used to change transform")
                    .DefaultValue(Space.World)
                    .Build(),
                CreateValueInAnchor("Users", typeof(IEnumerable<UMI3DUser>))
                    .Tooltip(GraphEditorName.usersTooltip)
                    .Build(),
                CreateValueInAnchor("Animation", typeof(bool))
                    .DefaultValue(false)
                    .ValueInteractable()
                    .Tooltip("If true, transform won't be set immediately but with an animation.")
                    .OnTrigger(SetAnimationMode)
                    .Build()
            };

            this.InternalOutputs = new List<GraphAnchor>()
            {
                CreateTriggerOutAnchor("").Build(),
            };
        }

        private async void Trigger(GraphAnchor anchor, object value)
        {
            if (this.GraphController.Context is null)
                return;

            UMI3DNode node = GraphObjectConverter.TryConvert<UMI3DNode>(this.Inputs[1].Value);
            Vector3 vec = GraphObjectConverter.TryConvert<Vector3>(this.Inputs[2].Value);

            if (node is not null)
            {
                T start = GetStartValue(node);
                T end = GetEndValue(node, vec);

                IEnumerable<UMI3DUser> users = GraphObjectConverter.TryConvert<IEnumerable<UMI3DUser>>(this.Inputs[4].Value);

                if (this.cancelToken is not null)
                {
                    this.cancelToken.Cancel();
                    this.cancelToken = null;
                }

                if (this.IsAnimated)
                {
                    this.cancelToken = new CancellationTokenSource();
                    // 1. Interpolate
                    this.TransactionDispatcher.AddIfNotNull(new StartInterpolationProperty()
                    {
                        users = this.server.UserSet(),
                        entityId = GetPropertyToModify(node).entityId,
                        property = GetPropertyToModify(node).propertyId,
                        startValue = GetStartValueSerialized(node)
                    }, true);

                    this.Outputs[0].TriggerObservers();
                }

                await this.PerformOperation(node, users, start, end);

                if (users is null)
                    this.TransactionDispatcher.AddIfNotNull(GetPropertyToModify(node).Sync(), true);

                if (this.IsAnimated)
                {
                    this.cancelToken = null;

                    // Stop interpolation

                    this.TransactionDispatcher.AddIfNotNull(new StopInterpolationProperty()
                    {
                        users = this.server.UserSet(),
                        entityId = GetPropertyToModify(node).entityId,
                        property = GetPropertyToModify(node).propertyId,
                        stopValue = GetStopValueSerialized(node)
                    }, true);

                    this.Outputs[1].TriggerObservers();
                }
                else
                {
                    this.Outputs[0].TriggerObservers();
                }
            }
            else
            {
                this.Outputs[0].TriggerObservers();

                if (this.IsAnimated)
                    this.Outputs[1].TriggerObservers();
            }
        }

        private void SetAnimationMode(GraphAnchor anchor, object value)
        {
            bool val = GraphObjectConverter.TryConvert<bool>(value);
            anchor.Value = val;

            if (val)
            {
                GraphAnchor animationTimeAnchor = CreateValueInAnchor("Animation time", typeof(float))
                    .DefaultValue(1f)
                    .ValueInteractable()
                    .Tooltip("Time in seconds to perform set transform")
                    .Build();
                animationTimeAnchor.Id = this.GraphController.RegisterEntity(animationTimeAnchor);
                this.InternalInputs.Add(animationTimeAnchor);

                GraphAnchor onAnimationCompletedAnchor = CreateTriggerOutAnchor("On Animation Completed")
                    .Tooltip("Trigger when setting transform is done")
                     .Build();

                onAnimationCompletedAnchor.Id = this.GraphController.RegisterEntity(onAnimationCompletedAnchor);

                this.InternalOutputs.Add(onAnimationCompletedAnchor);
            }
            else
            {
                if (this.Inputs.Count == 7)
                {
                    foreach (GraphLink link in this.Inputs[6].Links)
                    {
                        this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                    }

                    this.GraphController.Unregister(this.Inputs[6].Id);
                    this.InternalInputs.RemoveAt(6);
                }

                if (this.Outputs.Count == 2)
                {
                    foreach (GraphLink link in this.Outputs[1].Links.ToArray())
                    {
                        this.GraphController.Controller.DeleteLink(this.GraphController.Graph.Id, link.Id);
                    }

                    this.GraphController.Unregister(this.Outputs[1].Id);
                    this.InternalOutputs.RemoveAt(1);
                }
            }

            NotifyViewSetEntity(this.Node);
        }

        /// <summary>
        /// Performs the transform set, animated or not according to settings.
        /// </summary>
        /// <param name="node">Node to modify</param>
        /// <param name="users">Users to notify</param>
        /// <param name="start">Start value</param>
        /// <param name="target">End value</param>
        /// <returns></returns>
        private async Task PerformOperation(UMI3DNode node, IEnumerable<UMI3DUser> users, T start, T target)
        {
            if (this.IsAnimated)
            {
                int delay = (int)(1000f * (1f / ANIMATION_FRAMERATE));

                int n = (int)(1000 * this.AnimationTime / delay);

                for (int i = 1; i < n + 1; i++)
                {
                    this.TransactionDispatcher.AddIfNotNull(SetValue(node, (float)i / n, start, target, users), i == n);

                    try
                    {
                        await Task.Delay(delay, this.cancelToken.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        return;
                    }
                }
            }
            else
            {
                this.TransactionDispatcher.AddIfNotNull(SetValue(node, 1, start, target, users), true);
            }
        }

        /// <summary>
        /// Set node transform for a defined progress.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="progress">In range [0; 1]</param>
        /// <param name="start"></param>
        /// <param name="target"></param>
        /// <param name="users"></param>
        /// <returns></returns>
        protected abstract IEnumerable<Operation> SetValue(UMI3DNode node, float progress, T start, T target, IEnumerable<UMI3DUser> users);

        /// <summary>
        /// Starts value.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected abstract T GetStartValue(UMI3DNode node);

        protected abstract G GetStartValueSerialized(UMI3DNode node);

        protected abstract G GetStopValueSerialized(UMI3DNode node);

        /// <summary>
        /// End value.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected abstract T GetEndValue(UMI3DNode node, Vector3 value);

        /// <summary>
        /// Returns node property to modify.
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        protected abstract UMI3DAsyncProperty<T> GetPropertyToModify(UMI3DNode node);

        public override void OnDelete()
        {
            if (this.cancelToken is not null)
            {
                this.cancelToken.Cancel();
                this.cancelToken = null;
            }
        }

        #endregion
    }
}

