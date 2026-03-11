using UnityEngine;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;

namespace Dreamtime.Modding.Edition
{
    [CreateAssetMenu(menuName = "Modding/Connector Mod")]
    public class ConnectorMod : Mod<Modding.ConnectorMod>
    {
        [Space(5)]
        public UnityEditor.MonoScript ConnectorClass;
        public UnityEditor.MonoScript ConnectorCreateFieldInspector;

        public override void FillTModInfo(Modding.ConnectorMod info)
        {
            base.FillTModInfo(info);
            info.connectorClass = ConnectorClass.GetClass().FullName;
            info.ConnectorCreateFieldInspector = ConnectorCreateFieldInspector?.GetClass().FullName;
        }

        public override void SetTModInfo(Modding.ConnectorMod info)
        {
            base.SetTModInfo(info);
            ConnectorClass = AssetDatabase.FindAssets($"t:{typeof(MonoScript)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<MonoScript>(path))
                .FirstOrDefault(mono => mono.GetClass().FullName == info.connectorClass);
            ConnectorCreateFieldInspector = AssetDatabase.FindAssets($"t:{typeof(MonoScript)}")
                .Select(guid => AssetDatabase.GUIDToAssetPath(guid))
                .Select(path => AssetDatabase.LoadAssetAtPath<MonoScript>(path))
                .FirstOrDefault(mono => mono.GetClass().FullName == info.ConnectorCreateFieldInspector);
        }

        public override Modding.ConnectorMod _GetTModInfo()
        {
            return new Modding.ConnectorMod();
        }
    }
}
#endif