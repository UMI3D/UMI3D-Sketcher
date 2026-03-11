using DigitalTwinMaker.Scene;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationSwitchButton.
/// </summary>
public class SwitchButtonOperation : AbstractManipulationOperation
{
    #region Fields
    public TypeOfOperation operationType;
    #endregion

    #region Methods
    public SwitchButtonOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        UpdateSpecificData(msg);
        if (msg is InformationOperationSwitchButtonMessage switchOpMsg)
        {
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("This component can only be init with a InformationOperationButtonMessage message, not with a " + msg.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnPick(AbstractInteraction.InteractionEventContent interaction)
    {
        base.OnPick(interaction);
        var user = (interaction.user as UMI3DCollaborationUser);
        var button = manipulation as ComponentManipulationSwitchButton;
        button.user = user;

        switch (button.switchMode)
        {
            case SwitchButtonMode.Press: // Launch press mode logic 
                button.Click(interaction.user as UMI3DCollaborationUser);
                break;
            case SwitchButtonMode.Delay: // Launch hold/release mode logic
            case SwitchButtonMode.Hold:
                if (!button.isHold)
                {
                    button.OnHold(interaction);
                    button.isHold = true;
                }
                else
                {
                    button.OnRelease(interaction);
                    button.isHold = false;
                }
                break;
            default:
                break;
        }
    }
    #endregion

    #region AbstractManipulationOperation

    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationSwitchButtonMessage
        {
            operationType = operationType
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

        if (message is InformationOperationSwitchButtonMessage switchMessage)
        {
            operationType = switchMessage.operationType;
        }
        else
        {
            Debug.LogError("This operation can only be updated with a InformationOperationButtonMessage, not a " + message.GetType());
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckStartState()
    {
        var button = manipulation as ComponentManipulationSwitchButton;
        bool res = false;

        // Change display operation depend of the state of the component
        if (button != null)
        {
            if (button.switchState == SwitchButtonState.Down && operationType == TypeOfOperation.Up)
            {
                return true;
            }
            else if (button.switchState == SwitchButtonState.Up && operationType == TypeOfOperation.Down)
            {
                return true;
            }
            return false;
        }
        else
        {
            Debug.LogError("This operation can only work with a ComponentManipulationButton, not a " + manipulation.GetType());
        }

        return res;
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override bool CheckIfValidationCondition(AbstractManipulationComponent manipulation)
    {
        return manipulation is ComponentManipulationSwitchButton;
    }

    #endregion
}

#region Message 

/// <summary>
/// <inheritdoc/>
/// </summary>
public class InformationOperationSwitchButtonMessage : InformationManipulationOperationMessage
{
    public TypeOfOperation operationType;
}
public enum TypeOfOperation
{
    Up,
    Down
}
#endregion