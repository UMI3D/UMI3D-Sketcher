using Dreamtime.inputs;
using Intraverse.Common.Logging;
using Intraverse.Front.Sketcher.Windows;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Intraverse.Tests.Front.Sketcher.Windows
{
    [TestOf(typeof(WindowManager))]
    public class Test_WindowManager
    {
        private Mock<IGenericLogger> logger;
        private Mock<IServiceProvider> serviceProvider;

        [OneTimeSetUp]
        public void OnTimeSetUp()
        {
            this.logger = new();
            this.serviceProvider = new();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
        }

        #region Register/Unregister Window

        [Test]
        public void RegsiterUnRegisterWindow()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);
            Mock<IWindow> window = new();

            // WHEN
            TestDelegate action = () =>
            {
                windowManager.RegisterWindow(window.Object);
                windowManager.UnregisterWindow(window.Object);
            };

            // THEN
            Assert.DoesNotThrow(action);
        }

        [Test]
        public void RegsiterUnRegister_Null()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);
            Mock<IWindow> window = new();

            // WHEN
            TestDelegate action = () =>
            {
                windowManager.RegisterWindow(null);
                windowManager.UnregisterWindow(null);
            };

            // THEN
            Assert.DoesNotThrow(action);
        }

        #endregion

        #region CheckShortcuts

        /// <summary>
        /// GIVEN : a focused and open window
        /// 
        /// WHEN : check shortcuts
        /// 
        /// THEN : window.CheckShortcuts is called
        /// </summary>
        [Test]
        public void CheckShortcuts_Window_Open_Focused()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window = new();
            window.Setup(w => w.IsOpen).Returns(true);
            window.Setup(w => w.IsFocused).Returns(true);
            windowManager.RegisterWindow(window.Object);
            Mock<InputManager> inputManager = new();

            // WHEN
            windowManager.CheckShortcuts(inputManager.Object);

            // THEN
            window.Verify(window => window.CheckShortcuts(It.IsAny<IInputManager>()), Times.Once);
        }

        /// <summary>
        /// GIVEN : a not focused and not open window
        /// 
        /// WHEN : check shortcuts
        /// 
        /// THEN : window.CheckShortcuts is no called
        /// </summary>
        [Test]
        public void CheckShortcuts_Window_Not_Open_Not_Focused()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window = new();
            window.Setup(w => w.IsOpen).Returns(false);
            window.Setup(w => w.IsFocused).Returns(false);
            windowManager.RegisterWindow(window.Object);
            Mock<InputManager> inputManager = new();

            // WHEN
            windowManager.CheckShortcuts(inputManager.Object);

            // THEN
            window.Verify(window => window.CheckShortcuts(It.IsAny<IInputManager>()), Times.Never);
        }

        /// <summary>
        /// GIVEN : a not focused and open window
        /// 
        /// WHEN : check shortcuts
        /// 
        /// THEN : window.CheckShortcuts is no called
        /// </summary>
        [Test]
        public void CheckShortcuts_Window_Open_Not_Focused()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window = new();
            window.Setup(w => w.IsOpen).Returns(true);
            window.Setup(w => w.IsFocused).Returns(false);
            windowManager.RegisterWindow(window.Object);
            Mock<InputManager> inputManager = new();

            // WHEN
            windowManager.CheckShortcuts(inputManager.Object);

            // THEN
            window.Verify(window => window.CheckShortcuts(It.IsAny<IInputManager>()), Times.Never);
        }

        /// <summary>
        /// GIVEN : a focused and not open window
        /// 
        /// WHEN : check shortcuts
        /// 
        /// THEN : window.CheckShortcuts is no called
        /// </summary>
        [Test]
        public void CheckShortcuts_Window_Not_Open_Focused()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window = new();
            window.Setup(w => w.IsOpen).Returns(false);
            window.Setup(w => w.IsFocused).Returns(true);
            windowManager.RegisterWindow(window.Object);
            Mock<InputManager> inputManager = new();

            // WHEN
            windowManager.CheckShortcuts(inputManager.Object);

            // THEN
            window.Verify(window => window.CheckShortcuts(It.IsAny<IInputManager>()), Times.Never);
        }

        #endregion

        #region GetWindowSingletonOfType

        private class FooWindow : IWindow
        {
            public bool IsOpen => true;

            public bool IsFocused => true;

            public void CheckShortcuts(IInputManager inputManager) { }

            public AbstractWindowSave Save() { return null; }

            public void Load(AbstractWindowSave save) { }

            public void Clear() => throw new NotImplementedException();
        }

        private class FooWindowSave : AbstractWindowSave { }

        /// <summary>
        /// GIVEN : a window manager with a single window of a given type T
        /// 
        /// WHEN : getting a window of type T
        /// 
        /// THEN : the window is not null and of type T
        /// </summary>
        [Test]
        public void GetWindowSingletonOfType_Valid()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            FooWindow window = new();
            windowManager.RegisterWindow(window);

            // WHEN
            FooWindow result = windowManager.GetWindowSingletonOfType<FooWindow>();

            // THEN
            Assert.IsNotNull(result);
            Assert.AreEqual(typeof(FooWindow), result.GetType());
            Assert.AreEqual(window, result);
        }

        /// <summary>
        /// GIVEN : a window manager with a two window of a given type T
        /// 
        /// WHEN : getting a window of type T
        /// 
        /// THEN : exception throw because the window type is not a singleton
        /// </summary>
        [Test]
        public void GetWindowSingletonOfType_NotSingleton()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            windowManager.RegisterWindow(new FooWindow());
            windowManager.RegisterWindow(new FooWindow());

            // WHEN
            TestDelegate action = () => windowManager.GetWindowSingletonOfType<FooWindow>();

            // THEN
            _ = Assert.Throws<NotWindowSingleton>(action);
        }

        /// <summary>
        /// GIVEN : a window manager without any window
        /// 
        /// WHEN : getting a window of type T
        /// 
        /// THEN : result is null
        /// </summary>
        [Test]
        public void GetWindowSingletonOfType_Null()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            // WHEN
            IWindow window = windowManager.GetWindowSingletonOfType<FooWindow>();

            // THEN
            Assert.IsNull(window);
        }

        #endregion

        #region Save Windows

        /// <summary>
        /// GIVEN : a window manager with n windows
        /// 
        /// WHEN : saves all windows
        /// 
        /// THEN : all windows have been saved individually
        /// </summary>
        [Test]
        public void SaveWindows()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window1 = new();
            window1.Setup(w => w.Save()).Returns(new FooWindowSave());
            Mock<IWindow> window2 = new();
            window2.Setup(w => w.Save()).Returns(new FooWindowSave());
            windowManager.RegisterWindow(window1.Object);
            windowManager.RegisterWindow(window2.Object);

            // WHEN
            IEnumerable<AbstractWindowSave> saves = windowManager.SaveWindows();

            // THEN
            window1.Verify(w => w.Save(), Times.Once());
            window2.Verify(w => w.Save(), Times.Once());
            Assert.AreEqual(2, saves.Count());
            Assert.IsNotNull(saves.ElementAt(0));
            Assert.AreEqual(WindowManager.GetWindowType(window1.Object), saves.ElementAt(0).WindowType);
            Assert.IsNotNull(saves.ElementAt(1));
            Assert.AreEqual(WindowManager.GetWindowType(window2.Object), saves.ElementAt(1).WindowType);
        }

        /// <summary>
        /// GIVEN : a window manager with with one window returning a null save
        /// 
        /// WHEN : saves all windows
        /// 
        /// THEN : the manager doesn't throw any exceptions
        /// </summary>
        [Test]
        public void SaveWindows_Null()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window = new();
            window.Setup(w => w.Save()).Returns(null as AbstractWindowSave);
            windowManager.RegisterWindow(window.Object);

            // WHEN
            IEnumerable<AbstractWindowSave> saves = windowManager.SaveWindows();

            // THEN
            Assert.AreEqual(0, saves.Count());
        }

        #endregion

        #region LoadWindowSaves

        /// <summary>
        /// GIVEN : a window manager with n windows
        /// 
        /// WHEN : load all window saves
        /// 
        /// THEN : all windows have been loaded individually
        /// </summary>
        [Test]
        public void LoadWindows_ValidSaves()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window1 = new();
            Mock<IWindow> window2 = new();
            windowManager.RegisterWindow(window1.Object);
            windowManager.RegisterWindow(window2.Object);

            string windowType = WindowManager.GetWindowType(window1.Object);

            List<AbstractWindowSave> saves = new()
            {
                new FooWindowSave() { WindowType = windowType },
                new FooWindowSave() { WindowType = windowType },
            };

            // WHEN
            windowManager.LoadWindowSaves(saves);

            // THEN
            window1.Verify(w => w.Load(It.Is<AbstractWindowSave>(s => s.WindowType == windowType)), Times.Once());
            window2.Verify(w => w.Load(It.Is<AbstractWindowSave>(s => s.WindowType == windowType)), Times.Once());
        }

        /// <summary>
        /// GIVEN : a window manager with n windows
        /// 
        /// WHEN : load window saves but no one is compatible with the current windows
        /// 
        /// THEN : no windows have been loaded
        /// </summary>
        [Test]
        public void LoadWindows_NonValidSaves()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            string windowType = typeof(int).Name;
            Mock<IWindow> window1 = new();
            Mock<IWindow> window2 = new();
            windowManager.RegisterWindow(window1.Object);
            windowManager.RegisterWindow(window2.Object);

            List<AbstractWindowSave> saves = new()
            {
                new FooWindowSave() { WindowType = windowType },
                new FooWindowSave() { WindowType = windowType },
            };

            // WHEN
            windowManager.LoadWindowSaves(saves);

            // THEN
            window1.Verify(w => w.Load(It.IsAny<AbstractWindowSave>()), Times.Never());
            window2.Verify(w => w.Load(It.IsAny<AbstractWindowSave>()), Times.Never());
        }

        /// <summary>
        /// GIVEN : a window manager with a window
        /// 
        /// WHEN : load window save with a null save
        /// 
        /// THEN : the window havn't been loaded and no exception is thrown
        /// </summary>
        [Test]
        public void LoadWindows_NullSaves()
        {
            // GIVEN
            IWindowManager windowManager = new WindowManager(this.logger.Object, this.serviceProvider.Object);

            Mock<IWindow> window1 = new();
            windowManager.RegisterWindow(window1.Object);

            List<AbstractWindowSave> saves = new()
            {
                null
            };

            // WHEN
            TestDelegate action = () => windowManager.LoadWindowSaves(saves);
            Assert.DoesNotThrow(action);

            // THEN
            window1.Verify(w => w.Load(It.IsAny<AbstractWindowSave>()), Times.Never());
        }

        #endregion
    }
}
