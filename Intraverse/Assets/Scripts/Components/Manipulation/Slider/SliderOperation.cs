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
            this.initialPosition = sliderOpMsg.initialPosition;
            this.destinationPosition = sliderOpMsg.destinationPosition;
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
        var slider = this.manipulation as ComponentManipulationSlider;

        float pos = slider.CurrentRealPosition;

        float targetPosition = Mathf.Abs(pos - this.destinationPosition.x) > Mathf.Abs(pos - this.destinationPosition.y) ? this.destinationPosition.x : this.destinationPosition.y;
        float epsilonPosition = Mathf.Min(0.05f, Mathf.Abs(this.destinationPosition.y - this.destinationPosition.x));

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
            destinationPosition = this.destinationPosition,
            initialPosition = this.initialPosition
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
            this.initialPosition = sliderMsg.initialPosition;
            this.destinationPosition = sliderMsg.destinationPosition;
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
        bool res = false;

        if (this.manipulation is ComponentManipulationSlider slider)
        {
            if (this.initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((this.initialPosition.x <= slider.CurrentRealPosition) && (slider.CurrentRealPosition <= this.initialPosition.y))
                    return true;
            }
            else
            {
                if ((this.initialPosition.x >= slider.CurrentRealPosition) || (slider.CurrentRealPosition >= this.initialPosition.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationSlider, not a " + this.manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        if (manipulation is ComponentManipulationSlider slider)
        {
            if (this.initialConditionType == OperationRangeConditionType.Inside)
                return (this.destinationPosition.x <= slider.CurrentRealPosition) && (slider.CurrentRealPosition <= this.destinationPosition.y);
            else
                return (this.destinationPosition.x >= slider.CurrentRealPosition) || (slider.CurrentRealPosition >= this.destinationPosition.y);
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