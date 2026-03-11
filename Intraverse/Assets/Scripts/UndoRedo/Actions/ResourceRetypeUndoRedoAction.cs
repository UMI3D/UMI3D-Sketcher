using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker
{
    public class ResourceRetypeUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly string resourceId;
        private ResourceInformation.RESOURCETYPE nextType;

        #endregion

        #region Constructor

        public ResourceRetypeUndoRedoAction(ResourceInformation resource)
        {
            resourceId = resource.filePath;
            nextType = resource.type;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            if (LocalLibrary.Instance.resources.TryGetValue(resourceId, out ResourceInformation resource))
            {
                ResourceInformation.RESOURCETYPE currentType = resource.type;

                PlayAPI.ChangeType(resource, nextType);

                nextType = currentType;
            }
            else
            {
                Console.Log("Couldn't find the Resource of path <b>" + resourceId + "</b> and of previous type <b>" + nextType.ToString() + "</b> to undo its Type Change. Passing to the next undo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            if (LocalLibrary.Instance.resources.TryGetValue(resourceId, out ResourceInformation resource))
            {
                ResourceInformation.RESOURCETYPE currentType = resource.type;

                PlayAPI.ChangeType(resource, nextType);

                nextType = currentType;
            }
            else
            {
                Console.Log("Couldn't find the Resource of path <b>" + resourceId + "</b> and of previous type <b>" + nextType.ToString() + "</b> to redo its Type Change. Passing to the next redo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}