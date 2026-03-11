using System.Collections.Generic;

namespace Intraverse.EventModule.Common
{
    public interface IEventModuleController
    {
        /// <summary>
        /// Load all <see cref="IntraverseEvent"/> from a save.
        /// </summary>
        /// <param name="data"></param>
        void Load(string data);

        /// <summary>
        /// Save all <see cref="IntraverseEvent"/> to a string.
        /// </summary>
        /// <param name="data"></param>
        string Save();

        /// <summary>
        /// Returns all <see cref="IntraverseEvent"/>.
        /// </summary>
        /// <returns></returns>
        IEnumerable<IntraverseEvent> GetEvents();

        /// <summary>
        /// Returns all <see cref="IntraverseEvent"/> of a specific subtype.
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        IEnumerable<T> GetEventsOfType<T>() where T : IntraverseEvent;
    }
}
