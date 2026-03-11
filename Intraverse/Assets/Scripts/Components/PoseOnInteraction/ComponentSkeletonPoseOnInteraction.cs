using DigitalTwinMaker;
using DigitalTwinMaker.Scene;
using Dreamtime.Pose;
using Dreamtime.Utils.AsyncAnimator;
using inetum.unityUtils;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using umi3d.common.userCapture;
using umi3d.common.userCapture.description;
using umi3d.edk;
using umi3d.edk.interaction;
using umi3d.edk.userCapture.pose;
using UnityEngine;

/// <summary>
/// Component that activate poses for users based on the current interaction they are having with an object.
/// </summary>
[AssetPath("Components/User Pose")]
[ComponentLabel("Set Pose on Interaction")]
public class ComponentSkeletonPoseOnInteraction : AbstractComponent, IMultiEditable
{
    #region Fields

    private bool isSymmetryHandled;
    public bool IsSymmetryHandled => isSymmetryHandled;

    private UMI3DNode node;

    private UMI3DInteractable interactable;

    public MagnitudeCondition MagnitudeConditionRight;
    public MagnitudeCondition MagnitudeConditionLeft;

    public UMI3DEnvironmentPoseCondition HMDCondition;

    /// <summary>
    /// Sphere to avoid cut the infinite cylinder for people upper and lower.
    /// </summary>
    public MagnitudeCondition MagnitudeConditionBoundingSphereRight;

    public MagnitudeCondition MagnitudeConditionBoundingSphereLeft;

    public uint OriginBoneType => this.MagnitudeConditionRight?.Bone ?? BoneType.Hips;
    public float ActivationDistance => MagnitudeConditionRight?.Distance ?? 1f;
    public bool IgnoreHeightInDistance => MagnitudeConditionRight?.IgnoreHeight ?? false;

    #region SubComponents

    private ProximityMode proximityMode;
    private SelectionMode selectionMode;
    private ManipulationMode manipulationMode;

    #endregion SubComponents

    #region StateMachine

    private AsyncAnimator.EmptyState noneState = new("EMPTY");

    private List<AsyncAnimator.AbstractState> states;

    private readonly Dictionary<UMI3DUser, AsyncAnimator> asyncAnimators = new();

    #endregion StateMachine

    #endregion Fields

    #region Dependencies

    private List<AsyncAnimator.Transition> transitions;

    #endregion Dependencies

    #region Component

