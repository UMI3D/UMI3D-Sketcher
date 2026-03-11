using Dreamtime.inputs;
using System.Collections.Generic;

namespace Intraverse.Front.Sketcher.Windows
{
    public interface IWindowManager
    {
        IReadOnlyList<IWindow> Windows { get; }

        void RegisterWindow(IWindow window);

        void UnregisterWindow(IWindow window);

        /// <summary>
        /// Checks if shortcuts are executed for opened and focused windows.
        /// </summary>
        /// <param name="inputManager"></param>
        void CheckShortcuts(IInputManager inputManager);

        /// <summary>
        /// Returns the only window instance of type.
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        T GetWindowSingletonOfType<T>() where T : IWindow;

        /// <summary>
        /// Saves all frontend data related to the window.
        /// </summary>
        /// <returns></returns>
        IEnumerable<AbstractWindowSave> SaveWindows();

        /// <summary>
        /// Loads window frontend data.
        /// </summary>
        /// <param name="saves"></param>
        void LoadWindowSaves(IEnumerable<AbstractWindowSave> saves);

        /// <summary>
        /// Clears and destroys all windows.
        /// </summary>
        void Clear();
    }

    public class NotWindowSingleton : System.Exception
    {
        public NotWindowSingleton(System.Type type) : base($"There are multiple instance windows of type {type}.")
        {
        }
    }
}
