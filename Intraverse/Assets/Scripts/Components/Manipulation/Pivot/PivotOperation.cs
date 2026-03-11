using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationPivot.
/// </summary>
public class PivotOperation : AbstractManipulationOperation
{
    #region Fields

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

    public PivotOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationPivotMessage)
        {
            UpdateSpecificData(msg);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationManipulationOperationMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var pivot = this.manipulation as ComponentManipulationPivot;

        float pivotAngle = pivot.CurrentRealAngle;
        float targetAngle = Mathf.Abs(pivotAngle - this.destinationAngle.x) > Mathf.Abs(pivotAngle - this.destinationAngle.y) ? this.destinationAngle.x : this.destinationAngle.y;

        pivot.RotateTo(interaction.user as UMI3DCollaborationUser, targetAngle, 1);
    }

    #endregion

    #region AbstractManipulationOperation

    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationPivotMessage
        {
            initialAngle = this.initialAngle,
            destinationAngle = this.destinationAngle
        };
        SetInformationMessage(msg);

        return msg;
    }

    /// <summary>
    /// <inheritdoc></inheritdoc>/>
    /// </summary>
    /// <param name="message"></param>
    protected override void UpdateSpecificData(InformationProcessOperationMessage message)
    {
        if (message is InformationOperationPivotMessage pivotMsg)
        {
            this.initialAngle = pivotMsg.initialAngle;
            this.destinationAngle = pivotMsg.destinationAngle;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationPivotMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        bool res = false;

        if (this.manipulation is ComponentManipulationPivot pivot)
        {
            if (this.initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((this.initialAngle.x <= pivot.CurrentRealAngle) && (pivot.CurrentRealAngle <= this.initialAngle.y))
                    return true;
            }
            else
            {
                if ((this.initialAngle.x >= pivot.CurrentRealAngle) || (pivot.CurrentRealAngle >= this.initialAngle.y))
                    return true;
            }
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationPivot, not a " + this.manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        if (manipulation is ComponentManipulationPivot pivot)
        {
            if (this.destinationConditionType == OperationRangeConditionType.Inside)
                return (this.destinationAngle.x <= pivot.CurrentRealAngle) && (pivot.CurrentRealAngle <= this.destinationAngle.y);
            else
                return (this.destinationAngle.x >= pivot.CurrentRealAngle) || (pivot.CurrentRealAngle >= this.destinationAngle.y);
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
public class InformationOperationPivotMessage : InformationManipulationOperationMessage
{

    public SerializableVector2 initialAngle = Vector2.zero;

    public SerializableVector2 destinationAngle = Vector2.zero;
}

#endregion