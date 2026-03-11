using System.Collections.Generic;

/// <summary>
/// Description of a dropdown input that is not an enum
/// </summary>
public class DropdownType
{
    /// <summary>
    /// Index of the current choice. 
    /// -1 by default.
    /// </summary>
    public int Index { get; set; } = -1;

    /// <summary>
    /// Choices to be displayed in the dropdown.
    /// element can be identical but that might cause issues.
    /// </summary>
    public List<string> Choices { get; set; } = new();
}
