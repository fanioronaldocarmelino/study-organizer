// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System.Drawing;

namespace StudyOrganizer.Presentation.Theme
{
    /// <summary>
    /// Paleta centralizada da interface. Mantém o aspecto claro e reduz
    /// a necessidade de repetir valores de cor pelos formulários.
    /// </summary>
    public static class AppTheme
    {
        public static readonly Color Background = Color.FromArgb(245, 247, 251);
        public static readonly Color Surface = Color.White;
        public static readonly Color Sidebar = Color.FromArgb(250, 251, 254);
        public static readonly Color Primary = Color.FromArgb(49, 106, 230);
        public static readonly Color PrimaryHover = Color.FromArgb(38, 91, 207);
        public static readonly Color Text = Color.FromArgb(32, 43, 64);
        public static readonly Color Muted = Color.FromArgb(111, 125, 148);
        public static readonly Color Border = Color.FromArgb(226, 232, 241);
        public static readonly Color SoftBlue = Color.FromArgb(235, 242, 255);
        public static readonly Color SoftGreen = Color.FromArgb(231, 248, 241);
        public static readonly Color Green = Color.FromArgb(29, 166, 112);
        public static readonly Color SoftOrange = Color.FromArgb(255, 244, 230);
        public static readonly Color Orange = Color.FromArgb(227, 145, 39);
        public static readonly Color SoftPurple = Color.FromArgb(243, 237, 255);
        public static readonly Color Purple = Color.FromArgb(129, 91, 214);
        public static readonly Color SoftRed = Color.FromArgb(255, 237, 237);
        public static readonly Color Red = Color.FromArgb(218, 76, 76);

        public static Font UiFont
        {
            get { return new Font(FontFamily.GenericSansSerif, 9.5f, FontStyle.Regular); }
        }

        public static Font SmallFont
        {
            get { return new Font(FontFamily.GenericSansSerif, 8.5f, FontStyle.Regular); }
        }

        public static Font TitleFont
        {
            get { return new Font(FontFamily.GenericSansSerif, 17f, FontStyle.Bold); }
        }

        public static Font SectionFont
        {
            get { return new Font(FontFamily.GenericSansSerif, 11f, FontStyle.Bold); }
        }
    }
}
