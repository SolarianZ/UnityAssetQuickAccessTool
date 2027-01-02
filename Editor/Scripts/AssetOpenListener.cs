using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;
using UObject = UnityEngine.Object;

namespace GBG.AssetQuickAccess.Editor
{
    internal static class AssetOpenListener
    {
        [OnOpenAsset(0)]
#if UNITY_6000_3_OR_NEWER
        public static bool OnOpenAsset(EntityId instanceID)
#else
        public static bool OnOpenAsset(int instanceID)
#endif
        {
#if UNITY_6000_3_OR_NEWER
            UObject obj = EditorUtility.EntityIdToObject(instanceID);
#else
            UObject obj = EditorUtility.InstanceIDToObject(instanceID);
#endif
            AssetQuickAccessLocalCache.instance.AddRecentAsset(obj);
            if (AssetQuickAccessWindow.instance)
                AssetQuickAccessWindow.instance.SetViewDirtyDelay();

            // 仅监听打开事件，不负责实际打开
            return false;
        }
    }
}