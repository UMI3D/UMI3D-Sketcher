using System.Collections.Generic;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public abstract class Listable : MonoBehaviour
    {
        protected Listable parent = null;
        protected List<Listable> childs = new List<Listable>();

        public IEnumerator<Listable> GetEnumerator()
        {
            return childs.GetEnumerator();
        }

        public ICollection<Listable> GetChilds()
        {
            return childs;
        }

        public ICollection<Listable> GetChildsRecursive()
        {
            var childsRecursive = new List<Listable>(childs);
            foreach (Listable listable in childs)
                childsRecursive.AddRange(listable.GetChildsRecursive());

            return childsRecursive;
        }

        public virtual bool Add(Listable element, int position = -1)
        {
            if (element.parent != null)
                element.parent.Remove(element, false);

            if (position == -1)
                childs.Add(element);
            else
                childs.Insert(position, element);

            element.SetParent(this, position);

            return true;
        }

        public virtual bool Remove(Listable element, bool updateAPI = true)
        {
            element.SetParent(null, -1, false);

            return childs.Remove(element);
        }

        protected virtual bool SetParent(Listable element, int position = -1, bool updateAPI = true)
        {
            parent = element;

            transform.SetParent((element == null) ? TwinPlayer.Instance.root : element.transform);

            if (position != -1)
                transform.SetSiblingIndex(position);

            return true;
        }

        public virtual Listable GetParent()
        {
            return parent;
        }

        public virtual int GetChildPosition(Listable element)
        {
            return childs.IndexOf(element);
        }

        public virtual int GetPositionAsChild()
        {
            if (parent != null)
                return parent.GetChildPosition(this);
            else
                return transform.GetSiblingIndex();
        }

        public virtual void SetChildPosition(Listable element, int i)
        {
            if (childs.Contains(element))
            {
                childs.Remove(element);
                element.transform.SetAsLastSibling();
                if (i >= childs.Count)
                    childs.Add(element);
                else
                {
                    childs.Insert(i, element);
                    element.transform.SetSiblingIndex(i);
                }
            }
        }

        public virtual void SetPositionAsChild(int i)
        {
            if (parent != null)
                parent.SetChildPosition(this, i);
            else
            {
                transform.SetAsLastSibling();
                if (i < transform.GetSiblingIndex())
                    transform.SetSiblingIndex(i);
            }
        }
    }
}