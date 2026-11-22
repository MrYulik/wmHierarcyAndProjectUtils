using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class FolderColorPalette
    {
        internal readonly struct Swatch
        {
            public readonly string Name;
            public readonly Color Color;

            public Swatch(string name, string hex)
            {
                Name = name;
                ColorUtility.TryParseHtmlString(hex, out Color parsedColor);
                Color = parsedColor;
            }
        }

        internal readonly struct GradientSwatch
        {
            internal readonly string Name;
            internal readonly FolderAppearance Appearance;

            internal GradientSwatch(string name, string first, string second,
                FolderFill fill = FolderFill.VerticalGradient)
            {
                Name = name;
                ColorUtility.TryParseHtmlString(first, out Color start);
                ColorUtility.TryParseHtmlString(second, out Color end);
                Appearance = FolderAppearance.Gradient(start, end, fill);
            }
        }

        internal static readonly Swatch[] Swatches =
        {
            new("Coral", "#F4716C"),
            new("Orange", "#F6A54B"),
            new("Gold", "#F2CE55"),
            new("Mint", "#73D2A3"),
            new("Teal", "#5CCDC9"),
            new("Sky", "#6CB9F5"),
            new("Blue", "#728FF0"),
            new("Violet", "#AA86E9"),
            new("Pink", "#EA85C2"),
            new("Slate", "#9CA7BC")
        };

        internal static readonly GradientSwatch[] Gradients =
        {
            new("Sunset", "#F66E7D", "#FFA85A"),
            new("Amber", "#FFE06B", "#F69555"),
            new("Forest", "#A4E96D", "#37BB89"),
            new("Lagoon", "#61E1C1", "#4E97E8", FolderFill.DiagonalGradient),
            new("Aurora", "#64B5FF", "#A77AF3", FolderFill.DiagonalGradient),
            new("Orchid", "#E77AED", "#F18CB3")
        };
    }
}
