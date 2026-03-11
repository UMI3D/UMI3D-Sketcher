using System.Collections.Generic;
using umi3d.edk;

/// <summary>
/// Describe an entity which can display helpers to guid users.
/// </summary>
public interface IInteractionWithHelper
{
    /// <summary>
    /// Returns umi3D operations to display a user helper for this process operation. 
    /// </summary>
    /// <returns></returns>
    public abstract List<Operation> DisplayHelper();

    /// <summary>
    /// Returns umi3d operations to hide a user helper displayed by <see cref="DisplayHelper"/>.
    /// </summary>
    /// <returns></returns>
    public abstract List<Operation> HideHelper();
}
