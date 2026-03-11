using System.Collections;

namespace DigitalTwinMaker
{
    public interface ITwinPlayer : IUMI3DManagementService, IProjectSaveManagementService, IFactoryManagementService, ICollaborationAvatarService, IProjectEditionService
    {
        string AppRoot { get; }

        IEnumerator CheckForUnsavedLocalDiffs();
    }
}