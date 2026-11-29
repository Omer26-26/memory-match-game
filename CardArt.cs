using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace MemoryMatchGame
{

    internal static class CardArt
    {
        public static Image CreateBack()
        {
            return Draw("?", Color.FromArgb(35, 55, 92), Color.White);
        }

        public static Image CreateFace(int number)
        {
            Color color = ColorFromNumber(number);
            return Draw(number.ToString("00"), color, Color.White);
        }

        private static Color ColorFromNumber(int number)
        {
            int[] channels = { 72, 112, 158, 197 };
            return Color.FromArgb(
                channels[number % channels.Length],
                channels[(number / 4 + 1) % channels.Length],
                channels[(number / 8 + 2) % channels.Length]);
        }

        private static Image Draw(string label, Color background, Color foreground)
        {
            var bitmap = new Bitmap(160, 160);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var fill = new SolidBrush(background))
            using (var text = new SolidBrush(foreground))
            using (var font = new Font("Segoe UI", 58, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.White);
                graphics.FillRectangle(fill, 5, 5, 150, 150);
                graphics.DrawString(label, font, text, new RectangleF(5, 5, 150, 150), format);
            }
            return bitmap;
        }
    }
}
