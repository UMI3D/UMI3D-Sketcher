using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace Dreamtime.inputs
{
    public class InputManager : inetum.unityUtils.SingleBehaviour<InputManager>, IInputManager
    {

        private const string FR_FR_KEYBOARDLAYOUT = "0000040C";
        private const string FR_BE_KEYBOARDLAYOUT = "0000080C";

        [DllImport("user32.dll")]
        private static extern long GetKeyboardLayoutName(StringBuilder pwszKLID);

        #region Fields

        /// <summary>
        /// Current keyboard configuration used to detect input.
        /// </summary>
        [SerializeField]
        private InputLayout currentLayout;

        /// <summary>
        /// List all pre configured keyboard configuration available.
        /// </summary>
        [SerializeField]
        private List<KeyboardLayout> availableLayouts;

        #endregion

        #region Methods

        public void Start()
        {
            SetUpKeyboardConfiguration();
        }

        /// <summary>
        /// Sets up the inputs according to the user's keyboard layout.
        /// For now, if the keyboard is a 'fr-FR', go for an azerty configuration otherwise a qwerty config.
        /// </summary>
        private void SetUpKeyboardConfiguration()
        {
            var name = new StringBuilder(9);

            GetKeyboardLayoutName(name);

            string str = name.ToString();

            if (str == FR_FR_KEYBOARDLAYOUT || str == FR_BE_KEYBOARDLAYOUT)
            {
                SetKeyboardLayout(KeyboardLayoutType.Azerty);
            }
            else
            {
                SetKeyboardLayout(KeyboardLayoutType.Qwerty);
            }
        }

        /// <summary>
        /// Modifies the configuration of the keyboard if there is a layout available for <paramref name="type"/>.
        /// </summary>
        /// <param name="type"></param>
        public void SetKeyboardLayout(KeyboardLayoutType type)
        {
            KeyboardLayout keyboardLayout = this.availableLayouts.Find(l => l.type == type);

            if (keyboardLayout != null)
                this.currentLayout = keyboardLayout.layout;
        }

        #region Inputs

        #region Basics

        public bool GetEscapeDown()
        {
            return this.currentLayout.escape.GetActionDown();
        }

        public bool GetEscapeUp()
        {
            return this.currentLayout.escape.GetActionUp();
        }

        public bool GetEscape()
        {
            return this.currentLayout.escape.GetAction();
        }

        public bool GetControlDown()
        {
            return this.currentLayout.controls.GetActionDown();
        }

        public bool GetControlUp()
        {
            return this.currentLayout.controls.GetActionUp();
        }

        public bool GetControl()
        {
            return this.currentLayout.controls.GetAction();
        }

        public bool GetShiftDown()
        {
            return this.currentLayout.shifts.GetActionDown();
        }

        public bool GetShiftUp()
        {
            return this.currentLayout.shifts.GetActionUp();
        }

        public bool GetShift()
        {
            return this.currentLayout.shifts.GetAction();
        }

        public bool GetAltDown()
        {
            return this.currentLayout.alts.GetActionDown();
        }

        public bool GetAltUp()
        {
            return this.currentLayout.alts.GetActionDown();
        }

        public bool GetAlt()
        {
            return this.currentLayout.alts.GetAction();
        }

        public bool GetEnterDown()
        {
            return this.currentLayout.enters.GetActionDown();
        }

        public bool GetEnterUp()
        {
            return this.currentLayout.enters.GetActionDown();
        }

        public bool GetEnter()
        {
            return this.currentLayout.enters.GetAction();
        }

        #endregion

        #region Navigation

        public int GetTravellingForwardBackwardAxis()
        {
            int res = 0;

            if (this.currentLayout.travellingForward.GetAction())
                res += 1;
            if (this.currentLayout.travellingBack.GetAction())
                res -= 1;

            return res;
        }

        public int GetTravellingRightLeftAxis()
        {
            int res = 0;

            if (this.currentLayout.travellingRight.GetAction())
                res += 1;
            if (this.currentLayout.travellingLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetTravellingUpDownAxis()
        {
            int res = 0;

            if (this.currentLayout.travellingUp.GetAction())
                res += 1;
            if (this.currentLayout.travellingDown.GetAction())
                res -= 1;

            return res;
        }

        public int GetOrbitalTravellingRightLeftAxis()
        {
            int res = 0;

            if (this.currentLayout.travellingOrbitalRight.GetAction())
                res += 1;
            if (this.currentLayout.travellingOrbitalLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetOrbitalTravellingUpDownAxis()
        {
            int res = 0;

            if (this.currentLayout.travellingOrbitalUp.GetAction())
                res += 1;
            if (this.currentLayout.travellingOrbitalDown.GetAction())
                res -= 1;

            return res;
        }

        public int GetPanoramicTravellingRightLeftAxis()
        {
            int res = 0;

            if (this.currentLayout.panoramicRight.GetAction())
                res += 1;
            if (this.currentLayout.panoramicLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetPanoramicTravellingUpDownAxis()
        {
            int res = 0;

            if (this.currentLayout.panoramicUp.GetAction())
                res += 1;
            if (this.currentLayout.panoramicDown.GetAction())
                res -= 1;

            return res;
        }

        #endregion

        #region Tools

        public bool GetTransformInputDown()
        {
            return this.currentLayout.transformTool.GetActionDown();
        }

        public bool GetCursorToolInputDown()
        {
            return this.currentLayout.cursorTool.GetActionDown();
        }

        public bool GetIsolateInputDown()
        {
            return this.currentLayout.isolate.GetActionDown();
        }

        public bool GetNothingInput()
        {
            return this.currentLayout.nothing.GetAction();
        }

        public bool GetImportLocalResourcesInputDown()
        {
            return this.currentLayout.importLocalResources.GetActionDown();
        }

        public bool GetUndoInputDown()
        {
            return this.currentLayout.undo.GetActionDown();
        }

        public bool GetRedoInputDown()
        {
            return this.currentLayout.redo.GetActionDown();
        }

        public bool GetSelectAllInputDown()
        {
            return this.currentLayout.selectAll.GetActionDown();
        }

        public bool GetStartStopServerInputDown()
        {
            return this.currentLayout.startStopServer.GetActionUp();
        }

        public bool GetSearchInputDown()
        {
            return this.currentLayout.search.GetActionUp();
        }

        public bool GetCloseProjectInputDown()
        {
            return this.currentLayout.closeProject.GetActionUp();
        }

        public bool GetRenameInputDown()
        {
            return this.currentLayout.rename.GetActionUp();
        }

        public bool GetFocusInputDown()
        {
            return this.currentLayout.focus.GetActionUp();
        }

        public bool GetHideInputDown()
        {
            return this.currentLayout.hide.GetActionUp();
        }

        public bool GetDeleteInputDown()
        {
            return this.currentLayout.delete.GetActionUp();
        }

        #endregion

        #region Save

        public bool GetSaveInputDown()
        {
            return this.currentLayout.save.GetActionUp();
        }

        public bool GetSaveAsInputDown()
        {
            return this.currentLayout.saveAs.GetActionUp();
        }

        public bool GetSaveLocalInputDown()
        {
            return this.currentLayout.saveLocal.GetActionUp();
        }

        public bool GetExportToFactoryInputDown()
        {
            return this.currentLayout.exportToFactory.GetActionUp();
        }

        #endregion

        #region Copy Paste

        public bool GetCopyInputDown()
        {
            return this.currentLayout.copy.GetActionDown();
        }
        public bool GetPasteInputDown()
        {
            return this.currentLayout.paste.GetActionDown();
        }

        public bool GetCutInputDown()
        {
            return this.currentLayout.copy.GetActionDown();
        }

        public bool GetDuplicateInputDown()
        {
            return this.currentLayout.duplicate.GetActionDown();
        }

        #endregion

        #region Graph
        public bool GetExtractSubGraphInputDown()
        {
            return this.currentLayout.extractSubGraph.GetActionDown();
        }
        #endregion

        #endregion

        #endregion
    }

    [System.Serializable]
    public class KeyboardLayout
    {
        public KeyboardLayoutType type;

        public InputLayout layout;
    }

    public enum KeyboardLayoutType { Azerty, Qwerty, Custom }
}