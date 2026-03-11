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
        this.activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
        this.active = false;
        this.popUp = popUp;
    }

    #endregion

    #region Registrations

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void RegisterCallbacksOnTarget()
    {
        this.target.RegisterCallback<MouseDownEvent>(OnMouseDown);
        this.target.RegisterCallback<MouseMoveEvent>(OnMouseMove);
        this.target.RegisterCallback<MouseUpEvent>(OnMouseUp);
    }

    /// <summary>
    /// <inheritdoc/>
    /// </summary>
    protected override void UnregisterCallbacksFromTarget()
    {
        this.target.UnregisterCallback<MouseDownEvent>(OnMouseDown);
        this.target.UnregisterCallback<MouseMoveEvent>(OnMouseMove);
        this.target.UnregisterCallback<MouseUpEvent>(OnMouseUp);
    }

    #endregion

    #region OnMouseDown

    protected virtual void OnMouseDown(MouseDownEvent e)
    {
        if (this.target.panel.focusController.focusedElement is TextField)
            return;

        if (this.active)
        {
            e.StopImmediatePropagation();
            return;
        }

        if (CanStartManipulation(e))
        {
            this.start = e.localMousePosition;

            this.active = true;
            this.target.CaptureMouse();
            e.StopPropagation();

            this.target.BringToFront();
            PopUpManager.Instance.BringPopUpActionToFront(this.popUp);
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
        if (!this.popUp.IsDisplayed())
        {
            ClosePopUp(e);
        }

        if (!this.active || !this.target.HasMouseCapture())
            return;

        Vector2 diff = e.localMousePosition - this.start;

        float heightDivTwo = -this.target.layout.height / 2;
        float widthDivTwo = -this.target.layout.width / 2;

        this.target.style.top = Mathf.Clamp(this.target.layout.y + diff.y, heightDivTwo, Screen.height + heightDivTwo);
        this.target.style.left = Mathf.Clamp(this.target.layout.x + diff.x, widthDivTwo, Screen.width + widthDivTwo);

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
        if (!this.active || !this.target.HasMouseCapture() || !CanStopManipulation(e))
            return;

        ClosePopUp(e);
    }

    private void ClosePopUp(EventBase e)
    {
        this.active = false;
        this.target.ReleaseMouse();
        e.StopPropagation();
    }

    #endregion
}