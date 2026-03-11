using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// This class provides the current window scale used by users. PixelRatio must be used each time you use <see cref="Input.mousePosition"/>, <see cref="Screen.width"/>
/// or <see cref="Screen.height"/> with UI ToolKit.
/// </summary>
public class ScreenScaler : MonoBehaviour
{
    public UIDocument document;

    /// <summary>
    /// Scale use to display the application, depends on OS settings.
    /// </summary>
    public static float WindowScale = 1f;

    private void Start()
    {
        VisualElement root = this.document.rootVisualElement;
        root.RegisterCallback<GeometryChangedEvent>(e =>
        {
            WindowScale = root.layout.width / Screen.width;
        });
    }
}