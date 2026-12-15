using System;
using UnityEngine;

namespace RubysGameStudio.KawaiiMonsters
{
    [Serializable]
    public struct KawaiiPalette
    {
        [Range(0, 359)] public float hue;
        [Range(25, 300)] public float intensity;
        [Range(0, 100)] public float grayscale;
        [Range(0, 100)] public float black;
        [Range(0, 100)] public float gray;
        [Range(0, 100)] public float white;

        public static KawaiiPalette Original => new KawaiiPalette { intensity = 100, gray = 50, white = 100 };

        static readonly int RedRow = Shader.PropertyToID("_PaletteRed");
        static readonly int GreenRow = Shader.PropertyToID("_PaletteGreen");
        static readonly int BlueRow = Shader.PropertyToID("_PaletteBlue");
        static readonly int Levels = Shader.PropertyToID("_PaletteLevels");
        static readonly Vector3 Luma = new Vector3(.213f, .715f, .072f);

        public KawaiiPalette WithRandomColors()
        {
            var result = this;
            result.hue = UnityEngine.Random.Range(0, 360);
            result.intensity = UnityEngine.Random.Range(60, 251);
            return result;
        }

        public void Write(MaterialPropertyBlock block)
        {
            float angle = Mathf.Repeat(hue, 360) * Mathf.Deg2Rad;
            float c = Mathf.Cos(angle);
            float s = Mathf.Sin(angle);
            float saturation = Mathf.Clamp(intensity, 25, 300) / 100;
            var matrix = new Matrix4x4();
            matrix.SetRow(0, new Vector4(.213f + .787f*c - .213f*s, .715f - .715f*c - .715f*s, .072f - .072f*c + .928f*s, 0));
            matrix.SetRow(1, new Vector4(.213f - .213f*c + .143f*s, .715f + .285f*c + .140f*s, .072f - .072f*c - .283f*s, 0));
            matrix.SetRow(2, new Vector4(.213f - .213f*c - .787f*s, .715f - .715f*c + .715f*s, .072f + .928f*c + .072f*s, 0));
            var desaturated = ((Vector4)Luma * (1 - saturation));
            var lumaRow = desaturated.x * matrix.GetRow(0) + desaturated.y * matrix.GetRow(1) + desaturated.z * matrix.GetRow(2);
            block.SetVector(RedRow, lumaRow + saturation * matrix.GetRow(0));
            block.SetVector(GreenRow, lumaRow + saturation * matrix.GetRow(1));
            block.SetVector(BlueRow, lumaRow + saturation * matrix.GetRow(2));
            block.SetVector(Levels, new Vector4(Mathf.Clamp01(black / 100), Mathf.Clamp01(gray / 100),
                Mathf.Clamp01(white / 100), Mathf.Clamp01(grayscale / 100)));
        }
    }
}
