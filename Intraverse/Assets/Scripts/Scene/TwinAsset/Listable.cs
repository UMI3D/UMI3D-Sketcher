using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public abstract class Listable : MonoBehaviour
    {
        protected Listable parent = null;
        protected List<Listable> childs = new();

        public IEnumerator<Listable> GetEnumerator()
        {
            return this.childs.GetEnumerator();
        }

        public ICollection<Listable> GetChilds()
        {
            return this.childs;
        }

        public ICollection<Listable> GetChildsRecursive()
        {
            var childsRecursive = new List<Listable>(this.childs);
            foreach (Listable listable in this.childs)
                childsRecursive.AddRange(listable.GetChildsRecursive());

            return childsRecursive;
        }

        public virtual bool Add(Listable element, int position = -1)
        {
            if (element.parent != null)
                element.parent.Remove(element, false);

            if (position == -1)
                this.childs.Add(element);
            else
                this.childs.Insert(position, element);

            element.SetParent(this, position);

            return true;
        }

        public virtual bool Remove(Listable element, bool updateAPI = true)
        {
            element.SetParent(null, -1, false);

            return this.childs.Remove(element);
        }

        protected virtual bool SetParent(Listable element, int position = -1, bool updateAPI = true)
        {
            this.parent = element;

            this.transform.SetParent((element == null) ? TwinPlayer.Instance.root : element.transform);

            if (position != -1)
                this.transform.SetSiblingIndex(position);

            return true;
        }

        public virtual Listable GetParent()
        {
            return this.parent;
        }

        public virtual int GetChildPosition(Listable element)
        {
            return this.childs.IndexOf(element);
        }

        public virtual int GetPositionAsChild()
        {
            if (this.parent != null)
                return this.parent.GetChildPosition(this);
            else
                return this.transform.GetSiblingIndex();
        }

        public virtual void SetChildPosition(Listable element, int i)
        {
            if (this.childs.Contains(element))
            {
                this.childs.Remove(element);
                element.transform.SetAsLastSibling();
                if (i >= this.childs.Count)
                    this.childs.Add(element);
                else
                {
                    this.childs.Insert(i, element);
                    element.transform.SetSiblingIndex(i);
                }
            }
        }

        public virtual void SetPositionAsChild(int i)
        {
            if (this.parent != null)
                this.parent.SetChildPosition(this, i);
            else
            {
                this.transform.SetAsLastSibling();
                if (i < this.transform.GetSiblingIndex())
                    this.transform.SetSiblingIndex(i);
            }
        }
    }
}