using DigitalTwinMaker.Scene;
using System.Collections.Generic;

using umi3d.edk;
using umi3d.edk.collaboration;
using umi3d.edk.interaction;
using UnityEngine;


/// <summary>
/// This component enables users to add a button to an object.
/// </summary>
[AssetPath("Components/Basic Interactions")]
[ComponentLabel("Button")]
public class ComponentManipulationButton : AbstractManipulationComponent, IMultiEditable
{
    #region Abstract Manipulation Component

    protected override AbstractManipulationOperation AddOperation(InformationManipulationOperationMessage message, bool update)
    {
        AbstractManipulationOperation operation = null;

        if (message is InformationOperationButtonMessage)
        {
            operation = new ButtonOperation(message, this);
            operations.Add(operation.Id, operation);

            if (update)
                PlayAPI.OnComponentModified(this);
        }
        else
        {
            throw new ImpossibleToCreateManipulationOperatioFromMessageException("Impossible to add a new operation with a " + message.GetType()
                + ". Only InformationOperationButtonMessage are supported for " + GetType() + " component");
        }

        return operation;
    }


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnHold(AbstractInteraction.InteractionEventContent interaction)
    {
        Click(interaction);
    }


    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <param name="interaction"></param>
    public override void OnRelease(AbstractInteraction.InteractionEventContent interaction)
    {

    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    /// <returns></returns>
    public override List<Operation> GetOnValueChangedUMI3DOperations()
    {
        return null;
    }

    public void Click(AbstractInteraction.InteractionEventContent interaction)
    {
        OnManipulationStart(user);
        OnManipulationUpdate(Time.deltaTime, false, false, new(interaction));
        OnManipulationEnd();
    }

    public override void Setup(IComponentCollection collection)
    {
        base.Setup(collection);

        interactable.Display.name = "Button";

        grabEvent.Display.name = "Click on button";

        grabEvent.Hold = false;
        grabEvent.onTrigger.AddListener(OnHold);
    }

    public override void OnValueChange()
    {
    }

    protected override AbstractComponent Clone_CreateEmptyComponent()
    {
        return new ComponentManipulationButton();
    }

    public override void _Clone(AbstractComponent cloned)
    {
        if (cloned is ComponentManipulationButton component)
        {
            CloneCommonData(component);
        }
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void SetTopics()
    {

    }

    public override AbstractComponentMessage GetInformation()
    {
        var msg = new InformationManipulationButtonMessage();

        SetInformationMessage(msg);

        return msg;
    }

    #endregion
}


#region Message

public class InformationManipulationButtonMessage : InformationManipulationMessage
{

}

#endregion