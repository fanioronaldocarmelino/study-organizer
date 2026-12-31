// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Domain.Enums;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Forms
{
    public sealed class CalendarView : UserControl
    {
        private readonly StudyFacade _facade;
        private readonly TextBox _title = new TextBox();
        private readonly DateTimePicker _date = new DateTimePicker();
        private readonly ComboBox _type = new ComboBox();
        private readonly DataGridView _grid = new DataGridView();

        public CalendarView(StudyFacade facade)
        {
            _facade = facade;
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            BuildLayout();
            RefreshData();
        }

        private void BuildLayout()
        {
            var formCard = UiFactory.Card();
            formCard.Dock = DockStyle.Top;
            formCard.Height = 118;
            formCard.AutoScroll = true;
            formCard.Padding = new Padding(16, 13, 16, 12);

            var titleLabel = UiFactory.Label("Agendar actividade", 10f, true, AppTheme.Text);
            titleLabel.Location = new Point(16, 12);
            var eventLabel = UiFactory.Label("Nome da actividade", 8f, true, AppTheme.Muted);
            eventLabel.Location = new Point(17, 43);
            var dateLabel = UiFactory.Label("Data e hora", 8f, true, AppTheme.Muted);
            dateLabel.Location = new Point(365, 43);
            var typeLabel = UiFactory.Label("Tipo", 8f, true, AppTheme.Muted);
            typeLabel.Location = new Point(590, 43);

            _title.Left = 16;
            _title.Top = 62;
            _title.Width = 320;
            StyleTextBox(_title);

            _date.Left = 365;
            _date.Top = 62;
            _date.Width = 200;
            _date.Format = DateTimePickerFormat.Custom;
            _date.CustomFormat = "dd/MM/yyyy HH:mm";
            _date.ShowUpDown = true;
            UiFactory.StyleInput(_date);

            _type.Left = 590;
            _type.Top = 62;
            _type.Width = 145;
            _type.DropDownStyle = ComboBoxStyle.DropDownList;
            _type.DataSource = Enum.GetValues(typeof(TipoEvento));
            UiFactory.StyleInput(_type);

            var add = UiFactory.Button("Agendar", true);
            add.Left = 755;
            add.Top = 58;
            add.Click += AddEventAction;

            formCard.Controls.Add(titleLabel);
            formCard.Controls.Add(eventLabel);
            formCard.Controls.Add(dateLabel);
            formCard.Controls.Add(typeLabel);
            formCard.Controls.Add(_title);
            formCard.Controls.Add(_date);
            formCard.Controls.Add(_type);
            formCard.Controls.Add(add);

            var gridCard = UiFactory.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Padding = new Padding(12);
            var gridTitle = UiFactory.Label("Eventos agendados", 10f, true, AppTheme.Text);
            gridTitle.Dock = DockStyle.Top;
            gridTitle.Height = 30;
            UiFactory.StyleGrid(_grid);
            _grid.Dock = DockStyle.Fill;
            gridCard.Controls.Add(_grid);
            gridCard.Controls.Add(gridTitle);

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = AppTheme.Background };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            formCard.Margin = new Padding(0, 0, 0, 14);
            layout.Controls.Add(formCard, 0, 0);
            layout.Controls.Add(gridCard, 0, 1);
            Controls.Add(layout);

            UiFactory.MakeFormResponsive(this, formCard, layout,
                new Control[] { eventLabel, _title },
                new Control[] { dateLabel, _date },
                new Control[] { typeLabel, _type },
                new Control[] { add });
        }

        private static void StyleTextBox(TextBox box)
        {
            box.Font = AppTheme.UiFont;
            box.ForeColor = AppTheme.Text;
            box.BackColor = Color.White;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Height = 29;
        }

        private void AddEventAction(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_title.Text))
            {
                MessageBox.Show(FindForm(), "Escreve o nome da actividade.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _title.Focus();
                return;
            }

            try
            {
                _facade.Eventos.Insert(new Evento
                {
                    Titulo = _title.Text.Trim(),
                    DataHora = _date.Value,
                    Tipo = _type.SelectedItem == null ? TipoEvento.Outro : (TipoEvento)_type.SelectedItem
                });
                _title.Clear();
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Agendar actividade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RefreshData()
        {
            _grid.DataSource = null;
            _grid.DataSource = _facade.Eventos.GetAll();
            if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns.Contains("Descricao")) _grid.Columns["Descricao"].Visible = false;
            if (_grid.Columns.Contains("DisciplinaId")) _grid.Columns["DisciplinaId"].Visible = false;
            if (_grid.Columns.Contains("Titulo")) _grid.Columns["Titulo"].HeaderText = "Actividade";
            if (_grid.Columns.Contains("DataHora")) _grid.Columns["DataHora"].HeaderText = "Data e hora";
            if (_grid.Columns.Contains("Tipo")) _grid.Columns["Tipo"].HeaderText = "Tipo";
        }
    }
}
