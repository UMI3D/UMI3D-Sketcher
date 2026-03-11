using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationPivotSlider.
/// </summary>
public class PivotSliderOperation : AbstractManipulationOperation
{
    #region Fields

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the start.
    /// </summary>
    public Vector2 initialPosition;

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the end to perform this operation.
    /// </summary>
    public Vector2 destinationPosition;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the start.
    /// </summary>
    public Vector2 initialAngle;

    /// <summary>
    /// Defines the range [min; max], in degrees, within the angle should be at the end to perform this operation.
    /// </summary>
    public Vector2 destinationAngle;

    #endregion

    #region Methods


    public PivotSliderOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationPivotSliderMessage pivotSliderOpMsg)
        {
            initialPosition = pivotSliderOpMsg.initialPosition;
            destinationPosition = pivotSliderOpMsg.destinationPosition;
            initialAngle = pivotSliderOpMsg.initialAngle;
            destinationAngle = pivotSliderOpMsg.destinationAngle;
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationPivotSliderMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var pivotSlider = manipulation as ComponentManipulationPivotSlider;
        float targetPosition = pivotSlider.CurrentRealPosition > destinationPosition.x ? destinationPosition.x : destinationPosition.y;
        float targetAngle = pivotSlider.CurrentRealAngle > destinationAngle.x ? destinationAngle.x : destinationAngle.y;
        float epsilonPosition = Mathf.Min(0.05f, Mathf.Abs(destinationPosition.y - destinationPosition.x));

        pivotSlider.RotateAndMoveTo(interaction.user as UMI3DCollaborationUser, targetAngle, 1, targetPosition, epsilonPosition);
    }

    #endregion

    #region Abstract Manipulation Operation

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationPivotSliderMessage
        {
            destinationPosition = destinationPosition,
            initialPosition = initialPosition,
            destinationAngle = destinationAngle,
            initialAngle = initialAngle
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
        if (message is InformationOperationPivotSliderMessage pivotSliderMsg)
        {
            initialPosition = pivotSliderMsg.initialPosition;
            destinationPosition = pivotSliderMsg.destinationPosition;
            initialAngle = pivotSliderMsg.initialAngle;
            destinationAngle = pivotSliderMsg.destinationAngle;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationPivotSliderMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        var pivotSlider = manipulation as ComponentManipulationPivotSlider;

        bool res = false;

        if (pivotSlider != null)
        {
            if (initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((initialPosition.x <= pivotSlider.CurrentRealPosition) && (pivotSlider.CurrentRealPosition <= initialPosition.y) &&
                    (initialAngle.x <= pivotSlider.CurrentRealAngle) && (pivotSlider.CurrentRealAngle <= initialAngle.y))
                    return true;
            }
            else
            {
                if ((initialPosition.x >= pivotSlider.CurrentRealPosition) || (pivotSlider.CurrentRealPosition >= initialPosition.y) ||
                    (initialAngle.x >= pivotSlider.CurrentRealAngle) || (pivotSlider.CurrentRealAngle >= initialAngle.y))
                    return true;
            }

        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationPivotSlider, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        var pivotSlider = manipulation as ComponentManipulationPivotSlider;

        if (pivotSlider != null)
        {
            if (destinationConditionType == OperationRangeConditionType.Inside)
            {
                return ((destinationPosition.x <= pivotSlider.CurrentRealPosition) && (pivotSlider.CurrentRealPosition <= destinationPosition.y) &&
                    (destinationAngle.x <= pivotSlider.CurrentRealAngle) && (pivotSlider.CurrentRealAngle <= destinationAngle.y));
            }
            else
            {
                return ((destinationPosition.x >= pivotSlider.CurrentRealPosition) || (pivotSlider.CurrentRealPosition >= destinationPosition.y) ||
                    (destinationAngle.x >= pivotSlider.CurrentRealAngle) || (pivotSlider.CurrentRealAngle >= destinationAngle.y));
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
public class InformationOperationPivotSliderMessage : InformationManipulationOperationMessage
{

    public SerializableVector2 initialAngle = Vector2.zero;

    public SerializableVector2 destinationAngle = Vector2.zero;

    public SerializableVector2 initialPosition = Vector2.zero;

    public SerializableVector2 destinationPosition = Vector2.zero;
}

#endregion