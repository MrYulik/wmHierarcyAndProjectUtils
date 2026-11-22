using UnityEngine;

namespace Whitemount.WMFolderColors
{
    public enum HierarchyFolderFill
    {
        Solid,
        VerticalGradient,
        DiagonalGradient
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public sealed class HierarchyFolder : MonoBehaviour
    {
        [SerializeField] private bool hasColor = true;
        [SerializeField] private Color primaryColor = new(0.61f, 0.39f, 0.84f, 1f);
        [SerializeField] private Color secondaryColor = new(0.39f, 0.25f, 0.66f, 1f);
        [SerializeField] private HierarchyFolderFill fill = HierarchyFolderFill.VerticalGradient;
        [SerializeField] private bool tintChildren = true;

        public bool HasColor => hasColor;
        public Color PrimaryColor => primaryColor;
        public Color SecondaryColor => secondaryColor;
        public HierarchyFolderFill Fill => fill;
        public bool TintChildren => tintChildren;

        public void SetColor(Color primary, Color secondary, HierarchyFolderFill style)
        {
            primaryColor = Opaque(primary);
            secondaryColor = Opaque(secondary);
            fill = style;
            hasColor = true;
        }

        public void ClearColor() => hasColor = false;

        private static Color Opaque(Color value) => new(
            Mathf.Clamp01(value.r), Mathf.Clamp01(value.g), Mathf.Clamp01(value.b), 1f);
    }
}
