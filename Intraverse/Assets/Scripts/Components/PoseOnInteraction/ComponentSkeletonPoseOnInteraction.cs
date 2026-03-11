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
    public bool IsSymmetryHandled => this.isSymmetryHandled;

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
    public float ActivationDistance => this.MagnitudeConditionRight?.Distance ?? 1f;
    public bool IgnoreHeightInDistance => this.MagnitudeConditionRight?.IgnoreHeight ?? false;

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

    /// <summary>
    /// When this instance of the component is destroyed
    /// </summary>
    /// <param name="transaction"></param>
    /// <param name="notifyPlayAPI"></param>
    public override void OnClear(Transaction transaction, bool notifyPlayAPI = true)
    {
        base.OnClear(transaction, notifyPlayAPI);

        this.proximityMode.OnClear();
        this.selectionMode.OnClear();
        this.manipulationMode.OnClear();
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

        this.node = gameObject.GetComponent<UMI3DNode>();
        asset.DeclareInteraction(this, true, out _);
        this.interactable = gameObject.GetComponent<UMI3DInteractable>();

        this.HMDCondition = new UMI3DEnvironmentPoseCondition();

        this.MagnitudeConditionRight = new MagnitudeCondition() { RelativeNode = this.node, Bone = this.OriginBoneType, Distance = this.ActivationDistance };
        this.MagnitudeConditionLeft = new MagnitudeCondition() { RelativeNode = this.node, Bone = this.OriginBoneType, Distance = this.ActivationDistance };
        this.MagnitudeConditionBoundingSphereRight = new MagnitudeCondition() { RelativeNode = this.node, Bone = this.OriginBoneType, Distance = this.ActivationDistance * Mathf.Sqrt(2) };
        this.MagnitudeConditionBoundingSphereLeft = new MagnitudeCondition() { RelativeNode = this.node, Bone = this.OriginBoneType, Distance = this.ActivationDistance * Mathf.Sqrt(2) };

        // retrieve default pose
        this.proximityMode = new(this, "1");
        this.proximityMode.Setup();

        this.selectionMode = new(this, "2");
        this.selectionMode.Setup();

        this.manipulationMode = new(this, "3");
        this.manipulationMode.Setup();

        InitPoseGraph();

        InitUserListeners();

        InitInteractionListeners(gameObject);
    }

    private void InitPoseGraph()
    {
        this.states = new List<AsyncAnimator.AbstractState>()
        {
            this.noneState,

            this.proximityMode.state,

            this.selectionMode.leftState,
            this.selectionMode.rightState,

            this.manipulationMode.leftState,
            this.manipulationMode.rightState,
        };

        // make a state machine from states
        this.transitions = CreateStateGraph(this.proximityMode.enabled, this.selectionMode.enabled, this.manipulationMode.enabled);
    }

    private void InitUserListeners()
    {
        // setup lifecycle join/leave
        UMI3DServer.Instance.OnUserActive.AddListener((user) =>
        {
            AsyncAnimator animator = new(user, this.proximityMode.enabled ? this.proximityMode.state : this.noneState)
            {
                Parameters = new List<AsyncAnimator.Parameter>()
                {
                        new(SelectionMode.STATE_NAME_RIGHT, false),
                        new(SelectionMode.STATE_NAME_LEFT, false),
                        new(ManipulationMode.STATE_NAME_RIGHT, false),
                        new(ManipulationMode.STATE_NAME_LEFT, false),
                },
                Transitions = this.transitions,
                States = this.states.Cast<AsyncAnimator.AbstractState>().ToList()
            };
            this.asyncAnimators.Add(user, animator);

            Transaction t = TransactionHelper.Create(true);
            t.AddIfNotNull(user.HasHeadMountedDisplay ? this.HMDCondition.Validate(user) : this.HMDCondition.Invalidate(user));
            t.AddIfNotNull(animator.Start());
            TransactionHelper.Dispatch(t);
        });

        UMI3DServer.Instance.OnUserLeave.AddListener((user) =>
        {
            this.asyncAnimators.Remove(user);
        });
    }

    private void InitInteractionListeners(GameObject gameObject)
    {
        // set up all parameters listening
        this.interactable.onHoverEnter.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, true));
        });

        this.interactable.onHoverExit.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, false));
        });

        this.interactable.onProjection.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, true));
        });

        this.interactable.onRelease.AddListener((content) =>
        {
            string parameter = content.boneType == BoneType.LeftHand ? SelectionMode.STATE_NAME_LEFT : SelectionMode.STATE_NAME_RIGHT;
            TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, false));
        });

        foreach (UMI3DEvent umi3DEvent in gameObject.GetComponents<UMI3DEvent>())
        {
            umi3DEvent.onHold.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, true));
            });
            umi3DEvent.onRelease.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, false));
            });
            umi3DEvent.onTrigger.AddListener((content) =>
            {
                string parameter = content.boneType == BoneType.LeftHand ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
                TransactionHelper.DispatchAsTransaction(this.asyncAnimators[content.user].SetParameter(parameter, true));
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
        this.MagnitudeConditionBoundingSphereRight ??= new MagnitudeCondition();
        this.MagnitudeConditionBoundingSphereRight.RelativeNode = this.MagnitudeConditionRight.RelativeNode;
        this.MagnitudeConditionBoundingSphereRight.Bone = this.MagnitudeConditionRight.Bone;
        this.MagnitudeConditionBoundingSphereRight.Distance = this.MagnitudeConditionRight.Distance * Mathf.Sqrt(2);
        this.MagnitudeConditionBoundingSphereRight.IgnoreHeight = false;

        this.MagnitudeConditionBoundingSphereLeft ??= new MagnitudeCondition();
        this.MagnitudeConditionBoundingSphereLeft.RelativeNode = this.MagnitudeConditionLeft.RelativeNode;
        this.MagnitudeConditionBoundingSphereLeft.Bone = this.MagnitudeConditionLeft.Bone;
        this.MagnitudeConditionBoundingSphereLeft.Distance = this.MagnitudeConditionLeft.Distance * Mathf.Sqrt(2);
        this.MagnitudeConditionBoundingSphereLeft.IgnoreHeight = false;
    }

    public void UpdateGraph()
    {
        this.transitions = CreateStateGraph(this.proximityMode.enabled, this.selectionMode.enabled, this.manipulationMode.enabled);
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
                new(this.proximityMode.state, this.selectionMode.leftState, new()
                {
                    new ((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
                }),
                new(this.proximityMode.state, this.selectionMode.rightState, new()
                {
                    new ((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
                }),

                new(this.selectionMode.leftState, this.proximityMode.state,  new()
                {
                    new ((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
                }),
                new(this.selectionMode.rightState, this.proximityMode.state,  new()
                {
                    new ((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
                })
            });
        }

        if (selectionStateIncluded && manipulationStateIncluded)
        {
            transitions.AddRange(new List<AsyncAnimator.Transition>()
            {
                new(this.selectionMode.leftState, this.manipulationMode.leftState, new()
                {
                    new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }),
                new(this.selectionMode.rightState, this.manipulationMode.rightState, new()
                {
                    new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }),

                new(this.manipulationMode.leftState, this.selectionMode.leftState, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }),
                new(this.manipulationMode.rightState, this.selectionMode.rightState, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }),
            });
        }

        if (proximityStateIncluded && manipulationStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(this.proximityMode.state, this.manipulationMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(this.proximityMode.state, this.manipulationMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
            }));
            if (!selectionStateIncluded)
            {
                transitions.Add(new AsyncAnimator.Transition(this.manipulationMode.leftState, this.proximityMode.state, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
                }));
                transitions.Add(new AsyncAnimator.Transition(this.manipulationMode.rightState, this.proximityMode.state, new()
                {
                    new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
                }));
            }
        }

        // proximity disabled

        if (!proximityStateIncluded && selectionStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(this.noneState, this.selectionMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(this.selectionMode.leftState, this.noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_LEFT)),
            }));

            transitions.Add(new AsyncAnimator.Transition(this.noneState, this.selectionMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(this.selectionMode.rightState, this.noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, SelectionMode.STATE_NAME_RIGHT)),
            }));
        }

        if (!proximityStateIncluded && !selectionStateIncluded && manipulationStateIncluded)
        {
            transitions.Add(new AsyncAnimator.Transition(this.noneState, this.manipulationMode.leftState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(this.manipulationMode.leftState, this.noneState, new()
            {
                new((AnimatorParameters) => !CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_LEFT)),
            }));

            transitions.Add(new AsyncAnimator.Transition(this.noneState, this.manipulationMode.rightState, new()
            {
                new((AnimatorParameters) => CheckAnimatorParameter(AnimatorParameters, ManipulationMode.STATE_NAME_RIGHT)),
            }));
            transitions.Add(new AsyncAnimator.Transition(this.manipulationMode.rightState, this.noneState, new()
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
        yield return new WaitForSeconds(this.manipulationMode.triggerDuration);
        if (!this.asyncAnimators.ContainsKey(user)) // case where user left in meanwhile
            yield break;

        string parameter = isLeft ? ManipulationMode.STATE_NAME_LEFT : ManipulationMode.STATE_NAME_RIGHT;
        TransactionHelper.DispatchAsTransaction(this.asyncAnimators[user].SetParameter(parameter, false));
    }

    #region Messaging

    /// <summary>
    /// Get all the need information about the state
    /// </summary>
    /// <returns></returns>
    public override AbstractComponentMessage GetInformation()
    {
        this.proximityMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        this.proximityMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        this.selectionMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        this.selectionMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        this.manipulationMode.PoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();
        this.manipulationMode.symmetricalPoseAnimation ??= IntraversePoseRegister.Instance.PoseAnimations.FirstOrDefault();

        var information = new ComponentSkeletonPoseOnInteractionMessage.InformationMessage
        {
            IsSymmetryHandled = this.isSymmetryHandled,
            OriginBoneName = BoneTypeHelper.GetBoneName(this.OriginBoneType),
            OriginBoneCoupleName = BoneTypeHelper.GetBoneName(this.OriginBoneType),
            ActivationDistance = this.ActivationDistance,
            IgnoreHeightInDistance = this.IgnoreHeightInDistance,

            ProximityPoseMode = (ComponentSkeletonPoseOnInteractionMessage.ProximityModeInformationSubcomponentMessage)this.proximityMode.GetInformation(),

            SelectionPoseMode = (ComponentSkeletonPoseOnInteractionMessage.SelectionModeInformationSubcomponentMessage)this.selectionMode.GetInformation(),

            ManipulationPoseMode = (ComponentSkeletonPoseOnInteractionMessage.ManipulationModeInformationSubcomponentMessage)this.manipulationMode.GetInformation(),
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

                        this.proximityMode.ReceiveMessage(message.ProximityPoseMode);
                        this.selectionMode.ReceiveMessage(message.SelectionPoseMode);
                        this.manipulationMode.ReceiveMessage(message.ManipulationPoseMode);

                        return;
                    }

                default:
                    DigitalTwinMaker.Console.Log(new MessageUnknownForComponent(componentMessage, this), false);
                    break;
            }
        }
        else if (componentMessage is AbstractSubcomponentMessage subcomponentMessage)
        {
            this.proximityMode.ReceiveMessage(subcomponentMessage);
            this.selectionMode.ReceiveMessage(subcomponentMessage);
            this.manipulationMode.ReceiveMessage(subcomponentMessage);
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
        if (this.isSymmetryHandled)
            return;

        uint boneType = BoneTypeHelper.GetBoneNames().FirstOrDefault(x => x.Value == boneName).Key;
        boneType = boneType != default ? boneType : BoneType.Hips;

        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionRight.Bone, boneType);
        SetValueAndNotifyIfChanged(ref this.MagnitudeConditionLeft.Bone, boneType);
        UpdateBoundingSphere();
    }

    private void SetOriginBoneCouple(string boneName)
    {
        if (!this.isSymmetryHandled)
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