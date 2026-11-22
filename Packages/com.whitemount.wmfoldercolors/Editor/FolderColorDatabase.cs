using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    [FilePath("ProjectSettings/WMFolderColors.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class FolderColorDatabase : ScriptableSingleton<FolderColorDatabase>
    {
        [Serializable]
        private struct Entry
        {
            public string Guid;
            // Kept with its original name so existing saved colors continue to load.
            public Color Color;
            public Color SecondaryColor;
            public FolderFill Fill;
            public int Version;
        }

        [SerializeField] private List<Entry> entries = new();

        private Dictionary<string, FolderAppearance> cache;

        internal bool TryGet(string guid, out FolderAppearance appearance)
        {
            EnsureCache();
            return cache.TryGetValue(guid, out appearance);
        }

        internal void SetMany(IReadOnlyList<string> guids, FolderAppearance? appearance)
        {
            if (guids == null || guids.Count == 0)
                return;

            EnsureCache();
            bool changed = false;
            foreach (string guid in guids)
            {
                if (string.IsNullOrEmpty(guid))
                    continue;

                if (appearance.HasValue)
                {
                    if (cache.TryGetValue(guid, out FolderAppearance previous) &&
                        previous.Equals(appearance.Value))
                        continue;

                    cache[guid] = appearance.Value;
                    changed = true;
                }
                else
                {
                    changed |= cache.Remove(guid);
                }
            }

            if (!changed)
                return;

            entries.Clear();
            foreach (KeyValuePair<string, FolderAppearance> pair in cache)
            {
                entries.Add(new Entry
                {
                    Guid = pair.Key,
                    Color = pair.Value.Primary,
                    SecondaryColor = pair.Value.Secondary,
                    Fill = pair.Value.Fill,
                    Version = 1
                });
            }

            entries.Sort((left, right) => string.CompareOrdinal(left.Guid, right.Guid));
            Save(true);
            EditorApplication.RepaintProjectWindow();
        }

        private void EnsureCache()
        {
            if (cache != null)
                return;

            cache = new Dictionary<string, FolderAppearance>(StringComparer.Ordinal);
            if (entries == null)
                entries = new List<Entry>();

            foreach (Entry entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.Guid))
                {
                    cache[entry.Guid] = entry.Version == 0
                        ? FolderAppearance.Solid(entry.Color)
                        : new FolderAppearance(entry.Color, entry.SecondaryColor, entry.Fill);
                }
            }
        }
    }
}
