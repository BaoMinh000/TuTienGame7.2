using UnityEngine;

namespace RubysGameStudio.KawaiiMonsters
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(SpriteRenderer))]
    [AddComponentMenu("Ruby's Game Studio/Kawaii Character Colors")]
    public sealed class KawaiiCharacterColors : MonoBehaviour
    {
        [SerializeField] KawaiiPalette palette = KawaiiPalette.Original;
        SpriteRenderer spriteRenderer;
        MaterialPropertyBlock properties;

        public KawaiiPalette Palette => palette;

        void OnEnable() => Refresh();

        void OnDisable()
        {
            if (spriteRenderer) Apply(KawaiiPalette.Original);
        }

        public void SetPalette(KawaiiPalette value)
        {
            palette = value;
            Refresh();
        }

        public void UsePreset(KawaiiPalettePreset preset)
        {
            if (preset) SetPalette(preset.palette);
        }

        public void RandomizeColors() => SetPalette(palette.WithRandomColors());

        public void ResetColors() => SetPalette(KawaiiPalette.Original);

        public void Refresh()
        {
            if (isActiveAndEnabled) Apply(palette);
        }

        void Apply(KawaiiPalette value)
        {
            if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();
            properties ??= new MaterialPropertyBlock();
            spriteRenderer.GetPropertyBlock(properties);
            value.Write(properties);
            spriteRenderer.SetPropertyBlock(properties);
        }
    }
}
