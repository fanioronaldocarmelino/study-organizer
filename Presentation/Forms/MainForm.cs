// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Forms
{
    public sealed class MainForm : Form
    {
        private readonly StudyFacade _facade;
        private readonly Panel _sidebar = new Panel();
        private readonly Panel _pageHost = new Panel();
        private readonly Label _pageTitle = new Label();
        private readonly Label _pageDescription = new Label();
        private readonly Dictionary<string, Control> _pages = new Dictionary<string, Control>();
        private readonly Dictionary<string, Button> _navigation = new Dictionary<string, Button>();

        public MainForm(StudyFacade facade)
        {
            if (facade == null)
                throw new ArgumentNullException("facade");

            _facade = facade;
            Text = "Study Organizer | Gestão académica";
            // A janela é centrada em OnLoad, já com o tamanho final.
            StartPosition = FormStartPosition.Manual;
            this.Size = AjustarResolucao();
            var screen = CurrentWorkingArea();
            MinimumSize = new Size(Math.Min(640, screen.Width), Math.Min(480, screen.Height));
            BackColor = AppTheme.Background;
            ForeColor = AppTheme.Text;
            Font = AppTheme.UiFont;
            Icon appIcon = BrandAssets.LoadIcon();
            if (appIcon != null)
                Icon = appIcon;

            BuildPages();
            BuildShell();
            ShowPage("dashboard");
        }

        private Size AjustarResolucao()
		{
			var workingArea = CurrentWorkingArea();

			int targetWidth = Math.Min(1280, workingArea.Width);
			int targetHeight = Math.Min(720, workingArea.Height);

			return new Size(targetWidth, targetHeight);
		}


        /// <summary>Área útil do ecrã onde está o rato. Não cria a janela antes do tempo.</summary>
        private static Rectangle CurrentWorkingArea()
        {
            return Screen.FromPoint(Cursor.Position).WorkingArea;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Rectangle area = CurrentWorkingArea();
            Location = new Point(
                area.Left + Math.Max(0, (area.Width - Width) / 2),
                area.Top + Math.Max(0, (area.Height - Height) / 2));
        }

        private void BuildPages()
        {
            var dashboard = new DashboardView(_facade);
            dashboard.PageRequested += ShowPage;
            _pages.Add("dashboard", dashboard);
            var library = new LibraryView(_facade);
            library.AddDisciplineRequested += delegate { ShowPage("disciplines"); };
            _pages.Add("library", library);
            _pages.Add("disciplines", new DisciplinesView(_facade));
            _pages.Add("tasks", new TasksView(_facade));
            _pages.Add("calendar", new CalendarView(_facade));
        }

        private void BuildShell()
        {
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Width = 210;
            _sidebar.BackColor = AppTheme.Sidebar;
            _sidebar.Padding = new Padding(14, 18, 14, 14);
            _sidebar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
            };

            BuildSidebar();

            var workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0)
            };
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(26, 15, 26, 10)
            };
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            _pageTitle.AutoSize = true;
            _pageTitle.Font = new Font(FontFamily.GenericSansSerif, 16f, FontStyle.Bold);
            _pageTitle.ForeColor = AppTheme.Text;
            _pageTitle.Location = new Point(26, 8);

            _pageDescription.AutoSize = true;
            _pageDescription.Font = AppTheme.SmallFont;
            _pageDescription.ForeColor = AppTheme.Muted;
            _pageDescription.Location = new Point(27, 39);

            header.Controls.Add(_pageDescription);
            header.Controls.Add(_pageTitle);

            _pageHost.Dock = DockStyle.Fill;
            _pageHost.BackColor = AppTheme.Background;
            _pageHost.Padding = new Padding(24, 20, 24, 18);

            var status = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(26, 4, 26, 4) };
            status.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var pen = new Pen(AppTheme.Border))
                    e.Graphics.DrawLine(pen, 0, 0, status.Width, 0);
            };
            var statusLabel = UiFactory.Label("Base de dados local  •  Study Organizer", 8.5f, false, AppTheme.Muted);
            statusLabel.Location = new Point(26, 5);
            var rodapeLabel = UiFactory.Label("Fânio Carmelino", 8.5f, false, AppTheme.Muted);
            rodapeLabel.Location = new Point(status.Width + 720, 5);
            status.SizeChanged += delegate
            {
                rodapeLabel.Left = status.ClientSize.Width - rodapeLabel.Width - 26;
            };
            status.Controls.Add(rodapeLabel);
            status.Controls.Add(statusLabel);

            workspace.Controls.Add(header, 0, 0);
            workspace.Controls.Add(_pageHost, 0, 1);
            workspace.Controls.Add(status, 0, 2);

            Controls.Add(workspace);
            Controls.Add(_sidebar);
        }

        private void BuildSidebar()
        {
            var brand = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.Transparent };
            var mark = new Panel { Left = 2, Top = 3, Width = 40, Height = 40, BackColor = AppTheme.Primary };
            var markText = new Label
            {
                Text = "S",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                Font = new Font(FontFamily.GenericSansSerif, 19f, FontStyle.Bold)
            };
            mark.Controls.Add(markText);

            // Com o ícone disponível, substitui o "S" no mesmo espaço de 40x40.
            Image iconImage = BrandAssets.LoadIconImage();
            if (iconImage != null)
            {
                mark.Controls.Clear();
                markText.Dispose();
                mark.BackColor = Color.Transparent;
                mark.Controls.Add(new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = iconImage
                });
            }
            var brandTitle = UiFactory.Label("Study Organizer", 11f, true, AppTheme.Text);
            brandTitle.Location = new Point(52, 7);
            var brandSub = UiFactory.Label("GESTÃO ACADÉMICA", 8.0f, true, AppTheme.Muted);
            brandSub.Location = new Point(53, 29);
            brand.Controls.Add(mark);
            brand.Controls.Add(brandTitle);
            brand.Controls.Add(brandSub);

            var navTitle = UiFactory.Label("ESPAÇO DE TRABALHO", 7.5f, true, AppTheme.Muted);
            navTitle.Dock = DockStyle.Top;
            navTitle.Height = 31;
            navTitle.Padding = new Padding(5, 10, 0, 0);

            var navPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            string[] keys = { "dashboard", "library", "disciplines", "tasks", "calendar" };
            string[] labels = { "Visão geral", "Biblioteca", "Disciplinas", "Tarefas", "Calendário" };
            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                var button = new Button
                {
                    Text = "   " + labels[i],
                    Left = 0,
                    Top = 8 + (i * 46),
                    Width = 190,
                    Height = 39,
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = AppTheme.Sidebar,
                    ForeColor = AppTheme.Muted,
                    Font = new Font(FontFamily.GenericSansSerif, 9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false,
                    Tag = key
                };
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = AppTheme.SoftBlue;
                button.Click += NavigationClick;
                navPanel.Controls.Add(button);
                _navigation.Add(key, button);
            }

            // Em janelas baixas o menu ganha scroll vertical.
            navPanel.AutoScroll = false;
            navPanel.SizeChanged += delegate
            {
                bool scroll = navPanel.Height < 8 + keys.Length * 46;
                navPanel.AutoScroll = false;
                foreach (Control control in navPanel.Controls)
                    control.Width = scroll ? 160 : 190;
                navPanel.AutoScroll = scroll;
            };

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 112, BackColor = Color.Transparent };
            var separator = new Label { Left = 0, Top = 0, Width = 190, Height = 1, BackColor = AppTheme.Border };
            var databaseLabel = UiFactory.Label("DADOS E SEGURANÇA", 7.5f, true, AppTheme.Muted);
            databaseLabel.Location = new Point(4, 15);
            var backup = UiFactory.Button("Criar backup", false);
            backup.Left = 0;
            backup.Top = 38;
            backup.Width = 190;
            backup.Height = 30;
            backup.Click += BackupAction;
            var restore = UiFactory.Button("Restaurar backup", false);
            restore.Left = 0;
            restore.Top = 73;
            restore.Width = 190;
            restore.Height = 30;
            restore.Click += RestoreAction;
            footer.Controls.Add(separator);
            footer.Controls.Add(databaseLabel);
            footer.Controls.Add(backup);
            footer.Controls.Add(restore);

            _sidebar.Controls.Add(navPanel);
            _sidebar.Controls.Add(navTitle);
            _sidebar.Controls.Add(footer);
            _sidebar.Controls.Add(brand);
        }

        private void NavigationClick(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null || button.Tag == null)
                return;
            ShowPage(button.Tag.ToString());
        }

        public void ShowPage(string key)
        {
            Control page;
            if (!_pages.TryGetValue(key, out page))
                return;

            _pageHost.SuspendLayout();
            _pageHost.Controls.Clear();
            page.Dock = DockStyle.Fill;
            _pageHost.Controls.Add(page);
            _pageHost.ResumeLayout();

            foreach (KeyValuePair<string, Button> item in _navigation)
            {
                bool selected = item.Key == key;
                item.Value.BackColor = selected ? AppTheme.SoftBlue : AppTheme.Sidebar;
                item.Value.ForeColor = selected ? AppTheme.Primary : AppTheme.Muted;
                item.Value.FlatAppearance.BorderSize = 0;
            }

            SetHeader(key);
            RefreshPage(page);
        }

        private void SetHeader(string key)
        {
            if (key == "dashboard")
            {
                _pageTitle.Text = "Visão geral";
                _pageDescription.Text = "Acompanha o teu progresso e as actividades académicas.";
            }
            else if (key == "library")
            {
                _pageTitle.Text = "Biblioteca";
                _pageDescription.Text = "Organiza disciplinas, pastas e documentos num único espaço.";
            }
            else if (key == "disciplines")
            {
                _pageTitle.Text = "Disciplinas";
                _pageDescription.Text = "Gere as unidades curriculares do teu percurso académico.";
            }
            else if (key == "tasks")
            {
                _pageTitle.Text = "Tarefas";
                _pageDescription.Text = "Regista actividades, acompanha prazos e conclui tarefas.";
            }
            else
            {
                _pageTitle.Text = "Calendário";
                _pageDescription.Text = "Consulta e agenda testes, exames e outras actividades.";
            }
        }

        private void RefreshPage(Control page)
        {
            var dashboard = page as DashboardView;
            if (dashboard != null) { dashboard.RefreshData(); return; }
            var library = page as LibraryView;
            if (library != null) { library.RefreshData(); return; }
            var disciplines = page as DisciplinesView;
            if (disciplines != null) { disciplines.RefreshData(); return; }
            var tasks = page as TasksView;
            if (tasks != null) { tasks.RefreshData(); return; }
            var calendar = page as CalendarView;
            if (calendar != null) calendar.RefreshData();
        }

        private void RefreshAllPages()
        {
            foreach (Control page in _pages.Values)
                RefreshPage(page);
        }

        private void BackupAction(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog
            {
                FileName = "StudyOrganizer_backup.db",
                Filter = "Base de dados SQLite (*.db)|*.db",
                Title = "Guardar cópia de segurança"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                try
                {
                    _facade.FazerBackup(dialog.FileName);
                    MessageBox.Show(this, "Cópia de segurança criada com sucesso.", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Falha no backup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RestoreAction(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Filter = "Base de dados SQLite (*.db)|*.db",
                Title = "Seleccionar cópia de segurança"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                DialogResult answer = MessageBox.Show(this,
                    "A base de dados actual será substituída. O sistema guarda uma cópia .bak_pre_restore antes da substituição. Desejas continuar?",
                    "Confirmar restauro", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                    return;

                try
                {
                    _facade.RestaurarBackup(dialog.FileName);
                    RefreshAllPages();
                    MessageBox.Show(this, "Base de dados restaurada com sucesso.", "Restauro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Falha no restauro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
