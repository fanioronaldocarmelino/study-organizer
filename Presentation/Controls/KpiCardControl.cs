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
        private const int RestInset = 5;   // margem em repouso: o cartão visível mede 220x112
        private const int HoverGrowth = 4; // píxeis que cresce para cada lado

        private readonly Label _title;
        private readonly Label _value;
        private readonly Color _accent;
        private readonly Timer _animation = new Timer();
        private float _progress;           // 0 = repouso, 1 = aproximado

        public KpiCardControl(string title) : this(title, AppTheme.Primary)
        {
        }

        public KpiCardControl(string title, Color accent)
        {
            _accent = accent;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = AppTheme.Background;
            Size = new Size(220 + 2 * RestInset, 112 + 2 * RestInset);
            Margin = new Padding(0, 0, 14 - 2 * RestInset, 14 - 2 * RestInset);
            Cursor = Cursors.Hand;

            _title = new Label
            {
                Text = title,
                ForeColor = AppTheme.Muted,
                BackColor = AppTheme.Surface,
                Font = new Font(FontFamily.GenericSansSerif, 9f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            };

            _value = new Label
            {
                Text = "0",
                ForeColor = AppTheme.Text,
                BackColor = AppTheme.Surface,
                Font = new Font(FontFamily.GenericSansSerif, 25f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Controls.Add(_value);
            Controls.Add(_title);
            UpdatePadding();
            Paint += DrawCard;

            _animation.Interval = 15;
            _animation.Tick += Animate;

            // Os rótulos tapam o painel, por isso reencaminham o rato e o clique.
            foreach (Control child in Controls)
            {
                child.MouseEnter += delegate { _animation.Start(); };
                child.Click += delegate(object sender, System.EventArgs e) { OnClick(e); };
            }
            MouseEnter += delegate { _animation.Start(); };
        }

        private int Inset
        {
            get { return RestInset - (int)System.Math.Round(HoverGrowth * _progress); }
        }

        private void UpdatePadding()
        {
            int inset = Inset;
            Padding = new Padding(17 + inset, 13 + inset, 14 + inset, 12 + inset);
        }

        private void Animate(object sender, System.EventArgs e)
        {
            bool hovering = Visible && ClientRectangle.Contains(PointToClient(Cursor.Position));
            float target = hovering ? 1f : 0f;
            int before = Inset;

            _progress += (target - _progress) * 0.2f; // aproximação suave
            if (System.Math.Abs(target - _progress) < 0.02f)
                _progress = target;

            if (Inset != before)
                UpdatePadding();
            Invalidate();

            if (!hovering && _progress == 0f)
                _animation.Stop();
        }

        private void DrawCard(object sender, PaintEventArgs e)
        {
            int inset = Inset;
            var card = new Rectangle(inset, inset, Width - 2 * inset - 1, Height - 2 * inset - 1);

            if (_progress > 0f)
            {
                using (var shadow = new SolidBrush(Color.FromArgb((int)(30 * _progress), 20, 40, 80)))
                    e.Graphics.FillRectangle(shadow, card.X + 1, card.Y + 2, card.Width + 1, card.Height);
            }
            using (var surface = new SolidBrush(AppTheme.Surface))
                e.Graphics.FillRectangle(surface, card);
            using (var pen = new Pen(Mix(AppTheme.Border, _accent, _progress)))
                e.Graphics.DrawRectangle(pen, card);
            using (var brush = new SolidBrush(_accent))
                e.Graphics.FillRectangle(brush, card.X, card.Y, 4, card.Height + 1);
        }

        private static Color Mix(Color from, Color to, float amount)
        {
            return Color.FromArgb(
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        public void SetValue(int value)
        {
            _value.Text = value.ToString();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _animation.Dispose();
            base.Dispose(disposing);
        }
    }
}
