using umi3d.edk.interaction;
using UnityEngine;

/// <summary>
/// This class defines an operation which can be done by a ComponentManipulationButton.
/// </summary>
public class ButtonOperation : AbstractManipulationOperation
{
    #region Methods
    public ButtonOperation(InformationManipulationOperationMessage msg, AbstractManipulationComponent manipulation) : base(msg, manipulation)
    {
        if (msg is InformationOperationButtonMessage)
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
        var button = manipulation as ComponentManipulationButton;
        button.Click(interaction);
    }

    #endregion


    #region AbstractManipulationOperation

    public override InformationProcessOperationMessage GetInformation()
    {
        var msg = new InformationOperationButtonMessage();

        SetInformationMessage(msg);

        return msg;
    }

    /// <summary>
    /// <inheritdoc></inheritdoc>/>
    /// </summary>
    /// <param name="message"></param>
    protected override void UpdateSpecificData(InformationProcessOperationMessage message)
    {
        if (message is InformationOperationButtonMessage)
        {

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
        var button = manipulation as ComponentManipulationButton;

        bool res = false;

        if (button != null)
        {
            return true;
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
        var button = manipulation as ComponentManipulationButton;

        if (button != null)
        {
            return true;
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
public class InformationOperationButtonMessage : InformationManipulationOperationMessage
{
}

#endregion