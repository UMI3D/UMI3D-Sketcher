using DigitalTwinMaker.Scene;
using Gfi.Utils.Json;
using System.Collections.Generic;

namespace DigitalTwinMaker
{
    public class LayerDeleteUndoRedoAction : AbstractUndoRedoAction
    {
        #region Fields

        private readonly int id;
        private readonly string name;
        private readonly List<int> componentId = new();
        private readonly List<JSONObject> componentSaves = new();

        #endregion

        #region Constructor

        public LayerDeleteUndoRedoAction(Layer layer)
        {
            this.id = layer.id;
            this.name = layer.name;

            foreach (AbstractAsset asset in layer.assets)
            {
                foreach (AbstractComponent component in asset.Components)
                {
                    if (component is ComponentCustomLayers)
                    {
                        this.componentId.Add(component.id);
                        this.componentSaves.Add(Gfi.Utils.Json.JsonUtility.PreSerialize(component.GetInformation()));

                        break;
                    }
                }
            }
        }

        #endregion

        #region Undo/Redo

        public override void Undo()
        {
            var layer = new Layer(this.name, this.id);

            if (layer.id != this.id)
            {
                Console.Log("While undoing a Delete Layer, the id <b>" + this.id + "</b> was already taken. Layer Components won't find it.", LOG_SEVERITY.High);
            }

            AbstractComponent component;
            AbstractComponentMessage message;

            for (int i = this.componentId.Count - 1; i >= 0; i--)
            {
                component = TwinPlayer.Instance.GetComponent(this.componentId[i]);

                if (component == null)
                {
                    Console.Log("Couldn't find Component of id <b>" + this.componentId[i] + "</b>. Passing its Delete Layer undo.", LOG_SEVERITY.Low);

                    continue;
                }

                message = Gfi.Utils.Json.JsonUtility.Deserialize(this.componentSaves[i]) as AbstractComponentMessage;

                if (message == null)
                {
                    Console.Log("Couldn't Deserialize Component Message while undoing a Remove Layer action for the Component <b>" + component.GetType() + "</b> on asset <b>" + (component.GetCollection() as AbstractAsset).Label + "</b>. Passing this Component. Message : \n<i>" + this.componentSaves[i].ToString() + "</i>", LOG_SEVERITY.Low);

                    continue;
                }

                component.ReceiveMessage(message);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        public override void Redo()
        {
            Layer layer = TwinPlayer.Instance.GetLayer(this.id);

            if (layer == null)
            {
                Console.Log("Couldn't find the Layer of id <b>" + this.id + "</b> to redo its Delete. Passing to the next redo.", LOG_SEVERITY.Low);
            }
            else
            {
                PlayAPI.RemoveLayer(layer);
            }

            UndoRedoManager.CanUndoOrRedo = true;
        }

        #endregion
    }
}