// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Controls
{
    public sealed class KpiCardControl : Panel
    {
        private readonly Label _title;
        private readonly Label _value;
        private readonly Color _accent;

        public KpiCardControl(string title) : this(title, AppTheme.Primary)
        {
        }

        public KpiCardControl(string title, Color accent)
        {
            _accent = accent;
            DoubleBuffered = true;
            BackColor = AppTheme.Surface;
            Size = new Size(220, 112);
            Margin = new Padding(0, 0, 14, 14);
            Padding = new Padding(17, 13, 14, 12);

            _title = new Label
            {
                Text = title,
                ForeColor = AppTheme.Muted,
                Font = new Font(FontFamily.GenericSansSerif, 9f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            };

            _value = new Label
            {
                Text = "0",
                ForeColor = AppTheme.Text,
                Font = new Font(FontFamily.GenericSansSerif, 25f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.Add(_value);
            Controls.Add(_title);
            Paint += DrawCard;
        }

        private void DrawCard(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(AppTheme.Border))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            using (var brush = new SolidBrush(_accent))
                e.Graphics.FillRectangle(brush, 0, 0, 4, Height);
        }

        public void SetValue(int value)
        {
            _value.Text = value.ToString();
        }
    }
}
