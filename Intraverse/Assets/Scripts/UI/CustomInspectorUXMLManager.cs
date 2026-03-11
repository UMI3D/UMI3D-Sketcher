using UnityEngine;
using UnityEngine.UIElements;

public class CustomInspectorUXMLManager : MonoBehaviour
{
    public static CustomInspectorUXMLManager Singleton = null;

    [SerializeField]
    private VisualTreeAsset colorInput;
    public VisualTreeAsset ColorInput => this.colorInput;

    [SerializeField]
    private VisualTreeAsset assetInput;
    public VisualTreeAsset AssetInput => this.assetInput;

    [SerializeField]
    private VisualTreeAsset tinyAssetInput;
    public VisualTreeAsset TinyAssetInput => this.tinyAssetInput;

    [SerializeField]
    private VisualTreeAsset toolboxAssetInput;
    public VisualTreeAsset ToolboxAssetInput => this.toolboxAssetInput;

    [SerializeField]
    private VisualTreeAsset rangeVector2Field;
    public VisualTreeAsset RangeVector2Field => this.rangeVector2Field;

    [SerializeField]
    private VisualTreeAsset vector2Field;
    public VisualTreeAsset Vector2Field => this.vector2Field;

    [SerializeField]
    private VisualTreeAsset vector3Field;
    public VisualTreeAsset Vector3Field => this.vector3Field;

    [SerializeField]
    private readonly VisualTreeAsset dropdownMenu;
    public VisualTreeAsset DropdownMenu => this.dropdownMenu;

    [SerializeField]
    private VisualTreeAsset dropdownMenuNoLabel;
    public VisualTreeAsset DropdownMenuNoLabel => this.dropdownMenuNoLabel;

    [SerializeField]
    private VisualTreeAsset dropdownMenuToolBoxMaker;
    public VisualTreeAsset DropdownMenuToolBoxMaker => this.dropdownMenuToolBoxMaker;

    [SerializeField]
    private VisualTreeAsset mathComparatorField;
    public VisualTreeAsset MathComparatorField => this.mathComparatorField;

    private void Awake()
    {
        if (Singleton == null)
            Singleton = this;
    }
}
