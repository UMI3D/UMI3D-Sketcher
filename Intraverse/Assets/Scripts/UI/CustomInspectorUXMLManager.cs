using UnityEngine;
using UnityEngine.UIElements;

public class CustomInspectorUXMLManager : MonoBehaviour
{
    public static CustomInspectorUXMLManager Singleton = null;

    [SerializeField]
    private VisualTreeAsset colorInput;
    public VisualTreeAsset ColorInput => colorInput;

    [SerializeField]
    private VisualTreeAsset assetInput;
    public VisualTreeAsset AssetInput => assetInput;

    [SerializeField]
    private VisualTreeAsset tinyAssetInput;
    public VisualTreeAsset TinyAssetInput => tinyAssetInput;

    [SerializeField]
    private VisualTreeAsset toolboxAssetInput;
    public VisualTreeAsset ToolboxAssetInput => toolboxAssetInput;

    [SerializeField]
    private VisualTreeAsset rangeVector2Field;
    public VisualTreeAsset RangeVector2Field => rangeVector2Field;

    [SerializeField]
    private VisualTreeAsset vector2Field;
    public VisualTreeAsset Vector2Field => vector2Field;

    [SerializeField]
    private VisualTreeAsset vector3Field;
    public VisualTreeAsset Vector3Field => vector3Field;

    [SerializeField]
    private readonly VisualTreeAsset dropdownMenu;
    public VisualTreeAsset DropdownMenu => dropdownMenu;

    [SerializeField]
    private VisualTreeAsset dropdownMenuNoLabel;
    public VisualTreeAsset DropdownMenuNoLabel => dropdownMenuNoLabel;

    [SerializeField]
    private VisualTreeAsset dropdownMenuToolBoxMaker;
    public VisualTreeAsset DropdownMenuToolBoxMaker => dropdownMenuToolBoxMaker;

    [SerializeField]
    private VisualTreeAsset mathComparatorField;
    public VisualTreeAsset MathComparatorField => mathComparatorField;

    private void Awake()
    {
        if (Singleton == null)
            Singleton = this;
    }
}
