using System.Collections.Generic;

namespace DigitalTwinMaker.Scene
{
    public class View
    {
        public string name;
        public int id;

        public List<Layer> layers = new List<Layer>();

        public ViewNode root = null;

        public View(string name, int id = -1)
        {
            if (TwinPlayer.Instance.GetView(name) != null)
            {
                int i = 1;

                while (TwinPlayer.Instance.GetView(name + " (" + i + ")") != null)
                    i++;

                this.name = name + " (" + i + ")";
            }
            else
            {
                this.name = name;
            }

            if (id != -1)
                this.id = TwinPlayer.IdGenerator(id);
            else
                this.id = TwinPlayer.IdGenerator();

            TwinPlayer.Instance.AddView(this);

            PlayAPI.OnViewAdded(this);
        }

        public void Rename(string newName)
        {
            if (TwinPlayer.Instance.OnViewRename(this, name, newName))
            {
                name = newName;

                UpdatePlayAPI();
            }
            else
            {
                Console.Log($"A View with the name <b>{newName}</b> already exists.", LOG_SEVERITY.Low);
            }
        }

        public void Add(Layer layer)
        {
            layers.Add(layer);

            UpdatePlayAPI();
        }

        public void Remove(Layer layer)
        {
            layers.Remove(layer);

            UpdatePlayAPI();
        }

        public void SetRoot(ViewNode node)
        {
            root = node;

            UpdatePlayAPI();
        }

        public void GetDeleted()
        {
            TwinPlayer.Instance.RemoveView(this);

            if (root != null)
                root.GetDeleted();

            PlayAPI.OnViewRemoved(this);
        }

        public void UpdatePlayAPI()
        {
            PlayAPI.OnViewModified(this);
        }
    }
}