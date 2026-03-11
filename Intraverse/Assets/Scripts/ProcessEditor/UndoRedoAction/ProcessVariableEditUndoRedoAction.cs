using DigitalTwinMaker;
using dtm.process.variable;

namespace dtm.process
{
    public class ProcessVariableEditUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly IAbstractProcessVariable variable;
        private readonly ProcessVariableInformation previousInformation;
        private ProcessVariableInformation newInformation;

        public ProcessVariableEditUndoRedoAction(IAbstractProcessVariable variable)
        {
            previousInformation = variable.GetInformation();
            this.variable = variable;
        }

        public override void Redo()
        {
            variable.SetDataFromInformation(newInformation);
            PlayAPI.onProcessVariableModified.Invoke(variable.GetInformation());

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Undo()
        {
            newInformation = variable.GetInformation();

            variable.SetDataFromInformation(previousInformation);
            PlayAPI.onProcessVariableModified.Invoke(variable.GetInformation());

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }
}
