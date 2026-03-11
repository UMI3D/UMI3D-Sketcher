using DigitalTwinMaker.Connector;

namespace DigitalTwinMaker
{
    public class ResourceRenameUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly string resourceId;
        private string nextName;

        #endregion

        #region Constructor

        public ResourceRenameUndoRedoAction(ResourceInformation resource)
        {
            this.resourceId = resource.filePath;
            this.nextName = resource.name;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            if (LocalLibrary.Instance.resources.TryGetValue(this.resourceId, out ResourceInformation resource))
            {
                string currentName = resource.name;

                PlayAPI.Rename(resource, this.nextName);

                this.nextName = currentName;
            }
            else
            {
                Console.Log("Couldn't find the Resource of path <b>" + this.resourceId + "</b> and previously labeled <b>" + this.nextName + "</b> to undo its Renaming. Passing to the next undo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            if (LocalLibrary.Instance.resources.TryGetValue(this.resourceId, out ResourceInformation resource))
            {
                string currentName = resource.name;

                PlayAPI.Rename(resource, this.nextName);

                this.nextName = currentName;
            }
            else
            {
                Console.Log("Couldn't find the Resource of path <b>" + this.resourceId + "</b> and previously labeled <b>" + this.nextName + "</b> to redo its Renaming. Passing to the next redo.", LOG_SEVERITY.Low);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}