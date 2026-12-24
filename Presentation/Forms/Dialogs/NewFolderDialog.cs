// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Forms.Dialogs
{
    public sealed class NewFolderDialog : Form
    {
        private readonly TextBox _name = new TextBox();

        public string FolderName
        {
            get { return _name.Text.Trim(); }
        }

        public NewFolderDialog()
        {
            Text = "Criar pasta";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(390, 170);
            BackColor = AppTheme.Surface;
            Font = AppTheme.UiFont;

            var title = UiFactory.Label("Nova pasta", 13f, true, AppTheme.Text);
            title.Location = new Point(20, 16);
            var description = UiFactory.Label("Dá um nome simples e fácil de reconhecer.", 8.5f, false, AppTheme.Muted);
            description.Location = new Point(21, 44);

            var caption = UiFactory.Label("Nome da pasta", 8.5f, true, AppTheme.Text);
            caption.Location = new Point(21, 78);

            _name.Left = 20;
            _name.Top = 98;
            _name.Width = 350;
            _name.Height = 27;
            _name.Font = AppTheme.UiFont;

            var cancel = UiFactory.Button("Cancelar", false);
            cancel.Left = 178;
            cancel.Top = 132;
            cancel.DialogResult = DialogResult.Cancel;
            var create = UiFactory.Button("Criar pasta", true);
            create.Left = 274;
            create.Top = 132;
            create.DialogResult = DialogResult.OK;
            create.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(_name.Text))
                {
                    MessageBox.Show(this, "Escreve o nome da pasta.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.None;
                }
            };

            Controls.Add(title);
            Controls.Add(description);
            Controls.Add(caption);
            Controls.Add(_name);
            Controls.Add(cancel);
            Controls.Add(create);
            AcceptButton = create;
            CancelButton = cancel;
        }
    }
}
