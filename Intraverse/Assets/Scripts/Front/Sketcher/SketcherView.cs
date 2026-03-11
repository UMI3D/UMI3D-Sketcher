using DigitalTwinMaker.UI;
using Intraverse.Common.Logging;
using Intraverse.EventModule.Common;
using Intraverse.Front.Sketcher.Windows;
using Microsoft.Extensions.DependencyInjection;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Intraverse.Front.Sketcher
{
    public class SketcherView : MonoBehaviour, IDisposable
    {
        #region Fields

        [SerializeField]
        private UIDocument document;

        [SerializeField]
        private UIManager uiManager;

        [SerializeField]
        private GraphWindowData graphWindowsData = new();

        private IGenericLogger logger;

        private ServiceProvider serviceProvider;

        private IWindowManager windowManager;

        #endregion

        #region Methods

        /// <summary>
        /// Only to check fields. Use <see cref="Init(IGenericLogger)"/> instead.
        /// </summary>
        private void Awake()
        {
            Debug.Assert(this.document != null, "Document must not be null");
        }

        internal void Init(IGenericLogger logger)
        {
            ServiceCollection services = SetupServices(logger);
            this.serviceProvider = services.BuildServiceProvider();

            this.windowManager = this.serviceProvider.GetRequiredService<IWindowManager>();
            this.uiManager.Init(logger, this.windowManager, this.serviceProvider);
        }

        public void Dispose()
        {
            this.serviceProvider?.Dispose();
            this.windowManager.Clear();
        }

        private ServiceCollection SetupServices(IGenericLogger logger)
        {
            ServiceCollection services = new();

            services.AddSingleton(logger);
            services.AddSingleton(this.document);
            services.AddSingleton<IWindowManager, WindowManager>();
            Debug.Assert(EventModuleController.Controller != null);
            services.AddSingleton<IEventController>(EventModuleController.Controller);
            services.AddSingleton(this.graphWindowsData);

            return services;
        }

        #endregion

        [Serializable]
        public class GraphWindowData
        {
            public VisualTreeAsset template;

            [Header("Grid color")]
            public Color lineColor;

            public Color caseColor;
        }
    }
}
