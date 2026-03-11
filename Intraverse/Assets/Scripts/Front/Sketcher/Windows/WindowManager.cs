using Dreamtime.inputs;
using Intraverse.Common.Logging;
using Intraverse.GraphEditor.Implementation.View;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Front.Sketcher.Windows
{
    public class WindowManager : IWindowManager
    {
        #region Fields

        private readonly List<IWindow> windows = new();

        public IReadOnlyList<IWindow> Windows => this.windows;

        private readonly IGenericLogger logger;

        #endregion

        public WindowManager(IGenericLogger logger, IServiceProvider serviceProvider)
        {
            this.logger = logger;

            if (UnityEngine.Application.isPlaying)
                CreateWindows(serviceProvider);
        }

        private void CreateWindows(IServiceProvider serviceProvider)
        {
            (this as IWindowManager).RegisterWindow(ActivatorUtilities.CreateInstance<IntraverseGraphWindow>(serviceProvider));

        }

        #region IWindowManager

        /// <inheritdoc/>
        void IWindowManager.RegisterWindow(IWindow window) => this.windows.Add(window);

        /// <inheritdoc/>
        void IWindowManager.UnregisterWindow(IWindow window) => this.windows.Remove(window);

        /// <inheritdoc/>
        void IWindowManager.CheckShortcuts(IInputManager inputManager)
        {
            foreach (IWindow window in this.windows)
            {

                if (!window.IsOpen || !window.IsFocused)
                    continue;

                window.CheckShortcuts(inputManager);
            }
        }

        /// <inheritdoc/>
        public T GetWindowSingletonOfType<T>() where T : IWindow
        {
            IEnumerable<IWindow> instances = this.windows.Where(w => w is T);

            int count = instances.Count();

            if (count > 1)
                throw new NotWindowSingleton(typeof(T));
            else if (instances.FirstOrDefault() is T w)
                return w;
            else
                return default;
        }

        /// <inheritdoc/>
        IEnumerable<AbstractWindowSave> IWindowManager.SaveWindows()
        {
            List<AbstractWindowSave> saves = new();

            foreach (IWindow window in this.windows)
            {
                AbstractWindowSave save = window?.Save();

                if (save == null)
                    continue;

                save.WindowType = GetWindowType(window);
                saves.Add(save);
            }

            return saves;
        }

        /// <inheritdoc/>
        void IWindowManager.LoadWindowSaves(IEnumerable<AbstractWindowSave> saves)
        {
            if (saves == null)
                return;

            List<AbstractWindowSave> savesSet = new(saves);

            foreach (IWindow window in this.windows)
            {
                try
                {
                    AbstractWindowSave save = savesSet.Find(s => s?.WindowType == GetWindowType(window));

                    if (save == null)
                        continue;

                    window.Load(save);
                    savesSet.Remove(save);
                }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogException(ex);
                }
            }
        }

        public static string GetWindowType(IWindow window) => window?.GetType().Name ?? string.Empty;

        /// <inheritdoc/>
        void IWindowManager.Clear()
        {
            foreach (IWindow window in this.windows)
            {
                window.Clear();
            }

            this.windows.Clear();
        }

        #endregion
    }
}