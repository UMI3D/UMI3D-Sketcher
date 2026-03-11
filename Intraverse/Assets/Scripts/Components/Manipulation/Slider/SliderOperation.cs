using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationSlider.
/// </summary>
public class SliderOperation : AbstractManipulationOperation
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

    #endregion

    #region Methods


    public SliderOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationSliderMessage sliderOpMsg)
        {
            initialPosition = sliderOpMsg.initialPosition;
            destinationPosition = sliderOpMsg.destinationPosition;
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationSliderMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var slider = manipulation as ComponentManipulationSlider;

        float pos = slider.CurrentRealPosition;

        float targetPosition = Mathf.Abs(pos - destinationPosition.x) > Mathf.Abs(pos - destinationPosition.y) ? destinationPosition.x : destinationPosition.y;
        float epsilonPosition = Mathf.Min(0.05f, Mathf.Abs(destinationPosition.y - destinationPosition.x));

        slider.MoveTo(interaction.user as UMI3DCollaborationUser, targetPosition, epsilonPosition);
    }

    #endregion

    #region Abstract Manipulation Operation

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationSliderMessage
        {
            destinationPosition = destinationPosition,
            initialPosition = initialPosition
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
        if (message is InformationOperationSliderMessage sliderMsg)
        {
            initialPosition = sliderMsg.initialPosition;
            destinationPosition = sliderMsg.destinationPosition;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationSliderMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        var slider = manipulation as ComponentManipulationSlider;

        bool res = false;

        if (slider != null)
        {
            if (initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((initialPosition.x <= slider.CurrentRealPosition) && (slider.CurrentRealPosition <= initialPosition.y))
                    return true;
            }
            else
            {
                if ((initialPosition.x >= slider.CurrentRealPosition) || (slider.CurrentRealPosition >= initialPosition.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationSlider, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        var slider = manipulation as ComponentManipulationSlider;

        if (slider != null)
        {
            if (initialConditionType == OperationRangeConditionType.Inside)
                return (destinationPosition.x <= slider.CurrentRealPosition) && (slider.CurrentRealPosition <= destinationPosition.y);
            else
                return (destinationPosition.x >= slider.CurrentRealPosition) || (slider.CurrentRealPosition >= destinationPosition.y);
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
public class InformationOperationSliderMessage : InformationManipulationOperationMessage
{

    public SerializableVector2 initialPosition = Vector2.zero;

    public SerializableVector2 destinationPosition = Vector2.zero;
}

#endregion