using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SinexProgs.Helpers.Color
{
    using Color = UnityEngine.Color;

    public static class ColorHelpers
    {
        #region Convertions
        public static int ColorToInteger(Color color)
        {
            return ColorToInteger(color.r, color.g, color.b, color.a);
        }
        public static int ColorToInteger(float r, float g, float b, float a)
        {
            int result = 0;
            int rM, gM, bM, aM;
            rM = Mathf.CeilToInt(Mathf.Clamp01(r) * 255f);
            gM = Mathf.CeilToInt(Mathf.Clamp01(g) * 255f) << 8;
            bM = Mathf.CeilToInt(Mathf.Clamp01(b) * 255f) << 16;
            aM = Mathf.CeilToInt(Mathf.Clamp01(a) * 255f) << 24;
            result |= rM;
            result |= gM;
            result |= bM;
            result |= aM;
            return result;
        }
        public static int ColorToInteger(Color32 color)
        {
            return ColorToInteger(color.r, color.g, color.b, color.a);
        }
        public static int ColorToInteger(byte r, byte g, byte b, byte a)
        {
            int result = 0;
            int rM, gM, bM, aM;
            rM = r;
            gM = g << 8;
            bM = b << 16;
            aM = a << 24;
            result |= rM;
            result |= gM;
            result |= bM;
            result |= aM;
            return result;
        }

        public static int ColorToInteger(int r, int g, int b, int a)
        {
            return ColorToInteger((byte)r, (byte)g, (byte)b, (byte)a);
        }

        public static Color IntegerToColor(int integer)
        {
            float r, g, b, a;
            r = ((integer & 0x0000FF) / 255f);
            g = ((integer & 0x00FF00) >> 8) / 255f;
            b = ((integer & 0xFF0000) >> 16) / 255f;
            // Thanks C# for another weirdness.
            a = ((integer & -16777216) >> 24) / 255f;
            return new Color(r, g, b, a);
        }
        public static Color32 IntegerToColor32(int integer)
        {
            byte r, g, b, a;
            r = (byte)integer;
            g = (byte)(integer >> 8);
            b = (byte)(integer >> 16);
            a = (byte)(integer >> 24);
            return new Color32(r, g, b, a);
        }
        #endregion
        #region Functions
        public static Color MoveTowardsColor(Color current, Color target, float maxDelta, bool max255 = false)
        {
            float delta = maxDelta;
            if (max255) delta /= 255f;

            Color difference = target - current;
            Color absDifference = difference.Abs();
            float maxAbsDiffComp = absDifference.GetMaxComponent();
            if (maxAbsDiffComp <= delta) return target;
            Color stepNormalized = difference / maxAbsDiffComp;

            return current + (stepNormalized * delta);
        }
        public static Color CorrectColorLerp(Color a, Color b, float t)
        {
            return new Color(Mathf.Sqrt(a.r * a.r * (1 - t) + t * b.r * b.r), Mathf.Sqrt(a.g * a.g * (1 - t) + t * b.g * b.g), Mathf.Sqrt(a.b * a.b * (1 - t) + t * b.b * b.b), Mathf.Lerp(a.a, b.a, t));
        }
        public static Color AdjustBrightness(Color color, float brightness, bool trueBrightness)
        {
            if (trueBrightness)
            {
                Color.RGBToHSV(color, out float h, out float s, out float v);
                v = brightness;
                return Color.HSVToRGB(h, s, v);
            }
            else
            {
                Color newCol = color;
                newCol.r *= brightness;
                newCol.g *= brightness;
                newCol.b *= brightness;
                return newCol;
            }
        }
        #endregion
        #region Extensions
        public static float GetMaxComponent(this Color color, bool ignoreAlpha = false)
        {
            if (ignoreAlpha) return color.maxColorComponent;
            return Mathf.Max(Mathf.Max(Mathf.Max(color.r, color.g), color.b), color.a);
        }
        public static float GetMinComponent(this Color color, bool ignoreAlpha = false)
        {
            if (ignoreAlpha) return Mathf.Min(Mathf.Min(color.r, color.g), color.b);
            return Mathf.Min(Mathf.Min(Mathf.Min(color.r, color.g), color.b), color.a);
        }
        public static Color Abs(this Color color) => new(Mathf.Abs(color.r), Mathf.Abs(color.g), Mathf.Abs(color.b), Mathf.Abs(color.a));
        public static Color Sign(this Color color) => new(Mathf.Sign(color.r), Mathf.Sign(color.g), Mathf.Sign(color.b), Mathf.Sign(color.a));
        public static void Invert(this ref Color color) { color.r = 1f - color.r; color.g = 1f - color.g; color.b = 1f - color.b; }
        public static Color Inverted(this Color color) => new(1f - color.r, 1f - color.g, 1f - color.b, color.a);
        public static Color Squared(this Color color) => new(color.r * color.r, color.g * color.g, color.b * color.b, color.a);
        public static Color Sqrted(this Color color) => new(Mathf.Sqrt(color.r), Mathf.Sqrt(color.g), Mathf.Sqrt(color.b), color.a);
        #endregion
    }
}