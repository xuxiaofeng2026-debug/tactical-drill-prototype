using UnityEditor;
using UnityEngine;

namespace TacticalDrill.Editor
{
    public static class SceneBootstrap
    {
        [MenuItem("Tactical Drill/Create Missing Folders")]
        public static void EnsureFolders()
        {
            string[] folders =
            {
                "Assets/Scenes",
                "Assets/Prefabs",
                "Assets/Materials",
                "Assets/Art",
                "Assets/UI"
            };

            foreach (string folder in folders)
            {
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    string parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/');
                    string leaf = System.IO.Path.GetFileName(folder);
                    if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                    {
                        EnsureParent(parent);
                    }
                    AssetDatabase.CreateFolder(parent, leaf);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("原型目录已检查完成。");
        }

        private static void EnsureParent(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = System.IO.Path.GetDirectoryName(folder)?.Replace('\\', '/');
            string leaf = System.IO.Path.GetFileName(folder);
            if (!string.IsNullOrEmpty(parent)) EnsureParent(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
