using DigitalTwinMaker.UI;
using UnityEngine;
using UnityEngine.UIElements;


/// <summary>
/// This class provides a class for a manipulator which enables users to move <see cref="AbstractPopUp"/>.
/// </summary>
public class PopUpManipulator : MouseManipulator
{
    #region Init

    protected Vector2 start;
    protected bool active;

    /// <summary>
    /// Associated pop up.
    /// </summary>
    private readonly AbstractPopUp popUp;

    /// <summary>
    /// Constructor to create the manipulator.
    /// </summary>
    public PopUpManipulator(AbstractPopUp popUp)
    {
        activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        active = false;
        this.popUp = popUp;
    }

    #endregion

    #region Registrations

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void RegisterCallbacksOnTarget()
    {
        target.RegisterCallback<MouseDownEvent>(OnMouseDown);
        target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
        target.RegisterCallback<MouseUpEvent>(OnMouseUp);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void UnregisterCallbacksFromTarget()
    {
        target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
        target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
        target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
    }

    #endregion

    #region OnMouseDown

    protected virtual void OnMouseDown(MouseDownEvent e)
    {
        if (this.target.panel.focusController.focusedElement is TextField)
            return;

        if (active)
        {
            e.StopImmediatePropagation();
            return;
        }

        if (CanStartManipulation(e))
        {
            start = e.localMousePosition;

            active = true;
            target.CaptureMouse();
            e.StopPropagation();

            target.BringToFront();
            PopUpManager.Instance.BringPopUpActionToFront(popUp);
        }
    }

    #endregion

    #region OnMouseMove

    /// <summary>
    /// Makes the VisualElement follow user's mouse position.
    /// </summary>
    /// <param name="e"></param>
    protected virtual void OnMouseMove(MouseMoveEvent e)
    {
        if (!popUp.IsDisplayed())
        {
            ClosePopUp(e);
        }

        if (!active || !target.HasMouseCapture())
            return;

        Vector2 diff = e.localMousePosition - start;

        float heightDivTwo = -target.layout.height / 2;
        float widthDivTwo = -target.layout.width / 2;

        target.style.top = Mathf.Clamp(target.layout.y + diff.y, heightDivTwo, Screen.height + heightDivTwo);
        target.style.left = Mathf.Clamp(target.layout.x + diff.x, widthDivTwo, Screen.width + widthDivTwo);

        e.StopPropagation();
    }

    #endregion

    #region OnMouseUp

    /// <summary>
    /// Releases the VisualElement currently dragged.
    /// </summary>
    /// <param name="e"></param>
    protected virtual void OnMouseUp(MouseUpEvent e)
    {
        if (!active || !target.HasMouseCapture() || !CanStopManipulation(e))
            return;

        ClosePopUp(e);
    }

    private void ClosePopUp(EventBase e)
    {
        active = false;
        target.ReleaseMouse();
        e.StopPropagation();
    }

    #endregion
}