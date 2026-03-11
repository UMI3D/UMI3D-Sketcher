using System.Collections.Generic;
using System.Linq;
using umi3d.common;
using umi3d.edk;
using UnityEngine;

public static class Outliner
{
    private static Color _highlightColor = Color.green;
    private static MaterialSO _outlineMat;
    private static MaterialOverrider outlineOverrider;


    private static Color _otherHighlightColor = Color.green;
    private static MaterialSO _otherOutlineMat;
    private static MaterialOverrider otherOutlineOverrider;

    public static MaterialSO outlineMat
    {
        get
        {
            if (_outlineMat == null)
                SetOutlineMat(_highlightColor);
            return _outlineMat;
        }
        set => _outlineMat = value;
    }

    public static MaterialSO otherOutlineMat
    {
        get
        {
            if (_otherOutlineMat == null)
                SetOtherOutlineMat(_otherHighlightColor);
            return _otherOutlineMat;
        }
        set => _otherOutlineMat = value;
    }

    public static Color highlightColor
    {
        get => _highlightColor;
        set => _highlightColor = value;/*      if (_outlineMat != null && _outlineMat.shaderProperties != null && _outlineMat.shaderProperties.ContainsKey("_Color")  && _highlightColor != (SerializableColor)(_outlineMat.shaderProperties["_Color"]))
            {
                var transaction = new Transaction();
                transaction.Operations = new List<Operation>();
                transaction.Operations.Add(_outlineMat.objectShaderProperties.SetValue("_Color", _highlightColor));
                transaction.reliable = false;
                UMI3DServer.Dispatch(transaction);
            }*/
    }

    public static Color otherHighlightColor
    {
        get => _otherHighlightColor;
        set => _otherHighlightColor = value;/*      if (_outlineMat != null && _outlineMat.shaderProperties != null && _outlineMat.shaderProperties.ContainsKey("_Color")  && _highlightColor != (SerializableColor)(_outlineMat.shaderProperties["_Color"]))
                  {
                      var transaction = new Transaction();
                      transaction.Operations = new List<Operation>();
                      transaction.Operations.Add(_outlineMat.objectShaderProperties.SetValue("_Color", _highlightColor));
                      transaction.reliable = false;
                      UMI3DServer.Dispatch(transaction);
                  }*/
    }

    private static void SetOutlineMat(Color color)
    {
        //_outlineMat = (MaterialSO)Resources.Load("Assets/Resources/outline");

        //Debug.Log(((MaterialSO)Resources.FindObjectsOfTypeAll(typeof(MaterialSO))[0]).name);
        _outlineMat = (MaterialSO)Resources.FindObjectsOfTypeAll(typeof(MaterialSO)).Single((o) => ((MaterialSO)o).name.Equals("outline"));

        /*ScriptableObject.CreateInstance<ExternalResourceMaterial>();
    _outlineMat.alphaMode = MaterialSO.AlphaMode.BLEND;
    ((ExternalResourceMaterial)_outlineMat).resource = new UMI3DResource()
    {
        variants = new List<UMI3DResourceFile>()
        {
            new UMI3DResourceFile()
            {
                format = "unity_standalone",
                extension = ".bundle",
                isInBundle = true,
                path = "\/StandardAssets\/public//default/Materials/outline.bundle",
                pathIfInBundle = "assets/tests/outlinegreen.mat",
                isInLibrary = false,
                isLocalFile = true,

            }
            //, new UMI3DResourceFile() {} // other variants
        }
    };*/
        _outlineMat.shaderProperties = new Dictionary<string, object>
        {
            { "_Color", color.Dto() }
        };
    }

    private static void SetOtherOutlineMat(Color color)
    {
        _otherOutlineMat = (MaterialSO)Resources.Load("otherOutline");
        _otherOutlineMat.shaderProperties = new Dictionary<string, object>
        {
            { "_Color", color.Dto() }
        };
    }

    public static MaterialOverrider GetOutlineOverrider()
    {
        if (outlineOverrider == null)
        {
            outlineOverrider = new MaterialOverrider()
            {
                newMaterial = outlineMat,
                overidedMaterials = new List<string>() { "--UMI3D-added-material-outline--" },
                addMaterialIfNotExists = true,
                overrideAllMaterial = false
            };
        }

        return outlineOverrider;
    }

    public static MaterialOverrider GetOtherOutlineOverrider()
    {
        if (otherOutlineOverrider == null)
        {
            otherOutlineOverrider = new MaterialOverrider()
            {
                newMaterial = otherOutlineMat,
                overidedMaterials = new List<string>() { "--UMI3D-added-material-outline--" },
                addMaterialIfNotExists = true,
                overrideAllMaterial = false
            };
        }

        return otherOutlineOverrider;
    }

}
