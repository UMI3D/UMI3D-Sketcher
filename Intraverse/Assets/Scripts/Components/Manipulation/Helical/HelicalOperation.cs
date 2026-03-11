using DigitalTwinMaker.Connector;
using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationHelical.
/// </summary>
public class HelicalOperation : AbstractManipulationOperation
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

    public HelicalOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationHelicalMessage helicalOpMsg)
        {
            initialPosition = helicalOpMsg.initialPosition;
            destinationPosition = helicalOpMsg.destinationPosition;
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationHelicalMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var helical = manipulation as ComponentManipulationHelical;
        float targetPosition = helical.CurrentRealPosition > destinationPosition.x ? destinationPosition.x : destinationPosition.y;

        helical.MoveTo(interaction.user as UMI3DCollaborationUser, targetPosition, 0.01f);
    }

    #endregion

    #region Abstract Manipulation Operation

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationHelicalMessage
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
        if (message is InformationOperationHelicalMessage helicalMsg)
        {
            initialPosition = helicalMsg.initialPosition;
            destinationPosition = helicalMsg.destinationPosition;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationHelicalMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        var helical = manipulation as ComponentManipulationHelical;

        bool res = false;

        if (helical != null)
        {
            if (initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((initialPosition.x <= helical.CurrentRealPosition) && (helical.CurrentRealPosition <= initialPosition.y))
                    return true;
            }
            else
            {
                if ((initialPosition.x >= helical.CurrentRealPosition) || (helical.CurrentRealPosition >= initialPosition.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationHelical, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        var helical = manipulation as ComponentManipulationHelical;

        if (helical != null)
        {
            if (destinationConditionType == OperationRangeConditionType.Inside)
                return (destinationPosition.x <= helical.CurrentRealPosition) && (helical.CurrentRealPosition <= destinationPosition.y);
            else
                return (destinationPosition.x >= helical.CurrentRealPosition) || (helical.CurrentRealPosition >= destinationPosition.y);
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
public class InformationOperationHelicalMessage : InformationManipulationOperationMessage
{
    public SerializableVector2 initialPosition = Vector2.zero;

    public SerializableVector2 destinationPosition = Vector2.zero;
}

#endregion