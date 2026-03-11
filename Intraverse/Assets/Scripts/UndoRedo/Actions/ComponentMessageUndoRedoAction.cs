using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentMessageUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> componentId = new List<int>();
        private List<JSONObject> componentSaves = new List<JSONObject>();

        #endregion

        #region Constructor

        public ComponentMessageUndoRedoAction()
        {

        }

        public ComponentMessageUndoRedoAction(AbstractComponent component)
        {
            Add(component);
        }

        #endregion

        #region Functions

        public void Add(AbstractComponent component)
        {
            componentId.Add(component.id);
            componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));
        }

        public bool HasSomethingToUndoRedo()
        {
            return componentId.Count > 0;
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            Do("undo");
        }

        public override void Redo()
        {
            Do("redo");
        }

        public void Do(string undoOrRedo)
        {
            AbstractComponent component;
            var saves = new List<JSONObject>();

            for (int i = componentId.Count - 1; i >= 0; i--)
            {
                component = TwinPlayer.Instance.GetComponent(componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + componentId[i] + "</b>. Passing its message " + undoOrRedo + ".", LOG_SEVERITY.Low);

                    saves.Add(componentSaves[i]);

                    continue;
                }

                var message = Gfi.Utils.Json.JsonUtility.Deserialize(componentSaves[i]) as AbstractComponentMessage;

                if (message == null)
                {
                    Console.Log("Couldn't Deserialize component message while " + undoOrRedo + "ing a Component message action for the component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    saves.Add(componentSaves[i]);

                    continue;
                }

                saves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));

                component.ReceiveMessage(message);
            }

            componentSaves = saves;

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}