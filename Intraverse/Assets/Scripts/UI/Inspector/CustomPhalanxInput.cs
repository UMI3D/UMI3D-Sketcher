using DigitalTwinMaker.Assets;
using DigitalTwinMaker.ScriptableObjectAsset;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace DigitalTwinMaker.Inspector
{
    /// <summary>
    /// This class represents a custom VisualElement which can be used as an input to set 2D or 3D asset.
    /// </summary>
    public class CustomPhalanxInput
    {
        public readonly Label PhalanxName;
        public readonly CustomVector3Field PhalanxRotation;
        //TODO
        // public umi3d.edk.userCapture.UMI3DHandPose.PhalanxRotation Phalanx;

        public CustomPhalanxInput(string label, VisualElement elt)
        {
            var vectorElt = elt.Q<VisualElement>("phalanxRotation");

            PhalanxRotation = new CustomVector3Field("", vectorElt, -1, true, false);

            PhalanxName = vectorElt.Q<Label>("vector3InputLabel");
            PhalanxName.text = label;
        }

        /// <summary>
        /// Sets <see cref="Value"/>.
        /// </summary>
        /// <param name="value"></param>
        //public void SetValue(PhalanxMessage message)
        //{
        //    PhalanxName.text = message.Phalanx;
        //    PhalanxRotation.SetValue(new List<Vector3> { message.PhalanxEulerRotation });
        //}

        //TODO
        //public void Bind(umi3d.edk.userCapture.UMI3DHandPose.PhalanxRotation phalanxRotation)
        //{
        //    Phalanx = phalanxRotation;
        //    PhalanxName.text = phalanxRotation.Phalanx;
        //    PhalanxRotation.SetValue(new List<Vector3> { phalanxRotation.PhalanxEulerRotation });
        //}
    }
}
