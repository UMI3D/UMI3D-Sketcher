using Gfi.Utils.Json;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationPlaneContact.
/// </summary>
public class PlaneContactOperation : AbstractManipulationOperation
{
    #region Fields

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the start along the first axis.
    /// </summary>
    public Vector2 initialPositionAxis1;

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the start along the second axis.
    /// </summary>
    public Vector2 initialPositionAxis2;

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the end along the first axis to perform this operation.
    /// </summary>
    public Vector2 destinationPositionAxis1;

    /// <summary>
    /// Defines the range [min; max], in meters, within the position should be at the end along the second axis to perform this operation.
    /// </summary>
    public Vector2 destinationPositionAxis2;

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

    public PlaneContactOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationPlaneContactMessage planeContactOpMsg)
        {
            this.initialPositionAxis1 = planeContactOpMsg.initialPositionAxis1;
            this.destinationPositionAxis1 = planeContactOpMsg.destinationPositionAxis1;
            this.initialPositionAxis2 = planeContactOpMsg.initialPositionAxis2;
            this.destinationPositionAxis2 = planeContactOpMsg.destinationPositionAxis2;
            this.initialAngle = planeContactOpMsg.initialAngle;
            this.destinationAngle = planeContactOpMsg.destinationAngle;
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationPlaneContactMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var planeContact = this.manipulation as ComponentManipulationPlaneContact;
        float targetPositionAxis1 = (this.destinationPositionAxis1.x + this.destinationPositionAxis1.y) / 2;
        float targetPositionAxis2 = (this.destinationPositionAxis2.x + this.destinationPositionAxis2.y) / 2;
        float targetAngle = planeContact.CurrentRealAngle > this.destinationAngle.x ? this.destinationAngle.x : this.destinationAngle.y;
        var targetPosition = new Vector2(targetPositionAxis1, targetPositionAxis2);

        float epsilonPosition = Mathf.Min(Mathf.Abs((this.destinationPositionAxis1.y - this.destinationPositionAxis1.x) / 2), Mathf.Abs((this.destinationPositionAxis2.y - this.destinationPositionAxis2.x) / 2));
        epsilonPosition = Mathf.Min(epsilonPosition, 0.05f);

        planeContact.MoveTo(interaction.user as UMI3DCollaborationUser, targetPosition, epsilonPosition, targetAngle, 1);
    }

    #endregion

    #region Abstract Manipulation Operation

    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationPlaneContactMessage
        {
            initialAngle = this.initialAngle,
            destinationAngle = this.destinationAngle,
            initialPositionAxis1 = this.initialPositionAxis1,
            destinationPositionAxis1 = this.destinationPositionAxis1,
            initialPositionAxis2 = this.initialPositionAxis2,
            destinationPositionAxis2 = this.destinationPositionAxis2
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
        if (message is InformationOperationPlaneContactMessage planeContactMsg)
        {
            this.initialAngle = planeContactMsg.initialAngle;
            this.destinationAngle = planeContactMsg.destinationAngle;
            this.initialPositionAxis1 = planeContactMsg.initialPositionAxis1;
            this.initialPositionAxis2 = planeContactMsg.initialPositionAxis2;
            this.destinationPositionAxis1 = planeContactMsg.destinationPositionAxis1;
            this.destinationPositionAxis2 = planeContactMsg.destinationPositionAxis2;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationPlaneContactMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        bool res = false;

        if (this.manipulation is ComponentManipulationPlaneContact planeContact)
        {
            if (this.initialConditionType == OperationRangeConditionType.Inside)
            {
                if ((this.initialPositionAxis1.x <= planeContact.CurrentRealPositionAxis1) && (planeContact.CurrentRealPositionAxis1 <= this.initialPositionAxis1.y)
                     && (this.initialPositionAxis2.x <= planeContact.CurrentRealPositionAxis2) && (planeContact.CurrentRealPositionAxis2 <= this.initialPositionAxis2.y))
                    res = true;
            }
            else
            {
                if ((this.initialPositionAxis1.x >= planeContact.CurrentRealPositionAxis1) || (planeContact.CurrentRealPositionAxis1 >= this.initialPositionAxis1.y)
                    || (this.initialPositionAxis2.x >= planeContact.CurrentRealPositionAxis2) || (planeContact.CurrentRealPositionAxis2 >= this.initialPositionAxis2.y))
                    res = true;
            }

            if (planeContact.IsRotationEnabled)
            {
                if (this.initialConditionType == OperationRangeConditionType.Inside)
                    res = res && (this.initialAngle.x <= planeContact.CurrentRealAngle) && (planeContact.CurrentRealAngle <= this.initialAngle.y);
                else
                    res = (res && (this.initialAngle.x >= planeContact.CurrentRealAngle)) || (planeContact.CurrentRealAngle >= this.initialAngle.y);
            }

            return res;
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationPlaneContact, not a " + this.manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        bool res = false;

        if (manipulation is ComponentManipulationPlaneContact planeContact)
        {
            if (this.destinationConditionType == OperationRangeConditionType.Inside)
            {
                if ((this.destinationPositionAxis1.x <= planeContact.CurrentRealPositionAxis1) && (planeContact.CurrentRealPositionAxis1 <= this.destinationPositionAxis1.y)
                    && (this.destinationPositionAxis2.x <= planeContact.CurrentRealPositionAxis2) && (planeContact.CurrentRealPositionAxis2 <= this.destinationPositionAxis2.y))
                    res = true;
            }
            else
            {
                if ((this.destinationPositionAxis1.x >= planeContact.CurrentRealPositionAxis1) || (planeContact.CurrentRealPositionAxis1 >= this.destinationPositionAxis1.y)
                   || (this.destinationPositionAxis2.x >= planeContact.CurrentRealPositionAxis2) || (planeContact.CurrentRealPositionAxis2 >= this.destinationPositionAxis2.y))
                    res = true;
            }

            if (planeContact.IsRotationEnabled)
            {
                if (this.initialConditionType == OperationRangeConditionType.Inside)
                    res = res && (this.destinationAngle.x <= planeContact.CurrentRealAngle) && (planeContact.CurrentRealAngle <= this.destinationAngle.y);
                else
                    res = (res && (this.destinationAngle.x >= planeContact.CurrentRealAngle)) || (planeContact.CurrentRealAngle >= this.destinationAngle.y);
            }

            return res;
        }
        else
            return res;
    }

    #endregion
}

#region Message 

/// <summary>
/// <inheritdoc/>
/// </summary>
public class InformationOperationPlaneContactMessage : InformationManipulationOperationMessage
{

    public SerializableVector2 initialPositionAxis1 = Vector2.zero;

    public SerializableVector2 initialPositionAxis2 = Vector2.zero;

    public SerializableVector2 destinationPositionAxis1 = Vector2.zero;

    public SerializableVector2 destinationPositionAxis2 = Vector2.zero;

    public SerializableVector2 initialAngle = Vector2.zero;

    public SerializableVector2 destinationAngle = Vector2.zero;
}

#endregion