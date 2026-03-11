using System;
using System.Collections.Generic;
using umi3d.cdk;
using umi3d.edk;
using umi3d.edk.collaboration;
using UnityEngine;

public class MaterialMemory
{
    private static readonly Dictionary<ulong, Material> memory = new Dictionary<ulong, Material>();
    private static readonly Dictionary<ulong, List<Action<Material>>> memoryCallback = new Dictionary<ulong, List<Action<Material>>>();

    public static void GetMaterialFromMaterialSO(MaterialSO material, Action<Material> callback)
    {
        if (material == null)
        {
            callback?.Invoke(default);
        }
        else if (!memory.ContainsKey(material.Id()))
        {
            memory[material.Id()] = null;
            memoryCallback[material.Id()] = new List<Action<Material>>();

            (UMI3DEnvironmentLoader.AbstractParameters as LoaderParameters).SelectMaterialLoader(
                material.ToDto()).LoadMaterialFromExtension(material.ToDto(), 
                (m) => {
                    memory[material.Id()] = m; memoryCallback[material.Id()].ForEach(a => a?.Invoke(m)); callback?.Invoke(m); 
                }
            );
        }
        else if (memory[material.Id()] == null)
        {
            memoryCallback[material.Id()].Add(callback);
        }
        else if (material is PBRMaterial)
        {
            (UMI3DEnvironmentLoader.AbstractParameters as LoaderParameters).SelectMaterialLoader(
                material.ToDto()).LoadMaterialFromExtension(material.ToDto(),
                (m) => { 
                    Debug.Assert(memory[material.Id()] == m); callback?.Invoke(memory[material.Id()]); 
                },
                memory[material.Id()]);
        }
        else
            callback?.Invoke(memory[material.Id()]);
    }
}
