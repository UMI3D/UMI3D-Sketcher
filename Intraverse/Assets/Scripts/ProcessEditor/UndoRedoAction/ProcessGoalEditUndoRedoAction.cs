using DigitalTwinMaker;

namespace dtm.process
{
    public class ProcessGoalEditUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly GoalGraphModel goal;
        private readonly GoalGraphInformation previousInformation;
        private GoalGraphInformation newInformation;

        public ProcessGoalEditUndoRedoAction(GoalGraphModel goal)
        {
            this.goal = goal;
            this.previousInformation = goal.GetInformation() as GoalGraphInformation;
        }

        public override void Undo()
        {
            newInformation = goal.GetInformation() as GoalGraphInformation;

            goal.Name = previousInformation.graphName;
            PlayAPI.onGoalNameModified.Invoke(goal.GetInformation() as GoalGraphInformation);

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            goal.Name = newInformation.graphName;
            PlayAPI.onGoalNameModified.Invoke(goal.GetInformation() as GoalGraphInformation);

            UndoRedoManager.CanUndoOrRedo = true;
        }
    }

}
