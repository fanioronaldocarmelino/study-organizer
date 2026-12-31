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
    public sealed class TasksView : UserControl
    {
        private readonly StudyFacade _facade;
        private readonly TextBox _title = new TextBox();
        private readonly DateTimePicker _deadline = new DateTimePicker();
        private readonly ComboBox _priority = new ComboBox();
        private readonly DataGridView _grid = new DataGridView();

        public TasksView(StudyFacade facade)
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

            var titleLabel = UiFactory.Label("Nova tarefa", 10f, true, AppTheme.Text);
            titleLabel.Location = new Point(16, 12);
            var taskLabel = UiFactory.Label("O que precisas de fazer?", 8f, true, AppTheme.Muted);
            taskLabel.Location = new Point(17, 43);
            var deadlineLabel = UiFactory.Label("Prazo (opcional)", 8f, true, AppTheme.Muted);
            deadlineLabel.Location = new Point(355, 43);
            var priorityLabel = UiFactory.Label("Prioridade", 8f, true, AppTheme.Muted);
            priorityLabel.Location = new Point(520, 43);

            StyleTextBox(_title);
            _title.Left = 16;
            _title.Top = 62;
            _title.Width = 320;

            _deadline.Left = 340;
            _deadline.Top = 62;
            _deadline.Width = 150;
            _deadline.Format = DateTimePickerFormat.Short;
            _deadline.ShowCheckBox = true;
            _deadline.Checked = false;
            UiFactory.StyleInput(_deadline);

            _priority.Left = 500;
            _priority.Top = 62;
            _priority.Width = 105;
            _priority.DropDownStyle = ComboBoxStyle.DropDownList;
            _priority.DataSource = Enum.GetValues(typeof(PrioridadeTarefa));
            UiFactory.StyleInput(_priority);
            _priority.SelectedItem = PrioridadeTarefa.Media;

            var add = UiFactory.Button("Criar tarefa", true);
            add.Left = 630;
            add.Top = 58;
            add.Click += AddTaskAction;
            var complete = UiFactory.Button("Concluir seleccionada", false);
            complete.Left = 745;
            complete.Top = 58;
            complete.Click += CompleteTaskAction;

            var excluirTarefa = UiFactory.Button("Excluir", false);
            excluirTarefa.Left = 920;
            excluirTarefa.Top = 58;
            excluirTarefa.Click += DeleteTaskAction;

            formCard.Controls.Add(titleLabel);
            formCard.Controls.Add(taskLabel);
            formCard.Controls.Add(deadlineLabel);
            formCard.Controls.Add(priorityLabel);
            formCard.Controls.Add(_title);
            formCard.Controls.Add(_deadline);
            formCard.Controls.Add(_priority);
            formCard.Controls.Add(add);
            formCard.Controls.Add(complete);
            formCard.Controls.Add(excluirTarefa);

            var gridCard = UiFactory.Card();
            gridCard.Dock = DockStyle.Fill;
            gridCard.Padding = new Padding(12);
            var gridTitle = UiFactory.Label("Lista de tarefas", 10f, true, AppTheme.Text);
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
                new Control[] { taskLabel, _title },
                new Control[] { deadlineLabel, _deadline },
                new Control[] { priorityLabel, _priority },
                new Control[] { add },
                new Control[] { complete },
                new Control[] { excluirTarefa });
        }

        private static void StyleTextBox(TextBox box)
        {
            box.Font = AppTheme.UiFont;
            box.ForeColor = AppTheme.Text;
            box.BackColor = Color.White;
            box.BorderStyle = BorderStyle.FixedSingle;
            box.Height = 29;
        }

        private void AddTaskAction(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_title.Text))
            {
                MessageBox.Show(FindForm(), "Escreve o título da tarefa.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _title.Focus();
                return;
            }

            try
            {
                _facade.Tarefas.Insert(new Tarefa
                {
                    Titulo = _title.Text.Trim(),
                    CriadaEm = DateTime.Now,
                    Prazo = _deadline.Checked ? (DateTime?)_deadline.Value.Date : null,
                    Estado = EstadoTarefa.Pendente,
                    Prioridade = _priority.SelectedItem == null ? PrioridadeTarefa.Media : (PrioridadeTarefa)_priority.SelectedItem
                });
                _title.Clear();
                _deadline.Checked = false;
                _priority.SelectedItem = PrioridadeTarefa.Media;
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Criar tarefa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CompleteTaskAction(object sender, EventArgs e)
        {
            var task = _grid.CurrentRow == null ? null : _grid.CurrentRow.DataBoundItem as Tarefa;
            if (task == null)
                return;
            try
            {
                _facade.Tarefas.UpdateEstado(task.Id, EstadoTarefa.Concluida);
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Concluir tarefa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void DeleteTaskAction(object sender, EventArgs e)
        {
			var task = _grid.CurrentRow == null ? null : _grid.CurrentRow.DataBoundItem as Tarefa;
			if(task == null)
				return;
			try
			{
				_facade.Tarefas.Delete(task.Id);
				RefreshData();
			}
			catch(Exception ex)
			{
				MessageBox.Show("Falha ao executar a ação! "+ ex.Message);
			}
		}

        public void RefreshData()
        {
            _grid.DataSource = null;
            _grid.DataSource = _facade.Tarefas.GetAll();
            if (_grid.Columns.Contains("Id")) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns.Contains("CriadaEm")) _grid.Columns["CriadaEm"].Visible = false;
            if (_grid.Columns.Contains("Descricao")) _grid.Columns["Descricao"].Visible = false;
            if (_grid.Columns.Contains("DisciplinaId")) _grid.Columns["DisciplinaId"].Visible = false;
            if (_grid.Columns.Contains("DocumentoId")) _grid.Columns["DocumentoId"].Visible = false;
            if (_grid.Columns.Contains("Titulo")) _grid.Columns["Titulo"].HeaderText = "Tarefa";
            if (_grid.Columns.Contains("Prazo")) _grid.Columns["Prazo"].HeaderText = "Prazo";
            if (_grid.Columns.Contains("Estado")) _grid.Columns["Estado"].HeaderText = "Estado";
            if (_grid.Columns.Contains("Prioridade")) _grid.Columns["Prioridade"].HeaderText = "Prioridade";
        }
    }
}
