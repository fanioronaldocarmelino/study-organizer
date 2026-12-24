// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace StudyOrganizer.Presentation.Controls
{
    /// <summary>Desenha pequenos ícones vectoriais em memória; não depende de imagens externas.</summary>
    public static class IconFactory
    {
        public static Bitmap Folder(Color color)
        {
            var bitmap = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var shadow = new SolidBrush(Color.FromArgb(28, 0, 0, 0)))
                    g.FillRoundedRectangleCompat(shadow, new Rectangle(2, 6, 16, 12), 2);
                using (var tab = new SolidBrush(ControlPaint.Light(color, 0.24f)))
                    g.FillRectangle(tab, 3, 3, 7, 5);
                using (var body = new SolidBrush(color))
                    g.FillRoundedRectangleCompat(body, new Rectangle(2, 6, 16, 11), 2);
                using (var shine = new Pen(Color.FromArgb(75, Color.White), 1f))
                    g.DrawLine(shine, 4, 8, 15, 8);
            }
            return bitmap;
        }

        public static Bitmap File(string extension)
        {
            Color color = Color.FromArgb(112, 128, 151);
            string shortText = "FILE";
            string ext = (extension ?? string.Empty).ToLowerInvariant();

            if (ext == ".pdf") { color = Color.FromArgb(218, 76, 76); shortText = "PDF"; }
            else if (ext == ".doc" || ext == ".docx") { color = Color.FromArgb(49, 106, 230); shortText = "DOC"; }
            else if (ext == ".ppt" || ext == ".pptx") { color = Color.FromArgb(224, 121, 55); shortText = "PPT"; }
            else if (ext == ".xls" || ext == ".xlsx") { color = Color.FromArgb(35, 150, 105); shortText = "XLS"; }

            var bitmap = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Point[] points = new Point[]
                {
                    new Point(4, 1), new Point(12, 1), new Point(17, 6),
                    new Point(17, 18), new Point(4, 18)
                };
                using (var paper = new SolidBrush(Color.White))
                    g.FillPolygon(paper, points);
                using (var outline = new Pen(Color.FromArgb(190, 200, 214)))
                    g.DrawPolygon(outline, points);
                using (var fold = new SolidBrush(Color.FromArgb(226, 232, 241)))
                    g.FillPolygon(fold, new Point[] { new Point(12, 1), new Point(12, 6), new Point(17, 6) });
                using (var accent = new SolidBrush(color))
                    g.FillRectangle(accent, 4, 10, 13, 7);
                using (var font = new Font(FontFamily.GenericSansSerif, 4.5f, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                using (var format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString(shortText, font, brush, new RectangleF(4, 10, 13, 7), format);
                }
            }
            return bitmap;
        }
    }

    internal static class GraphicsCompat
    {
        public static void FillRoundedRectangleCompat(this Graphics graphics, Brush brush, Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            using (var path = new GraphicsPath())
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                graphics.FillPath(brush, path);
            }
        }
    }
}
