using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class FolderSwatchTextureFactory
    {
        private const int Width = 64;
        private const int Height = 32;
        private static readonly Dictionary<FolderAppearance, Texture2D> cache = new();

        static FolderSwatchTextureFactory()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Clear;
            EditorApplication.quitting += Clear;
        }

        internal static Texture2D Get(FolderAppearance appearance)
        {
            if (cache.TryGetValue(appearance, out Texture2D texture))
                return texture;

            texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = "wmFolderColors Swatch",
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[Width * Height];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    float down = 1f - y / (float)(Height - 1);
                    float across = x / (float)(Width - 1);
                    float blend = appearance.Fill switch
                    {
                        FolderFill.VerticalGradient => down,
                        FolderFill.DiagonalGradient => (down + across) * 0.5f,
                        _ => 0f
                    };
                    pixels[y * Width + x] = Color.Lerp(appearance.Primary,
                        appearance.Secondary, blend);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            cache.Add(appearance, texture);
            return texture;
        }

        private static void Clear()
        {
            foreach (Texture2D texture in cache.Values)
                Object.DestroyImmediate(texture);
            cache.Clear();
        }
    }
}
