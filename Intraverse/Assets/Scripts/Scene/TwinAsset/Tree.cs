using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{
    public abstract class Tree : Listable, IComponentCollection
    {
        protected List<AbstractComponent> components = new List<AbstractComponent>();

        public IEnumerable<AbstractComponent> Components => components;

        public virtual bool AddComponent(AbstractComponent component)
        {
            components.Add(component);
            component.Init();
            component.Setup(this);
            component.Enabled = true;

            return true;
        }

        public abstract List<Operation> AddTransformDelta(AbstractComponent component, Vector3 position, Vector3 rotation, Vector3 scale);
        public abstract Operation AddPositionDelta(AbstractComponent component, Vector3 position, bool forceNotNullOperation = false);
        public abstract Operation AddRotationDelta(AbstractComponent component, Vector3 rotation, bool forceNotNullOperation = false);
        public abstract Operation AddScaleDelta(AbstractComponent component, Vector3 scale, bool forceNotNullOperation = false);

        public abstract UMI3DInteractable DeclareInteraction(object owner, bool haveInteraction, out Operation operation);
        public UMI3DInteractable DeclareInteraction(AbstractComponent component, bool haveInteraction, out Operation operation)
            => DeclareInteraction((object) component, haveInteraction, out operation);
        public abstract void DeclareTrackHoverPosition(AbstractComponent component, bool trackHoverPosition, out List<Operation> operation);

        public virtual bool RemoveComponent(AbstractComponent component)
        {
            if (components.Remove(component))
            {
                return true;
            }
            return false;
        }

    }
}