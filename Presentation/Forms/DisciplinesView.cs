// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Forms
{
    public sealed class DisciplinesView : UserControl
    {
        private readonly StudyFacade _facade;
        private readonly TextBox _name = new TextBox();
        private readonly TextBox _description = new TextBox();
        private readonly DataGridView _grid = new DataGridView();

        public DisciplinesView(StudyFacade facade)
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

            var title = UiFactory.Label("Adicionar disciplina", 10f, true, AppTheme.Text);
            title.Location = new Point(16, 12);
            var nameLabel = UiFactory.Label("Nome", 8f, true, AppTheme.Muted);
            nameLabel.Location = new Point(17, 43);
            var descLabel = UiFactory.Label("Descrição (opcional)", 8f, true, AppTheme.Muted);
            descLabel.Location = new Point(285, 43);

            StyleTextBox(_name);
            _name.Left = 16;
            _name.Top = 62;
            _name.Width = 245;
            StyleTextBox(_description);
            _description.Left = 284;
            _description.Top = 62;
            _description.Width = 340;

            var add = UiFactory.Button("Adicionar", true);
            add.Left = 640;
            add.Top = 58;
            add.Click += AddDisciplineAction;
            var delete = UiFactory.Button("Eliminar seleccionada", false);
            delete.Left = 750;
            delete.Top = 58;
            delete.Click += DeleteDisciplineAction;

            formCard.Controls.Add(title);
            formCard.Controls.Add(nameLabel);
            formCard.Controls.Add(descLabel);
            formCard.Controls.Add(_name);
            formCard.Controls.Add(_description);
            formCard.Controls.Add(add);
            formCard.Controls.Add(delete);

            var gridCard = UiFactory.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Padding = new Padding(12);
            var gridTitle = UiFactory.Label("Disciplinas registadas", 10f, true, AppTheme.Text);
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
                new Control[] { nameLabel, _name },
                new Control[] { descLabel, _description },
                new Control[] { add },
                new Control[] { delete });
        }

        private static void StyleTextBox(TextBox box)
        {
            box.Font = AppTheme.UiFont;
            box.ForeColor = AppTheme.Text;
            box.BackColor = Color.White;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Height = 29;
        }

        private void AddDisciplineAction(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_name.Text))
            {
                MessageBox.Show(FindForm(), "Indica o nome da disciplina.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _name.Focus();
                return;
            }

            try
            {
                _facade.Disciplinas.Insert(new Disciplina
                {
                    Nome = _name.Text.Trim(),
                    Descricao = string.IsNullOrWhiteSpace(_description.Text) ? null : _description.Text.Trim(),
                    CriadoEm = DateTime.Now
                });
                _name.Clear();
                _description.Clear();
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Adicionar disciplina", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteDisciplineAction(object sender, EventArgs e)
        {
            var discipline = _grid.CurrentRow == null ? null : _grid.CurrentRow.DataBoundItem as Disciplina;
            if (discipline == null)
                return;

            DialogResult answer = MessageBox.Show(FindForm(),
                "Eliminar a disciplina '" + discipline.Nome + "'? Só será possível quando não existirem pastas ou documentos associados.",
                "Confirmar eliminação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                _facade.EliminarDisciplinaSegura(discipline.Id);
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Integridade", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void RefreshData()
        {
            _grid.DataSource = null;
            _grid.DataSource = _facade.Disciplinas.GetAll();
            if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns.Contains("CriadoEm")) _grid.Columns["CriadoEm"].Visible = false;
            if (_grid.Columns.Contains("Nome")) _grid.Columns["Nome"].HeaderText = "Disciplina";
            if (_grid.Columns.Contains("Descricao")) _grid.Columns["Descricao"].HeaderText = "Descrição";
        }
    }
}
