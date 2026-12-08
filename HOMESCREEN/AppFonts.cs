using System.Drawing;
using System.Drawing.Text;

namespace UmaYosoku_V2.HOMESCREEN
{
    internal static class AppFonts
    {
        private static readonly PrivateFontCollection collection = new();
        private static readonly FontFamily? romance;

        static AppFonts()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "RESOURCES", "FONTS");
            if (Directory.Exists(dir))
            {
                foreach (string file in Directory.GetFiles(dir))
                {
                    if (file.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase) ||
                        file.EndsWith(".otf", StringComparison.OrdinalIgnoreCase))
                        collection.AddFontFile(file);
                }
            }

            romance = collection.Families
                .FirstOrDefault(f => f.Name.Contains("Romance", StringComparison.OrdinalIgnoreCase))
                ?? collection.Families.FirstOrDefault();
        }

        // size is in pixels
        public static Font Get(float pixelSize) =>
            new Font(romance ?? FontFamily.GenericSerif, pixelSize, FontStyle.Regular, GraphicsUnit.Pixel);
    }
}