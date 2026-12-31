// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Controls
{
    /// <summary>Fábrica de controlos com estilos consistentes e compatíveis com WinForms/Mono.</summary>
    public static class UiFactory
    {
        public static Label Label(string text, float size, bool bold, Color color)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = color,
                Font = new Font(FontFamily.GenericSansSerif, size, bold ? FontStyle.Bold : FontStyle.Regular),
                BackColor = Color.Transparent
            };
        }

        public static TextBox TextBox(string placeholder)
        {
            return new TextBox
            {
                Text = string.Empty,
                Font = AppTheme.UiFont,
                ForeColor = AppTheme.Text,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Height = 30,
                Tag = placeholder
            };
        }

        public static Button Button(string text, bool primary)
        {
            var button = new Button
            {
                Text = text,
                Height = 34,
                AutoSize = true,
                MinimumSize = new Size(92, 34),
                Padding = new Padding(12, 0, 12, 0),
                Font = new Font(FontFamily.GenericSansSerif, 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = primary ? AppTheme.Primary : Color.White,
                ForeColor = primary ? Color.White : AppTheme.Text,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = AppTheme.Border;
            button.FlatAppearance.MouseOverBackColor = primary ? AppTheme.PrimaryHover : AppTheme.SoftBlue;
            button.FlatAppearance.MouseDownBackColor = primary ? AppTheme.PrimaryHover : AppTheme.SoftBlue;
            return button;
        }

        public static Panel Card()
        {
            var panel = new Panel
            {
                BackColor = AppTheme.Surface,
                Padding = new Padding(16),
                Margin = new Padding(0),
            };
            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            return panel;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = AppTheme.Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(FontFamily.GenericSansSerif, 8.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = AppTheme.Text;
            grid.DefaultCellStyle.SelectionBackColor = AppTheme.SoftBlue;
            grid.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            grid.DefaultCellStyle.Font = AppTheme.UiFont;
            grid.DefaultCellStyle.Padding = new Padding(7, 3, 7, 3);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 252, 254);
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 35;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoGenerateColumns = true;
        }

        /// <summary>
        /// Reorganiza um formulário em várias linhas quando não cabe na largura disponível.
        /// Cada grupo (rótulo + campo, ou botão) move-se em conjunto. Com largura suficiente,
        /// as posições originais são mantidas.
        /// </summary>
        public static void MakeFormResponsive(ScrollableControl view, Panel card, TableLayoutPanel layout, params Control[][] groups)
        {
            const int margin = 16;
            const int gap = 8;
            const int rowStep = 58;

            var original = new System.Collections.Generic.Dictionary<Control, Rectangle>();
            foreach (Control[] group in groups)
                foreach (Control control in group)
                    original[control] = control.Bounds;

            int baseCardHeight = card.Height;
            float baseRowHeight = layout.RowStyles[0].Height;
            card.AutoScroll = false;
            view.AutoScroll = true;

            System.EventHandler reflow = delegate
            {
                int available = card.ClientSize.Width - margin;
                if (available <= margin)
                    return;

                int row = 0, shift = 0, previousRight = 0;
                foreach (Control[] group in groups)
                {
                    int left = int.MaxValue, width = 0;
                    foreach (Control control in group)
                        left = System.Math.Min(left, original[control].Left);
                    foreach (Control control in group)
                    {
                        int w = control is Button ? control.Width : original[control].Width;
                        width = System.Math.Max(width, original[control].Left - left + w);
                    }

                    int x = left - shift;
                    if (previousRight > 0)
                        x = System.Math.Max(x, previousRight + gap);
                    if (previousRight > 0 && x + width > available)
                    {
                        row++;
                        x = margin;
                    }
                    shift = left - x;
                    previousRight = x + width;

                    foreach (Control control in group)
                    {
                        Rectangle bounds = original[control];
                        control.Location = new Point(bounds.Left - shift, bounds.Top + row * rowStep);
                        if (!(control is Button) && !(control is Label))
                            control.Width = System.Math.Min(bounds.Width, System.Math.Max(60, available - control.Left));
                    }
                }

                int extra = row * rowStep;
                card.Height = baseCardHeight + extra;
                layout.RowStyles[0].Height = baseRowHeight + extra;
                view.AutoScrollMinSize = new Size(300, (int)baseRowHeight + extra + 180);
            };

            card.SizeChanged += reflow;
            view.Layout += delegate { reflow(view, System.EventArgs.Empty); };
        }

        public static void StyleInput(Control control)
        {
            control.Font = AppTheme.UiFont;
            control.ForeColor = AppTheme.Text;
            control.BackColor = Color.White;
        }
    }
}
