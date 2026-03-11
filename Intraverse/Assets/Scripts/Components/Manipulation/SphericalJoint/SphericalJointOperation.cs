using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationSphericalJoint.
/// </summary>
public class SphericalJointOperation : AbstractManipulationOperation
{
    #region Fields

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the start.
    public Vector2 tiltInitialAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the end to perform this operation.
    /// </summary>
    public Vector2 tiltDestinationAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the start.
    public Vector2 spinInitialAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the end to perform this operation.
    /// </summary>
    public Vector2 spinDestinationAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the start.
    /// </summary>
    public Vector2 twistInitialAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the end to perform this operation.
    /// </summary>
    public Vector2 twistDestinationAngle;

    #endregion

    #region Methods

    public SphericalJointOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationSphericalJointMessage sphericalJointOpMsg)
        {
            this.twistInitialAngle = sphericalJointOpMsg.twistInitialAngle;
            this.twistDestinationAngle = sphericalJointOpMsg.twistDestinationAngle;
            this.spinInitialAngle = sphericalJointOpMsg.spinInitialAngle;
            this.spinDestinationAngle = sphericalJointOpMsg.spinDestinationAngle;
            this.tiltInitialAngle = sphericalJointOpMsg.tiltInitialAngle;
            this.tiltDestinationAngle = sphericalJointOpMsg.tiltDestinationAngle;
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationSphericalJointMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var sphericalJoint = this.manipulation as ComponentManipulationSphericalJoint;
        float targetTiltAngle = sphericalJoint.CurrentRealTiltAngle > this.tiltDestinationAngle.x ? this.tiltDestinationAngle.x : this.tiltDestinationAngle.y;
        float targetSpinAngle = (this.spinDestinationAngle.x + this.spinDestinationAngle.y) / 2;

        sphericalJoint.RotateTo(interaction.user as UMI3DCollaborationUser, targetTiltAngle, targetSpinAngle, 1);
    }

    #endregion

    #region Abstract Manipulation Operation

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationSphericalJointMessage
        {
            tiltInitialAngle = this.tiltInitialAngle,
            tiltDestinationAngle = this.tiltDestinationAngle,
            spinInitialAngle = this.spinInitialAngle,
            spinDestinationAngle = this.spinDestinationAngle,
            twistInitialAngle = this.twistInitialAngle,
            twistDestinationAngle = this.twistDestinationAngle
        };
        SetInformationMessage(msg);

        return msg;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="message"></param>
    protected override void UpdateSpecificData(InformationProcessOperationMessage message)
    {
        if (message is InformationOperationSphericalJointMessage sphericalJointMsg)
        {
            this.tiltInitialAngle = sphericalJointMsg.tiltInitialAngle;
            this.tiltDestinationAngle = sphericalJointMsg.tiltDestinationAngle;
            this.spinInitialAngle = sphericalJointMsg.spinInitialAngle;
            this.spinDestinationAngle = sphericalJointMsg.spinDestinationAngle;
            this.twistInitialAngle = sphericalJointMsg.twistInitialAngle;
            this.twistDestinationAngle = sphericalJointMsg.twistDestinationAngle;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationSphericalJointMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        bool res = false;

        if (this.manipulation is ComponentManipulationSphericalJoint sphericalJoint)
        {
            if (this.initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((this.tiltInitialAngle.x <= sphericalJoint.CurrentRealTiltAngle) && (sphericalJoint.CurrentRealTiltAngle <= this.tiltInitialAngle.y) &&
                    (this.spinInitialAngle.x <= sphericalJoint.CurrentRealSpinAngle) && (sphericalJoint.CurrentRealSpinAngle <= this.spinInitialAngle.y))
                    return true;
            }
            else
            {
                if ((this.tiltInitialAngle.x >= sphericalJoint.CurrentRealTiltAngle) || (sphericalJoint.CurrentRealTiltAngle >= this.tiltInitialAngle.y) ||
                    (this.spinInitialAngle.x >= sphericalJoint.CurrentRealSpinAngle) || (sphericalJoint.CurrentRealSpinAngle >= this.spinInitialAngle.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationSphericalJoint, not a " + this.manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        if (manipulation is ComponentManipulationSphericalJoint sphericalJoint)
        {
            if (this.destinationConditionType == OperationRangeConditionType.Inside)
            {
                return ((this.tiltDestinationAngle.x <= sphericalJoint.CurrentRealTiltAngle) && (sphericalJoint.CurrentRealTiltAngle <= this.tiltDestinationAngle.y) &&
                    (this.spinDestinationAngle.x <= sphericalJoint.CurrentRealSpinAngle) && (sphericalJoint.CurrentRealSpinAngle <= this.spinDestinationAngle.y));
            }
            else
            {
                return ((this.tiltDestinationAngle.x >= sphericalJoint.CurrentRealTiltAngle) || (sphericalJoint.CurrentRealTiltAngle >= this.tiltDestinationAngle.y) ||
                    (this.spinDestinationAngle.x >= sphericalJoint.CurrentRealSpinAngle) || (sphericalJoint.CurrentRealSpinAngle >= this.spinDestinationAngle.y));
            }
        }
        else
            return false;
    }

    #endregion
}

#region Message 

/// <summary>
/// <inheritdoc/>
/// </summary>
public class InformationOperationSphericalJointMessage : InformationManipulationOperationMessage
{
    public SerializableVector2 tiltInitialAngle = Vector2.zero;

    public SerializableVector2 tiltDestinationAngle = Vector2.zero;

    public SerializableVector2 spinInitialAngle = Vector2.zero;

    public SerializableVector2 spinDestinationAngle = Vector2.zero;

    public SerializableVector2 twistInitialAngle = Vector2.zero;

    public SerializableVector2 twistDestinationAngle = Vector2.zero;
}

#endregion