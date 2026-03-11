using Dreamtime.inputs;
using System;

namespace Intraverse.Front.Sketcher.Windows
{
    public interface IWindow
    {
        bool IsOpen { get; }

        bool IsFocused { get; }

        void CheckShortcuts(IInputManager inputManager);

        /// <summary>
        /// Saves all frontend data related to the window.
        /// </summary>
        /// <returns></returns>
        AbstractWindowSave Save();

        void Load(AbstractWindowSave save);

        void Clear();
    }

    /// <summary>
    /// Stores all window data that must be saved.
    /// </summary>
    [Serializable]
    public abstract class AbstractWindowSave
    {
        public string WindowType { get; set; }
    }
}
