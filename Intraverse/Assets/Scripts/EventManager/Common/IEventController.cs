using System;
using System.Collections.Generic;

namespace Intraverse.EventModule.Common
{
    public interface IEventController
    {
        /// <summary>
        /// Event sent when an event is added, deleted or updated.
        /// </summary>
        event Action OnCollectionChanged;

        /// <summary>
        /// Event sent when an event is added.
        /// </summary>
        event Action<IntraverseEvent> OnEventAdded;

        /// <summary>
        /// Event sent when an event is deleted.
        /// </summary>
        event Action<ulong> OnEventRemoved;

        /// <summary>
        /// Event sent when an event is updated.
        /// </summary>
        event Action<IntraverseEvent> OnEventUpdated;

        #region Retrieve

        /// <summary>
        /// Returns all <see cref="IntraverseEvent"/>.
        /// </summary>
        /// <returns></returns>
        IEnumerable<IntraverseEvent> GetEvents();

        /// <summary>
        /// Returns the <see cref="IntraverseEvent"/> with the given id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        IntraverseEvent GetEvent(ulong id);

        /// <summary>
        /// Returns all <see cref="IntraverseEvent"/> of a specific subtype.
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        IEnumerable<T> GetEventsOfType<T>() where T : IntraverseEvent;

        #endregion

        #region Create

        /// <summary>
        /// Creates a new event
        /// </summary>
        /// <param name="name"></param>
        /// <param name="canBeDeletedByUser"></param>
        /// <param name="canBeModifiedByUser"></param>
        IntraverseEvent CreateEvent(string name, bool canBeDeletedByUser, bool canBeModifiedByUser);

        #endregion

        #region Delete

        /// <summary>
        /// Deletes an event by its id if if <see cref="IntraverseEvent.canBeDeletedByUser"/> is true.
        /// </summary>
        /// <param name="entityId"></param>
        void DeleteEvent(ulong entityId);

        #endregion

        #region Update

        /// <summary>
        /// Modifies the name of an event. Use this method instead of <see cref="IntraverseEvent.Name"/> setter to ensure proper event handling.
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="name"></param>
        void SetEventName(ulong entityId, string name);

        /// <summary>
        /// Modifies the name of an event. Use this method instead of <see cref="IntraverseEvent.Name"/> setter to ensure proper event handling.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="name"></param>
        void SetEventName(IntraverseEvent entity, string name);

        /// <summary>
        /// Sets the awaited values of an event. Use this method instead of directly modifying the <see cref="IntraverseEvent.awaitedValues"/> to ensure proper event handling.
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="awaitedValues"></param>
        void SetEventAwaitedValues(ulong entityId, List<(Type, string)> awaitedValues);

        #endregion
    }
}
