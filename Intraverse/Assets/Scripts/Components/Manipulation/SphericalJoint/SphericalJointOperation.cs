using DigitalTwinMaker.Connector;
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
            twistInitialAngle = sphericalJointOpMsg.twistInitialAngle;
            twistDestinationAngle = sphericalJointOpMsg.twistDestinationAngle;
            spinInitialAngle = sphericalJointOpMsg.spinInitialAngle;
            spinDestinationAngle = sphericalJointOpMsg.spinDestinationAngle;
            tiltInitialAngle = sphericalJointOpMsg.tiltInitialAngle;
            tiltDestinationAngle = sphericalJointOpMsg.tiltDestinationAngle;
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
        var sphericalJoint = manipulation as ComponentManipulationSphericalJoint;
        float targetTiltAngle = sphericalJoint.CurrentRealTiltAngle > tiltDestinationAngle.x ? tiltDestinationAngle.x : tiltDestinationAngle.y;
        float targetSpinAngle = (spinDestinationAngle.x + spinDestinationAngle.y) / 2;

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
            tiltInitialAngle = tiltInitialAngle,
            tiltDestinationAngle = tiltDestinationAngle,
            spinInitialAngle = spinInitialAngle,
            spinDestinationAngle = spinDestinationAngle,
            twistInitialAngle = twistInitialAngle,
            twistDestinationAngle = twistDestinationAngle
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
            tiltInitialAngle = sphericalJointMsg.tiltInitialAngle;
            tiltDestinationAngle = sphericalJointMsg.tiltDestinationAngle;
            spinInitialAngle = sphericalJointMsg.spinInitialAngle;
            spinDestinationAngle = sphericalJointMsg.spinDestinationAngle;
            twistInitialAngle = sphericalJointMsg.twistInitialAngle;
            twistDestinationAngle = sphericalJointMsg.twistDestinationAngle;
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
        var sphericalJoint = manipulation as ComponentManipulationSphericalJoint;

        bool res = false;

        if (sphericalJoint != null)
        {
            if (initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((tiltInitialAngle.x <= sphericalJoint.CurrentRealTiltAngle) && (sphericalJoint.CurrentRealTiltAngle <= tiltInitialAngle.y) &&
                    (spinInitialAngle.x <= sphericalJoint.CurrentRealSpinAngle) && (sphericalJoint.CurrentRealSpinAngle <= spinInitialAngle.y))
                    return true;
            }
            else
            {
                if ((tiltInitialAngle.x >= sphericalJoint.CurrentRealTiltAngle) || (sphericalJoint.CurrentRealTiltAngle >= tiltInitialAngle.y) ||
                    (spinInitialAngle.x >= sphericalJoint.CurrentRealSpinAngle) || (sphericalJoint.CurrentRealSpinAngle >= spinInitialAngle.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationSphericalJoint, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        var sphericalJoint = manipulation as ComponentManipulationSphericalJoint;

        if (sphericalJoint != null)
        {
            if (destinationConditionType == OperationRangeConditionType.Inside)
            {
                return ((tiltDestinationAngle.x <= sphericalJoint.CurrentRealTiltAngle) && (sphericalJoint.CurrentRealTiltAngle <= tiltDestinationAngle.y) &&
                    (spinDestinationAngle.x <= sphericalJoint.CurrentRealSpinAngle) && (sphericalJoint.CurrentRealSpinAngle <= spinDestinationAngle.y));
            }
            else
            {
                return ((tiltDestinationAngle.x >= sphericalJoint.CurrentRealTiltAngle) || (sphericalJoint.CurrentRealTiltAngle >= tiltDestinationAngle.y) ||
                    (spinDestinationAngle.x >= sphericalJoint.CurrentRealSpinAngle) || (sphericalJoint.CurrentRealSpinAngle >= spinDestinationAngle.y));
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