using System.Collections.Generic;
using UnityEditor;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class FolderSelection
    {
        internal static List<string> GetSelectedFolderGuids()
        {
            var result = new List<string>();
            var seen = new HashSet<string>();

            foreach (string guid in Selection.assetGUIDs)
            {
                if (!seen.Add(guid))
                    continue;

                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.StartsWith("Assets/", System.StringComparison.Ordinal) &&
                    AssetDatabase.IsValidFolder(path))
                {
                    result.Add(guid);
                }
            }

            return result;
        }
    }
}
