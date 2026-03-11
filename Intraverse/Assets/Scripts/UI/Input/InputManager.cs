using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace Dreamtime.inputs
{
    public class InputManager : inetum.unityUtils.SingleBehaviour<InputManager>
    {

        public static readonly string FR_Fr_KeyboardLayout = "0000040C";
        public static readonly string FR_Be_KeyboardLayout = "0000080C";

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

            if (str == FR_Fr_KeyboardLayout || str == FR_Be_KeyboardLayout)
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
            KeyboardLayout keyboardLayout = availableLayouts.Find(l => l.type == type);

            if (keyboardLayout != null)
                currentLayout = keyboardLayout.layout;
        }

        #region Inputs

        #region Basics

        public bool GetEscapeDown()
        {
            return currentLayout.escape.GetActionDown();
        }

        public bool GetEscapeUp()
        {
            return currentLayout.escape.GetActionUp();
        }

        public bool GetEscape()
        {
            return currentLayout.escape.GetAction();
        }

        public bool GetControlDown()
        {
            return currentLayout.controls.GetActionDown();
        }

        public bool GetControlUp()
        {
            return currentLayout.controls.GetActionUp();
        }

        public bool GetControl()
        {
            return currentLayout.controls.GetAction();
        }

        public bool GetShiftDown()
        {
            return currentLayout.shifts.GetActionDown();
        }

        public bool GetShiftUp()
        {
            return currentLayout.shifts.GetActionUp();
        }

        public bool GetShift()
        {
            return currentLayout.shifts.GetAction();
        }

        public bool GetAltDown()
        {
            return currentLayout.alts.GetActionDown();
        }

        public bool GetAltUp()
        {
            return currentLayout.alts.GetActionDown();
        }

        public bool GetAlt()
        {
            return currentLayout.alts.GetAction();
        }

        public bool GetEnterDown()
        {
            return currentLayout.enters.GetActionDown();
        }

        public bool GetEnterUp()
        {
            return currentLayout.enters.GetActionDown();
        }

        public bool GetEnter()
        {
            return currentLayout.enters.GetAction();
        }

        #endregion

        #region Navigation

        public int GetTravellingForwardBackwardAxis()
        {
            int res = 0;

            if (currentLayout.travellingForward.GetAction())
                res += 1;
            if (currentLayout.travellingBack.GetAction())
                res -= 1;

            return res;
        }

        public int GetTravellingRightLeftAxis()
        {
            int res = 0;

            if (currentLayout.travellingRight.GetAction())
                res += 1;
            if (currentLayout.travellingLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetTravellingUpDownAxis()
        {
            int res = 0;

            if (currentLayout.travellingUp.GetAction())
                res += 1;
            if (currentLayout.travellingDown.GetAction())
                res -= 1;

            return res;
        }


        public int GetOrbitalTravellingRightLeftAxis()
        {
            int res = 0;

            if (currentLayout.travellingOrbitalRight.GetAction())
                res += 1;
            if (currentLayout.travellingOrbitalLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetOrbitalTravellingUpDownAxis()
        {
            int res = 0;

            if (currentLayout.travellingOrbitalUp.GetAction())
                res += 1;
            if (currentLayout.travellingOrbitalDown.GetAction())
                res -= 1;

            return res;
        }

        public int GetPanoramicTravellingRightLeftAxis()
        {
            int res = 0;

            if (currentLayout.panoramicRight.GetAction())
                res += 1;
            if (currentLayout.panoramicLeft.GetAction())
                res -= 1;

            return res;
        }

        public int GetPanoramicTravellingUpDownAxis()
        {
            int res = 0;

            if (currentLayout.panoramicUp.GetAction())
                res += 1;
            if (currentLayout.panoramicDown.GetAction())
                res -= 1;

            return res;
        }

        #endregion

        #region Tools

        public bool GetTransformInputDown()
        {
            return currentLayout.transformTool.GetActionDown();
        }

        public bool GetCursorToolInputDown()
        {
            return currentLayout.cursorTool.GetActionDown();
        }

        public bool GetIsolateInputDown()
        {
            return currentLayout.isolate.GetActionDown();
        }

        public bool GetNothingInput()
        {
            return currentLayout.nothing.GetAction();
        }

        public bool GetImportLocalResourcesInputDown()
        {
            return currentLayout.importLocalResources.GetActionDown();
        }

        public bool GetUndoInputDown()
        {
            return currentLayout.undo.GetActionDown();
        }

        public bool GetRedoInputDown()
        {
            return currentLayout.redo.GetActionDown();
        }

        public bool GetSelectAllInputDown()
        {
            return currentLayout.selectAll.GetActionDown();
        }

        public bool GetStartStopServerInputDown()
        {
            return currentLayout.startStopServer.GetActionUp();
        }

        public bool GetSearchInputDown()
        {
            return currentLayout.search.GetActionUp();
        }

        public bool GetCloseProjectInputDown()
        {
            return currentLayout.closeProject.GetActionUp();
        }

        public bool GetRenameInputDown()
        {
            return currentLayout.rename.GetActionUp();
        }

        public bool GetFocusInputDown()
        {
            return currentLayout.focus.GetActionUp();
        }

        public bool GetHideInputDown()
        {
            return currentLayout.hide.GetActionUp();
        }

        public bool GetDeleteInputDown()
        {
            return currentLayout.delete.GetActionUp();
        }

        #endregion

        #region Save

        public bool GetSaveInputDown()
        {
            return currentLayout.save.GetActionUp();
        }

        public bool GetSaveAsInputDown()
        {
            return currentLayout.saveAs.GetActionUp();
        }

        public bool GetSaveLocalInputDown()
        {
            return currentLayout.saveLocal.GetActionUp();
        }

        public bool GetExportToFactoryInputDown()
        {
            return currentLayout.exportToFactory.GetActionUp();
        }

        #endregion

        #region Copy Paste

        public bool GetCopyInputDown()
        {
            return currentLayout.copy.GetActionDown();
        }
        public bool GetPasteInputDown()
        {
            return currentLayout.paste.GetActionDown();
        }

        public bool GetCutInputDown()
        {
            return currentLayout.copy.GetActionDown();
        }

        public bool GetDuplicateInputDown()
        {
            return currentLayout.duplicate.GetActionDown();
        }

        #endregion

        #region Graph
        public bool GetExtractSubGraphInputDown()
        {
            return currentLayout.extractSubGraph.GetActionDown();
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