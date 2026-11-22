using System;
using UnityEngine;

namespace Whitemount.WMFolderColors.Editor
{
    internal enum FolderFill
    {
        Solid,
        VerticalGradient,
        DiagonalGradient
    }

    [Serializable]
    internal readonly struct FolderAppearance : IEquatable<FolderAppearance>
    {
        internal readonly Color Primary;
        internal readonly Color Secondary;
        internal readonly FolderFill Fill;

        internal FolderAppearance(Color primary, Color secondary, FolderFill fill)
        {
            Primary = Opaque(primary);
            Secondary = Opaque(secondary);
            Fill = fill;
        }

        internal static FolderAppearance Solid(Color color) =>
            new(color, color, FolderFill.Solid);

        internal static FolderAppearance Gradient(Color first, Color second,
            FolderFill fill = FolderFill.VerticalGradient) => new(first, second, fill);

        public bool Equals(FolderAppearance other) =>
            ((Color32)Primary).Equals((Color32)other.Primary) &&
            ((Color32)Secondary).Equals((Color32)other.Secondary) &&
            Fill == other.Fill;

        public override bool Equals(object obj) => obj is FolderAppearance other && Equals(other);

        public override int GetHashCode() => HashCode.Combine((Color32)Primary, (Color32)Secondary, Fill);

        private static Color Opaque(Color color) => new(
            Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), 1f);
    }
}
