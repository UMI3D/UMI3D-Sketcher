using System.Collections.Generic;
using UnityEngine;

namespace Dreamtime.inputs
{
    [CreateAssetMenu(fileName = "InputLayout", menuName = "DTM Sketcher/Input Layout", order = 1)]
    public class InputLayout : ScriptableObject
    {
        [Header("Basics")]
        [Space]

        public InputShortCutAction escape;

        public BasicInputShortCutAction controls;

        public BasicInputShortCutAction shifts;

        public BasicInputShortCutAction alts;

        public InputShortCutAction enters;

        [Header("Navigation")]
        [Space]

        public InputShortCutAction travellingForward;

        public InputShortCutAction travellingLeft;

        public InputShortCutAction travellingBack;

        public InputShortCutAction travellingRight;

        public InputShortCutAction travellingUp;

        public InputShortCutAction travellingDown;

        public InputShortCutAction travellingOrbitalRight;

        public InputShortCutAction travellingOrbitalLeft;

        public InputShortCutAction travellingOrbitalUp;

        public InputShortCutAction travellingOrbitalDown;

        public InputShortCutAction panoramicLeft;

        public InputShortCutAction panoramicRight;

        public InputShortCutAction panoramicUp;

        public InputShortCutAction panoramicDown;

        [Header("Tools")]
        [Space]

        public InputShortCutAction transformTool;

        public InputShortCutAction cursorTool;

        public InputShortCutAction isolate;

        public InputShortCutAction nothing;

        public InputShortCutAction importLocalResources;

        public InputShortCutAction undo;

        public InputShortCutAction redo;

        public InputShortCutAction selectAll;

        public InputShortCutAction startStopServer;

        public InputShortCutAction search;

        public InputShortCutAction closeProject;

        public InputShortCutAction rename;

        public InputShortCutAction focus;

        public InputShortCutAction hide;

        public InputShortCutAction delete;

        [Header("Save")]
        [Space]

        public InputShortCutAction save;

        public InputShortCutAction saveAs;

        public InputShortCutAction saveLocal;

        public InputShortCutAction exportToFactory;

        [Header("Copy Paste")]
        [Space]

        public InputShortCutAction cut;

        public InputShortCutAction copy;

        public InputShortCutAction paste;

        public InputShortCutAction duplicate;

        [Header("Graph")]
        [Space]

        public InputShortCutAction extractSubGraph;
    }

    /// <summary>
    /// Represents a user action, to be considered done, at least one of its shortcuts must be pressed
    /// </summary>
    [System.Serializable]
    public class InputShortCutAction
    {
        public List<InputShortCut> shortcuts;

        public bool GetActionDown()
        {
            foreach (InputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInputDown())
                    return true;

            return false;
        }

        public bool GetAction()
        {
            foreach (InputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInput())
                    return true;

            return false;
        }

        public bool GetActionUp()
        {
            foreach (InputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInputUp())
                    return true;

            return false;
        }
    }

    /// <summary>
    /// Represents a user action, to be considered done, at least one of its shortcuts must be pressed
    /// </summary>
    [System.Serializable]
    public class BasicInputShortCutAction
    {
        public List<BasicInputShortCut> shortcuts;

        public bool GetActionDown()
        {
            foreach (BasicInputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInputDown())
                    return true;

            return false;
        }

        public bool GetAction()
        {
            foreach (BasicInputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInput())
                    return true;

            return false;
        }

        public bool GetActionUp()
        {
            foreach (BasicInputShortCut shortcut in this.shortcuts)
                if (shortcut.GetInputUp())
                    return true;

            return false;
        }
    }

    /// <summary>
    /// Represents an shortcut for control, shift or alt, to be considered as pressed, all its inputs must be pressed.
    /// </summary>
    [System.Serializable]
    public class BasicInputShortCut
    {
        public List<KeyCode> inputs = new();

        public virtual bool GetInputDown()
        {
            foreach (KeyCode key in this.inputs)
            {
                if (!Input.GetKeyDown(key))
                    return false;
            }

            return true;
        }

        public virtual bool GetInputUp()
        {
            foreach (KeyCode key in this.inputs)
            {
                if (!Input.GetKeyUp(key))
                    return false;
            }

            return true;
        }

        public virtual bool GetInput()
        {
            foreach (KeyCode key in this.inputs)
            {
                if (!Input.GetKey(key))
                    return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Represents an shortcut, to be considered as pressed, all its inputs must be pressed.
    /// </summary>
    [System.Serializable]
    public class InputShortCut : BasicInputShortCut
    {
        public bool control;

        public bool shift;

        public bool alt;

        public override bool GetInputDown()
        {
            if (base.GetInputDown())
                return CheckAltShiftCtrl();

            return false;
        }

        public override bool GetInputUp()
        {
            if (base.GetInputUp())
                return CheckAltShiftCtrl();

            return false;
        }

        public override bool GetInput()
        {
            if (base.GetInput())
                return CheckAltShiftCtrl();

            return false;
        }

        private bool CheckAltShiftCtrl()
        {
            if (this.control == !InputManager.Instance.GetControl())
                return false;

            if (this.shift == !InputManager.Instance.GetShift())
                return false;

            if (this.alt == !InputManager.Instance.GetAlt())
                return false;

            return true;
        }
    }
}

