using DigitalTwinMaker;
using dtm.process.variable;
using System;

namespace dtm.process
{
    public class ProcessVariableCreateDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        private readonly ProcessVariableInformation variableInformation;
        private readonly bool isCreation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="scoreInformation"></param>
        /// <param name="isCreation">if true, action was created for a process score creation, otherwise for a a process score delete.</param>
        public ProcessVariableCreateDeleteUndoRedoAction(ProcessVariableInformation variableInformation, bool isCreation)
        {
            this.variableInformation = variableInformation;
            this.isCreation = isCreation;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Redo()
        {
            if (!isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        /// <summary>
        /// <inheritdoc/>
        /// </summary>
        public override void Undo()
        {
            if (isCreation)
                Delete();
            else
                Create();

            UndoRedoManager.CanUndoOrRedo = true;
        }

        private void Delete()
        {
            ProcessVariablesManager.DeleteProcessVariable(System.Convert.ToUInt64(variableInformation.id));
        }

        private void Create()
        {
            try
            {
                var variableType = Type.GetType(variableInformation.variableType);

                if (variableType != null)
                {
                    var variable = Activator.CreateInstance(variableType, variableInformation) as IAbstractProcessVariable;
                    UndoRedoManager.AddUndo(new ProcessVariableCreateDeleteUndoRedoAction(variable.GetInformation(), true));
                }
            }
            catch (Exception)
            {
                DigitalTwinMaker.Console.LogError("Impossible to create a Process variable of type " + variableInformation.variableType, LOG_SEVERITY.High);
            }
        }
    }
}