    /// <summary>
    /// Ask for an instance
    /// </summary>
    /// <returns>Returns a new ComponentHandPoseAnimator</returns>
    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentSkeletonPoseOnInteraction();
    }

    /// <summary>
    /// Ask for the list of dependencies
    /// </summary>
    /// <returns>Returns a list of dependencies</returns>
    public override IEnumerable<AbstractComponent> GetDependencies()
    {
        return new List<AbstractComponent>();
    }

    /// <summary>
    /// Check if the component is compatible with an other components
    /// </summary>
    /// <param name="otherComponent"></param>
    /// <returns></returns>
    public override bool IsCompatibleWith(AbstractComponent otherComponent)
    {
        return otherComponent is not (ComponentSkeletonPoseOnInteraction or ComponentPoseSelector);
    }

    #endregion Component

    #region Lifecycle

    public override void OnValueChange()
    {
        // ?
    }

    /// <summary>
    /// When this instance of the component is destroyed
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        proximityMode.OnClear();
        selectionMode.OnClear();
        manipulationMode.OnClear();
    }

    /// <summary>
    /// Sets Up the ComponentPoseSelector and the game object it is on with all the components needed in their required state
    /// </summary>
    /// <param name="collection"></param>
    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        AbstractAsset asset = collection as AbstractAsset;
        GameObject gameObject = asset.gameObject;

        node = gameObject.GetComponent<UMI3DNode>();
        asset.DeclareInteraction(this, true, out _);
        interactable = gameObject.GetComponent<UMI3DInteractable>();

        HMDCondition = new UMI3DEnvironmentPoseCondition();

        MagnitudeConditionRight = new MagnitudeCondition() { RelativeNode = node, Bone = OriginBoneType, Distance = ActivationDistance };
        MagnitudeConditionLeft = new MagnitudeCondition() { RelativeNode = node, Bone = OriginBoneType, Distance = ActivationDistance };
        MagnitudeConditionBoundingSphereRight = new MagnitudeCondition() { RelativeNode = node, Bone = OriginBoneType, Distance = ActivationDistance * Mathf.Sqrt(2) };
        MagnitudeConditionBoundingSphereLeft = new MagnitudeCondition() { RelativeNode = node, Bone = OriginBoneType, Distance = ActivationDistance * Mathf.Sqrt(2) };

        // retrieve default pose
        proximityMode = new(this, "1");
        proximityMode.Setup();

        selectionMode = new(this, "2");
        selectionMode.Setup();

        manipulationMode = new(this, "3");
        manipulationMode.Setup();

        InitPoseGraph();

        InitUserListeners();

        InitInteractionListeners(gameObject);
    }

    private void InitPoseGraph()
    {
        states = new List<AsyncAnimator.AbstractState>()
        {
            noneState,

            proximityMode.state,

            selectionMode.leftState,
            selectionMode.rightState,

            manipulationMode.leftState,
            manipulationMode.rightState,
        };

        // make a state machine from states
        transitions = CreateStateGraph(proximityMode.enabled, selectionMode.enabled, manipulationMode.enabled);
    }

    private void InitUserListeners()
    {
        // setup lifecycle join/leave
        UMI3DServer.Instance.OnUserActive.AddListener((user) =>
        {
            AsyncAnimator animator = new AsyncAnimator(user, proximityMode.enabled ? proximityMode.state : noneState)
            {
                Parameters = new List<AsyncAnimator.Parameter>()
                {
                        new(SelectionMode.STATE_NAME_RIGHT, false),
                        new(SelectionMode.STATE_NAME_LEFT, false),
                        new(ManipulationMode.STATE_NAME_RIGHT, false),
                        new(ManipulationMode.STATE_NAME_LEFT, false),
                },
                Transitions = transitions,
                States = states.Cast<AsyncAnimator.AbstractState>().ToList()
            };
            asyncAnimators.Add(user, animator);

            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(user.HasHeadMountedDisplay ? HMDCondition.Validate(user) : HMDCondition.Invalidate(user));
            t.AddIfNotNull(animator.Start());
            TransactionHelper.Dispatch(t);
        });

        UMI3DServer.Instance.OnUserLeave.AddListener((user) =>
        {
            asyncAnimators.Remove(user);
        });
    }

    private void InitInteractionListeners(GameObject gameObject)
    {
        // set up all parameters listening
        interactable.onHoverEnter.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, true));
        });

        interactable.onHoverExit.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, false));
        });

        interactable.onProjection.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, true));
        });

        interactable.onRelease.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, false));
        });

        foreach (var umi3DEvent in gameObject.GetComponents<UMI3DEvent>())
        {
            umi3DEvent.onHold.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, true));
            });
            umi3DEvent.onRelease.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, false));
            });
            umi3DEvent.onTrigger.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(asyncAnimators[content.user].SetParameter(parameter, true));
                CoroutineManager.Instance.AttachCoroutine(WaitForTriggerDuration(content.user, content.boneType == BoneType.LeftHand));
            });
        }
    }

    #endregion Lifecycle

    /// <summary>
    /// Update the size of the bounding sphere avoiding pose activation when using cylinder mode.
    /// </summary>
    private void UpdateBoundingSphere()
    {
        MagnitudeConditionBoundingSphereRight ??= new MagnitudeCondition();
        MagnitudeConditionBoundingSphereRight.RelativeNode = MagnitudeConditionRight.RelativeNode;
        MagnitudeConditionBoundingSphereRight.Bone = MagnitudeConditionRight.Bone;
        MagnitudeConditionBoundingSphereRight.Distance = MagnitudeConditionRight.Distance * Mathf.Sqrt(2);
        MagnitudeConditionBoundingSphereRight.IgnoreHeight = false;

        MagnitudeConditionBoundingSphereLeft ??= new MagnitudeCondition();
        MagnitudeConditionBoundingSphereLeft.RelativeNode = MagnitudeConditionLeft.RelativeNode;
        MagnitudeConditionBoundingSphereLeft.Bone = MagnitudeConditionLeft.Bone;
        MagnitudeConditionBoundingSphereLeft.Distance = MagnitudeConditionLeft.Distance * Mathf.Sqrt(2);
        MagnitudeConditionBoundingSphereLeft.IgnoreHeight = false;
    }

    public void UpdateGraph()
    {
        transitions = CreateStateGraph(proximityMode.enabled, selectionMode.enabled, manipulationMode.enabled);
    }

    /// <summary>
    /// Create appropriate transitions depending on which states should be included
    /// </summary>
    /// <param name="proximityStateIncluded"></param>
    /// <param name="selectionStateIncluded"></param>
    /// <param name="manipulationStateIncluded"></param>
    /// <returns></returns>
    private List<AsyncAnimator.Transition> CreateStateGraph(bool proximityStateIncluded, bool selectionStateIncluded, bool manipulationStateIncluded)
    {
        static bool CheckAnimatorParameter(List<AsyncAnimator.Parameter> AnimatorParameters, string AnimatorParameterName) => (bool)(AnimatorParameters.Find(x => x.Name == AnimatorParameterName)?.Value ?? false);

        List<AsyncAnimator.Transition> transitions = new();

        if (proximityStateIncluded && selectionStateIncluded)
        {
            transitions.AddRange(new List<AsyncAnimator.Transition>()
            {
                new AsyncAnimator.Transition(proximityMode.state, selectionMode.leftState, new()
                {
                    new ((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
                }),
                new AsyncAnimator.Transition(proximityMode.state, selectionMode.rightState, new()
                {
                    new ((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
                }),

                new AsyncAnimator.Transition(selectionMode.leftState, proximityMode.state,  new()
                {
                    new ((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
                }),
                new AsyncAnimator.Transition(selectionMode.rightState, proximityMode.state,  new()
                {
                    new ((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
                })
            });
        }
        if (selectionStateIncluded && manipulationStateIncluded)
        {
            transitions.AddRange(new List<AsyncAnimator.Transition>()
            {
                new AsyncAnimator.Transition(selectionMode.leftState, manipulationMode.leftState, new()
                {
                    new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }),
                new AsyncAnimator.Transition(selectionMode.rightState, manipulationMode.rightState, new()
                {
                    new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }),

                new AsyncAnimator.Transition(manipulationMode.leftState, selectionMode.leftState, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }),
                new AsyncAnimator.Transition(manipulationMode.rightState, selectionMode.rightState, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }),
            });
        }
        if (proximityStateIncluded && manipulationStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(proximityMode.state, manipulationMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(proximityMode.state, manipulationMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
            }));
            if (!selectionStateIncluded)
            {
                transitions.Add(new AsyncAnimator.Transition(manipulationMode.leftState, proximityMode.state, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }));
                transitions.Add(new AsyncAnimator.Transition(manipulationMode.rightState, proximityMode.state, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }));
            }
        }

        // proximity disabled

        if (!proximityStateIncluded && selectionStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(noneState, selectionMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(selectionMode.leftState, noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
            }));

            transitions.Add(new AsyncAnimator.Transition(noneState, selectionMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(selectionMode.rightState, noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
            }));
        }
        if (!proximityStateIncluded && !selectionStateIncluded && manipulationStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(noneState, manipulationMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(manipulationMode.leftState, noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));

            transitions.Add(new AsyncAnimator.Transition(noneState, manipulationMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(manipulationMode.rightState, noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
            }));
        }

        return transitions;
    }

    /// <summary>
    /// Wait for trigger duration before changing parameter value to false.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    private IEnumerator WaitForTriggerDuration(UMI3DUser user, bool isLeft)
    {
        yield return new WaitForSeconds(manipulationMode.triggerDuration);
        if (!asyncAnimators.ContainsKey(user)) // case where user left in meanwhile
            yield break;

        string parameter = isLeft ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
        TransactionHelper.DispatchAsTransaction(asyncAnimators[user].SetParameter(parameter, false));
    }

    #region Messaging

    /// <summary>
    /// Get all the need information about the state
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        proximityMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        proximityMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        selectionMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        selectionMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        manipulationMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        manipulationMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();

        var information = new ComponentSkeletonPoseOnInteractionMessage.InformationMessage
        {
            IsSymmetryHandled = isSymmetryHandled,
            OriginBoneName = BoneTypeHelper.GetBoneName(OriginBoneType),
            OriginBoneCoupleName = BoneTypeHelper.GetBoneName(OriginBoneType),
            ActivationDistance = ActivationDistance,
            IgnoreHeightInDistance = IgnoreHeightInDistance,

            ProximityPoseMode = (ComponentSkeletonPoseOnInteractionMessage.ProximityModeInformationSubcomponentMessage)proximityMode.GetInformation(),

            SelectionPoseMode = (ComponentSkeletonPoseOnInteractionMessage.SelectionModeInformationSubcomponentMessage)selectionMode.GetInformation(),

            ManipulationPoseMode = (ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage)manipulationMode.GetInformation(),
        };

        return information;
    }

    /// <summary>
    /// Receive a message
    /// </summary>
    /// <param name="message"></param>
    public override void ReceiveMessage(AbstractComponentMessage componentMessage)
    {
        if (componentMessage is ComponentSkeletonPoseOnInteractionMessage poseSelectorMessage)
        {
            switch (poseSelectorMessage)
            {
                case ComponentSkeletonPoseOnInteractionMessage.SetIsSymmetryHandled message:
                    {
                        SetIsSymmetryHandled(message.IsSymmetryHandled);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneMessage message:
                    {
                        SetOriginBone(message.OriginBoneName);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.SetOriginBoneCoupleMessage message:
                    {
                        SetOriginBoneCouple(message.OriginBoneCoupleName);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.SetActivationDistanceMessage message:
                    {
                        SetActivationDistance(message.ActivationDistance);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.SetIgnoreHeightInDistanceMessage message:
                    {
                        SetIgnoreHeightInDistance(message.IgnoreHeightInDistance);
                        return;
                    }

                case ComponentSkeletonPoseOnInteractionMessage.InformationMessage message:
                    {
                        SetIsSymmetryHandled(message.IsSymmetryHandled);
                        SetOriginBone(message.OriginBoneName);
                        SetOriginBoneCouple(message.OriginBoneCoupleName);
                        SetActivationDistance(message.ActivationDistance);
                        SetIgnoreHeightInDistance(message.IgnoreHeightInDistance);

                        proximityMode.ReceiveMessage(message.ProximityPoseMode);
                        selectionMode.ReceiveMessage(message.SelectionPoseMode);
                        manipulationMode.ReceiveMessage(message.ManipulationPoseMode);

                        return;
                    }

                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(componentMessage, this), false);
                    break;
            }
        }
        else if (componentMessage is AbstractSubcomponentMessage subcomponentMessage)
        {
            proximityMode.ReceiveMessage(subcomponentMessage);
            selectionMode.ReceiveMessage(subcomponentMessage);
            manipulationMode.ReceiveMessage(subcomponentMessage);
        }
    }

    private void SetIsSymmetryHandled(bool isSymmetryHandled)
    {
        if (isSymmetryHandled)
            SetOriginBoneCouple(this.MagnitudeConditionRight.Bone.ToString());
        else
            SetOriginBone(this.MagnitudeConditionRight.Bone.ToString());

        SetValueAndNotifyIfChanged(ref this.isSymmetryHandled, isSymmetryHandled);
    }

    private void SetOriginBone(string boneName)
    {
        if (isSymmetryHandled)
            return;

        uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == boneName).Key;
        boneType = boneType != default ? boneType : BoneType.Hips;

        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionRight.Bone, boneType);
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionLeft.Bone, boneType);
        UpdateBoundingSphere();
    }

    private void SetOriginBoneCouple(string boneName)
    {
        if (!isSymmetryHandled)
            return;

        uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == boneName).Key;
        boneType = boneType != default ? boneType : BoneType.Hips;

        bool boneIsRight = boneName.StartsWith('R');

        uint otherBoneType = BoneTypeHelper.GetSymmetricBoneType(boneType);

        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionRight.Bone, boneIsRight ? boneType : otherBoneType);
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionLeft.Bone, boneIsRight ? otherBoneType : boneType);
        UpdateBoundingSphere();
    }

    private void SetActivationDistance(float distance)
    {
        distance = distance < 0 ? 0 : distance;

        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionRight.Distance, distance);
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionLeft.Distance, distance);
        UpdateBoundingSphere();
    }

    private void SetIgnoreHeightInDistance(bool value)
    {
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionRight.IgnoreHeight, value);
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionLeft.IgnoreHeight, value);
        UpdateBoundingSphere();
    }

    #endregion Messaging
}