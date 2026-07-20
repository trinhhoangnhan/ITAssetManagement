using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace ITAssetManagement.UI.Helpers
{
    internal static class Code128Renderer
    {
        private static readonly string[] Patterns =
        {
            "212222","222122","222221","121223","121322","131222","122213","122312","132212","221213",
            "221312","231212","112232","122132","122231","113222","123122","123221","223211","221132",
            "221231","213212","223112","312131","311222","321122","321221","312212","322112","322211",
            "212123","212321","232121","111323","131123","131321","112313","132113","132311","211313",
            "231113","231311","112133","112331","132131","113123","113321","133121","313121","211331",
            "231131","213113","213311","213131","311123","311321","331121","312113","312311","332111",
            "314111","221411","431111","111224","111422","121124","121421","141122","141221","112214",
            "112412","122114","122411","142112","142211","241211","221114","413111","241112","134111",
            "111242","121142","121241","114212","124112","124211","411212","421112","421211","212141",
            "214121","412121","111143","111341","131141","114113","114311","411113","411311","113141",
            "114131","311141","411131","211412","211214","211232","2331112"
        };

        public static void Draw(Graphics graphics, string value, RectangleF bounds)
        {
            if (graphics == null)
            {
                throw new ArgumentNullException(nameof(graphics));
            }

            string text = Normalize(value);
            List<int> codes = new List<int> { 104 }; // Code 128-B
            int checksum = 104;
            for (int i = 0; i < text.Length; i++)
            {
                int code = text[i] - 32;
                codes.Add(code);
                checksum += code * (i + 1);
            }
            codes.Add(checksum % 103);
            codes.Add(106);

            int moduleCount = 20; // quiet zones, 10 modules each side
            foreach (int code in codes)
            {
                string pattern = Patterns[code];
                for (int i = 0; i < pattern.Length; i++)
                {
                    moduleCount += pattern[i] - '0';
                }
            }
            float moduleWidth = bounds.Width / moduleCount;
            if (moduleWidth <= 0)
            {
                return;
            }

            float x = bounds.Left + 10 * moduleWidth;
            bool bar = true;
            using (Brush brush = new SolidBrush(Color.Black))
            {
                foreach (int code in codes)
                {
                    string pattern = Patterns[code];
                    for (int i = 0; i < pattern.Length; i++)
                    {
                        float width = (pattern[i] - '0') * moduleWidth;
                        if (bar)
                        {
                            graphics.FillRectangle(brush, x, bounds.Top, Math.Max(0.5f, width), bounds.Height);
                        }

                        x += width;
                        bar = !bar;
                    }
                }
            }
        }

        private static string Normalize(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "?";
            }

            string source = value.Trim().Replace('Đ', 'D').Replace('đ', 'd');
            string decomposed = source.Normalize(NormalizationForm.FormD);
            StringBuilder ascii = new StringBuilder(decomposed.Length);
            foreach (char character in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (character >= 32 && character <= 126)
                {
                    ascii.Append(character);
                }
            }

            string result = ascii.ToString().Normalize(NormalizationForm.FormC).Trim();
            return string.IsNullOrEmpty(result) ? "?" : result;
        }
    }
}
