using DigitalTwinMaker;
using System;

namespace dtm.process
{
    public class ProcessGoalCreateDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly GoalGraphInformation goalInformation;
        private readonly bool isCreation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="goal"></param>
        /// <param name="isCreation">If true, is used for a goal creation, otherwise for a goal delete.</param>
        public ProcessGoalCreateDeleteUndoRedoAction(GoalGraphInformation goal, bool isCreation)
        {
            this.isCreation = isCreation;

            this.goalInformation = goal;
        }

        public override void Undo()
        {
            if (isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            if (!isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Create()
        {
            ProcessEditorModel.Instance.CreateGoal(goalInformation);
        }

        private void Delete()
        {
            ProcessEditorModel.Instance.DeleteGoalGraph(Convert.ToUInt64(goalInformation.id));
        }
    }

}
