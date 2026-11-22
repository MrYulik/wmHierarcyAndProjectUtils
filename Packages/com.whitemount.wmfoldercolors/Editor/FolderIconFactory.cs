using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class FolderIconFactory
    {
        private readonly struct IconKey : System.IEquatable<IconKey>
        {
            internal readonly Texture Source;
            internal readonly FolderAppearance Appearance;

            internal IconKey(Texture source, FolderAppearance appearance)
            {
                Source = source;
                Appearance = appearance;
            }

            public bool Equals(IconKey other) => ReferenceEquals(Source, other.Source) &&
                                                  Appearance.Equals(other.Appearance);

            public override bool Equals(object obj) => obj is IconKey other && Equals(other);

            public override int GetHashCode() => System.HashCode.Combine(
                System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Source), Appearance);
        }

        private sealed class TextureReferenceComparer : IEqualityComparer<Texture>
        {
            internal static readonly TextureReferenceComparer Instance = new();

            public bool Equals(Texture left, Texture right) => ReferenceEquals(left, right);

            public int GetHashCode(Texture texture) =>
                System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(texture);
        }

        private readonly struct SourceData
        {
            internal readonly Color32[] Pixels;
            internal readonly int Width;
            internal readonly int Height;

            internal SourceData(Color32[] pixels, int width, int height)
            {
                Pixels = pixels;
                Width = width;
                Height = height;
            }
        }

        private static readonly Dictionary<IconKey, Texture2D> cache = new();
        private static readonly Dictionary<Texture, SourceData> sources =
            new(TextureReferenceComparer.Instance);

        static FolderIconFactory()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Clear;
            EditorApplication.quitting += Clear;
        }

        internal static Texture2D Get(FolderAppearance appearance)
        {
            return Get(appearance, EditorGUIUtility.IconContent("Folder Icon").image);
        }

        internal static Texture2D Get(FolderAppearance appearance, Texture source)
        {
            if (source == null)
                return null;

            var key = new IconKey(source, appearance);
            if (cache.TryGetValue(key, out Texture2D icon))
                return icon;

            if (!sources.TryGetValue(source, out SourceData sourceData))
            {
                sourceData = ReadSource(source);
                if (sourceData.Pixels == null)
                    return null;

                sources.Add(source, sourceData);
            }

            var pixels = new Color32[sourceData.Pixels.Length];
            for (int i = 0; i < pixels.Length; i++)
            {
                Color32 sourcePixel = sourceData.Pixels[i];
                int x = i % sourceData.Width;
                int y = i / sourceData.Width;
                float down = 1f - y / (float)Mathf.Max(1, sourceData.Height - 1);
                float across = x / (float)Mathf.Max(1, sourceData.Width - 1);
                float blend = appearance.Fill switch
                {
                    FolderFill.VerticalGradient => down,
                    FolderFill.DiagonalGradient => (down + across) * 0.5f,
                    _ => 0f
                };
                Color fill = Color.Lerp(appearance.Primary, appearance.Secondary, blend);
                float luminance = (0.2126f * sourcePixel.r + 0.7152f * sourcePixel.g +
                                   0.0722f * sourcePixel.b) / 255f;
                float shade = appearance.Fill == FolderFill.Solid
                    ? Mathf.Lerp(0.86f, 1.08f, luminance)
                    : Mathf.Lerp(0.78f, 1.14f, luminance);
                shade += Mathf.Pow(1f - down, 5f) * 0.07f;
                pixels[i] = new Color(
                    Mathf.Clamp01(fill.r * shade),
                    Mathf.Clamp01(fill.g * shade),
                    Mathf.Clamp01(fill.b * shade),
                    Mathf.Clamp01(sourcePixel.a / 255f * 1.5f));
            }

            icon = new Texture2D(sourceData.Width, sourceData.Height, TextureFormat.RGBA32, false)
            {
                name = "wmFolderColors Icon",
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };
            icon.SetPixels32(pixels);
            icon.Apply(false, true);
            cache.Add(key, icon);
            return icon;
        }

        private static SourceData ReadSource(Texture source)
        {
            int width = source.width;
            int height = source.height;
            if (width <= 0 || height <= 0)
                return default;

            RenderTexture target = RenderTexture.GetTemporary(width, height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            RenderTexture previous = RenderTexture.active;
            Texture2D readable = null;
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                readable = new Texture2D(width, height, TextureFormat.RGBA32, false);
                readable.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                readable.Apply();
                return new SourceData(readable.GetPixels32(), width, height);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                if (readable != null)
                    Object.DestroyImmediate(readable);
            }
        }

        private static void Clear()
        {
            foreach (Texture2D texture in cache.Values)
                Object.DestroyImmediate(texture);

            cache.Clear();
            sources.Clear();
        }
    }
}
