using DigitalTwinMaker.Scene;
using Intraverse.Back.Memory;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class ComponentMessageUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly List<int> componentId = new();
        private List<string> componentSaves = new();
        private JsonSerializerSettings serializerSetting;
        #endregion

        #region Constructor

        public ComponentMessageUndoRedoAction()
        {
            this.serializerSetting = new JsonSerializerSettings()
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ContractResolver = new NewtonsoftSaveSerializer.IgnoreSerializationTypeResolver(),
                TypeNameHandling = TypeNameHandling.All
            };
        }

        public ComponentMessageUndoRedoAction(AbstractComponent component) : this()
        {
            Add(component);
        }

        #endregion

        #region Functions

        public void Add(AbstractComponent component)
        {
            this.componentId.Add(component.id);
            this.componentSaves.Add(Newtonsoft.Json.JsonConvert.SerializeObject(component.GetInformation(), this.serializerSetting));
        }

        public bool HasSomethingToUndoRedo()
        {
            return this.componentId.Count > 0;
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
            var saves = new List<string>();

            for (int i = this.componentId.Count - 1; i >= 0; i--)
            {
                component = TwinPlayer.Instance.GetComponent(this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find component of id <b>" + this.componentId[i] + "</b>. Passing its message " + undoOrRedo + ".", LOG_SEVERITY.Low);

                    saves.Add(this.componentSaves[i]);

                    continue;
                }

                if (Newtonsoft.Json.JsonConvert.DeserializeObject(this.componentSaves[i], this.serializerSetting) is not AbstractComponentMessage message)
                {
                    Console.Log("Couldn't Deserialize component message while " + undoOrRedo + "ing a Component message action for the component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this component. Message : \n<i>" + this.componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    saves.Add(this.componentSaves[i]);

                    continue;
                }

                saves.Add(Newtonsoft.Json.JsonConvert.SerializeObject(component.GetInformation(), this.serializerSetting));

                component.ReceiveMessage(message);
            }

            this.componentSaves = saves;

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}