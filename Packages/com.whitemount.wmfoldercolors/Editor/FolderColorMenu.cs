using UnityEditor;

namespace Whitemount.WMFolderColors.Editor
{
    internal static class FolderColorMenu
    {
        private const string AssetsMenu = "Assets/wmFolderColors/";

        [MenuItem("Tools/Whitemount/wmFolderColors/Palette...")]
        private static void OpenFromTools() => FolderColorWindow.Open();

        [MenuItem(AssetsMenu + "Choose color...", false, 2000)]
        private static void OpenFromAssets() => FolderColorWindow.Open();

        [MenuItem(AssetsMenu + "Choose color...", true)]
        private static bool ValidateOpen() => FolderSelection.GetSelectedFolderGuids().Count > 0;

        [MenuItem(AssetsMenu + "Reset color", false, 2001)]
        private static void Reset() => Apply(null);

        [MenuItem(AssetsMenu + "Reset color", true)]
        private static bool ValidateReset() => ValidateOpen();

        [MenuItem(AssetsMenu + "Quick colors/Coral", false, 2100)]
        private static void Coral() => Apply(FolderColorPalette.Swatches[0].Color);
        [MenuItem(AssetsMenu + "Quick colors/Coral", true)]
        private static bool ValidateCoral() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Orange", false, 2101)]
        private static void Orange() => Apply(FolderColorPalette.Swatches[1].Color);
        [MenuItem(AssetsMenu + "Quick colors/Orange", true)]
        private static bool ValidateOrange() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Gold", false, 2102)]
        private static void Gold() => Apply(FolderColorPalette.Swatches[2].Color);
        [MenuItem(AssetsMenu + "Quick colors/Gold", true)]
        private static bool ValidateGold() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Mint", false, 2103)]
        private static void Mint() => Apply(FolderColorPalette.Swatches[3].Color);
        [MenuItem(AssetsMenu + "Quick colors/Mint", true)]
        private static bool ValidateMint() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Teal", false, 2104)]
        private static void Teal() => Apply(FolderColorPalette.Swatches[4].Color);
        [MenuItem(AssetsMenu + "Quick colors/Teal", true)]
        private static bool ValidateTeal() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Sky", false, 2105)]
        private static void Sky() => Apply(FolderColorPalette.Swatches[5].Color);
        [MenuItem(AssetsMenu + "Quick colors/Sky", true)]
        private static bool ValidateSky() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Blue", false, 2106)]
        private static void Blue() => Apply(FolderColorPalette.Swatches[6].Color);
        [MenuItem(AssetsMenu + "Quick colors/Blue", true)]
        private static bool ValidateBlue() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Violet", false, 2107)]
        private static void Violet() => Apply(FolderColorPalette.Swatches[7].Color);
        [MenuItem(AssetsMenu + "Quick colors/Violet", true)]
        private static bool ValidateViolet() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Pink", false, 2108)]
        private static void Pink() => Apply(FolderColorPalette.Swatches[8].Color);
        [MenuItem(AssetsMenu + "Quick colors/Pink", true)]
        private static bool ValidatePink() => ValidateOpen();
        [MenuItem(AssetsMenu + "Quick colors/Slate", false, 2109)]
        private static void Slate() => Apply(FolderColorPalette.Swatches[9].Color);
        [MenuItem(AssetsMenu + "Quick colors/Slate", true)]
        private static bool ValidateSlate() => ValidateOpen();

        private static void Apply(UnityEngine.Color? color)
        {
            FolderAppearance? appearance = color.HasValue
                ? FolderAppearance.Solid(color.Value)
                : null;
            FolderColorDatabase.instance.SetMany(FolderSelection.GetSelectedFolderGuids(), appearance);
        }
    }
}
