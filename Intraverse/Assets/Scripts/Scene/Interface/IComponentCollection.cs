using System.Collections.Generic;
using umi3d.edk;
using umi3d.edk.interaction;
using UnityEngine;

namespace DigitalTwinMaker.Scene
{

    /// <summary>
    /// Base Interface for Component Collection.
    /// </summary>
    public interface IComponentCollection
    {
        IEnumerable<AbstractComponent> Components { get; }
        bool AddComponent(AbstractComponent component);
        bool RemoveComponent(AbstractComponent component);
        List<Operation> AddTransformDelta(AbstractComponent component, Vector3 position, Vector3 rotation, Vector3 scale);
        Operation AddPositionDelta(AbstractComponent component, Vector3 position, bool forceNotNullOperation = false);
        Operation AddRotationDelta(AbstractComponent component, Vector3 rotation, bool forceNotNullOperation = false);
        Operation AddScaleDelta(AbstractComponent component, Vector3 scale, bool forceNotNullOperation = false);
        UMI3DInteractable DeclareInteraction(object owner, bool haveInteraction, out Operation operation);

        void DeclareTrackHoverPosition(AbstractComponent component, bool trackHoverPosition, out List<Operation> operation);
    }
}