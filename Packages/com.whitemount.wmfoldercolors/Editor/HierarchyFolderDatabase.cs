using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Whitemount.WMFolderColors.Editor
{
    [FilePath("ProjectSettings/WMHierarchyFolders.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class HierarchyFolderDatabase : ScriptableSingleton<HierarchyFolderDatabase>
    {
        [Serializable]
        internal struct Entry
        {
            public string Id;
            public bool HasColor;
            public Color Primary;
            public Color Secondary;
            public FolderFill Fill;
            public bool TintChildren;

            public FolderAppearance Appearance => new(Primary, Secondary, Fill);

            public static Entry Default => new()
            {
                HasColor = true,
                Primary = new Color(0.64f, 0.38f, 0.88f),
                Secondary = new Color(0.39f, 0.25f, 0.68f),
                Fill = FolderFill.DiagonalGradient,
                TintChildren = true
            };
        }

        [SerializeField] private List<Entry> entries = new();

        private Dictionary<string, Entry> byId;
        private readonly Dictionary<GameObject, Entry> pending = new();
        private readonly Dictionary<GameObject, Entry?> lookup = new();

        internal bool TryGet(GameObject gameObject, out Entry entry)
        {
            entry = default;
            if (gameObject == null)
                return false;

            if (pending.TryGetValue(gameObject, out entry))
                return true;

            if (lookup.TryGetValue(gameObject, out Entry? cached))
            {
                if (!cached.HasValue)
                    return false;
                entry = cached.Value;
                return true;
            }

            EnsureCache();
            if (TryGetId(gameObject, out string id) && byId.TryGetValue(id, out entry))
            {
                lookup[gameObject] = entry;
                return true;
            }

            lookup[gameObject] = null;
            return false;
        }

        internal void Set(GameObject gameObject, Entry entry)
        {
            if (gameObject == null)
                return;

            EnsureCache();
            if (TryGetId(gameObject, out string id))
            {
                entry.Id = id;
                byId[id] = entry;
                pending.Remove(gameObject);
                Write();
            }
            else
            {
                pending[gameObject] = entry;
            }

            lookup[gameObject] = entry;
            HierarchyFolderOverlay.RefreshBoundRows();
        }

        internal void Remove(GameObject gameObject)
        {
            if (gameObject == null)
                return;

            EnsureCache();
            pending.Remove(gameObject);
            if (TryGetId(gameObject, out string id) && byId.Remove(id))
                Write();
            lookup[gameObject] = null;
            HierarchyFolderOverlay.RefreshBoundRows();
        }

        internal void InvalidateLookup() => lookup.Clear();

        internal void OnUndo()
        {
            byId = null;
            lookup.Clear();
            Save(true);
            HierarchyFolderOverlay.RefreshBoundRows();
        }

        internal void FlushScene(Scene scene)
        {
            if (!scene.IsValid() || pending.Count == 0)
                return;

            EnsureCache();
            var completed = new List<GameObject>();
            foreach (KeyValuePair<GameObject, Entry> pair in pending)
            {
                if (pair.Key == null)
                {
                    completed.Add(pair.Key);
                    continue;
                }

                if (pair.Key.scene != scene || !TryGetId(pair.Key, out string id))
                    continue;

                Entry entry = pair.Value;
                entry.Id = id;
                byId[id] = entry;
                completed.Add(pair.Key);
                lookup[pair.Key] = entry;
            }

            foreach (GameObject gameObject in completed)
                pending.Remove(gameObject);

            if (completed.Count > 0)
                Write();
        }

        private void EnsureCache()
        {
            if (byId != null)
                return;

            byId = new Dictionary<string, Entry>(StringComparer.Ordinal);
            foreach (Entry entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.Id))
                    byId[entry.Id] = entry;
            }
        }

        private void Write()
        {
            entries.Clear();
            entries.AddRange(byId.Values);
            entries.Sort((left, right) => string.CompareOrdinal(left.Id, right.Id));
            Save(true);
        }

        private static bool TryGetId(GameObject gameObject, out string id)
        {
            GlobalObjectId global = GlobalObjectId.GetGlobalObjectIdSlow(gameObject);
            id = global.ToString();
            return global.identifierType != 0 &&
                   global.assetGUID.ToString() != "00000000000000000000000000000000";
        }
    }
}
