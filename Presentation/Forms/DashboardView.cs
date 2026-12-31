// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Domain.Enums;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;

namespace StudyOrganizer.Presentation.Forms
{
    public sealed class DashboardView : UserControl
    {
        private readonly StudyFacade _facade;
        private readonly KpiCardControl _disciplines;
        private readonly KpiCardControl _documents;
        private readonly KpiCardControl _pending;
        private readonly KpiCardControl _completed;
        private readonly FlowLayoutPanel _tasksList;
        private readonly FlowLayoutPanel _eventsList;

        /// <summary>Pedido para abrir outra página (a chave é a usada pelo MainForm).</summary>
        public event Action<string> PageRequested;

        public DashboardView(StudyFacade facade)
        {
            _facade = facade;
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;
            Padding = new Padding(0);

            var cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 128,
                BackColor = AppTheme.Background,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 0, 0, 10)
            };
            _disciplines = new KpiCardControl("Disciplinas", AppTheme.Primary);
            _documents = new KpiCardControl("Documentos", AppTheme.Purple);
            _pending = new KpiCardControl("Tarefas pendentes", AppTheme.Orange);
            _completed = new KpiCardControl("Tarefas concluídas", AppTheme.Green);
            cards.Controls.Add(_disciplines);
            cards.Controls.Add(_documents);
            cards.Controls.Add(_pending);
            cards.Controls.Add(_completed);

            _disciplines.Click += delegate { RequestPage("disciplines"); };
            _documents.Click += delegate { RequestPage("library"); };
            _pending.Click += delegate { RequestPage("tasks"); };
            _completed.Click += delegate { RequestPage("tasks"); };

            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(5, 6, 0, 0)
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            var tasksCard = BuildListCard("Próximos prazos", "Tarefas ainda por concluir");
            var eventsCard = BuildListCard("Próximos eventos", "Actividades agendadas");
            _tasksList = (FlowLayoutPanel)tasksCard.Tag;
            _eventsList = (FlowLayoutPanel)eventsCard.Tag;
            tasksCard.Tag = null;
            eventsCard.Tag = null;
            tasksCard.Dock = DockStyle.Fill;
            eventsCard.Dock = DockStyle.Fill;
            tasksCard.Margin = new Padding(0, 0, 8, 0);
            eventsCard.Margin = new Padding(8, 0, 0, 0);
            columns.Controls.Add(tasksCard, 0, 0);
            columns.Controls.Add(eventsCard, 1, 0);

            Controls.Add(columns);
            Controls.Add(cards);

            // Os indicadores passam para a linha seguinte quando falta largura.
            cards.WrapContents = true;
            cards.AutoScroll = false;
            AutoScroll = true;
            cards.Layout += delegate
            {
                int bottom = 0;
                foreach (Control card in cards.Controls)
                    bottom = Math.Max(bottom, card.Bottom);
                int height = bottom + 6;
                if (cards.Height != height)
                    cards.Height = height;
                AutoScrollMinSize = new Size(300, height + 260);
            };
            RefreshData();
        }

        private void RequestPage(string key)
        {
            if (PageRequested != null)
                PageRequested(key);
        }

        private Panel BuildListCard(string title, string description)
        {
            var panel = UiFactory.Card();
            var heading = UiFactory.Label(title, 11f, true, AppTheme.Text);
            heading.Location = new Point(16, 15);
            var sub = UiFactory.Label(description, 8.5f, false, AppTheme.Muted);
            sub.Location = new Point(16, 39);
            var list = new FlowLayoutPanel
            {
                Left = 16,
                Top = 68,
                Width = 420,
                Height = 290,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.White
            };
            panel.Controls.Add(heading);
            panel.Controls.Add(sub);
            panel.Controls.Add(list);
            panel.Tag = list;

            // A lista e as linhas acompanham o tamanho do cartão.
            panel.SizeChanged += delegate
            {
                list.Size = new Size(Math.Max(0, panel.ClientSize.Width - 32), Math.Max(0, panel.ClientSize.Height - 84));
                FitRows(list);
            };
            return panel;
        }

        public void RefreshData()
        {
            if (_facade == null)
                return;

            DashboardResumo summary = _facade.ObterDashboard();
            _disciplines.SetValue(summary.TotalDisciplinas);
            _documents.SetValue(summary.TotalDocumentos);
            _pending.SetValue(summary.TarefasPendentes);
            _completed.SetValue(summary.AtividadesConcluidas);

            _tasksList.Controls.Clear();
            _eventsList.Controls.Clear();

            List<Tarefa> tasks = _facade.Tarefas.GetAll();
            int taskCount = 0;
            foreach (Tarefa task in tasks)
            {
                if (task.Estado == EstadoTarefa.Concluida || !task.Prazo.HasValue)
                    continue;
                AddListRow(_tasksList, task.Titulo, "Prazo: " + task.Prazo.Value.ToString("dd/MM/yyyy"), AppTheme.Orange);
                taskCount++;
                if (taskCount >= 6) break;
            }
            if (taskCount == 0)
                AddEmptyRow(_tasksList, "Não existem tarefas pendentes com prazo definido.");

            List<Evento> events = _facade.Eventos.GetAll();
            int eventCount = 0;
            foreach (Evento item in events)
            {
                if (item.DataHora < DateTime.Now)
                    continue;
                AddListRow(_eventsList, item.Titulo, item.Tipo.ToString() + "  •  " + item.DataHora.ToString("dd/MM/yyyy HH:mm"), AppTheme.Purple);
                eventCount++;
                if (eventCount >= 6) break;
            }
            if (eventCount == 0)
                AddEmptyRow(_eventsList, "Não existem eventos futuros agendados.");

            FitRows(_tasksList);
            FitRows(_eventsList);
        }

        private static void FitRows(FlowLayoutPanel list)
        {
            int width = Math.Max(120, list.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            foreach (Control row in list.Controls)
            {
                if (row is Panel)
                    row.Width = width;
                else
                    row.MaximumSize = new Size(width, 0);
            }
        }

        private void AddListRow(FlowLayoutPanel parent, string title, string detail, Color accent)
        {
            var row = new Panel
            {
                Width = 420,
                Height = 58,
                Margin = new Padding(0, 0, 0, 7),
                BackColor = Color.FromArgb(250, 251, 254)
            };
            var marker = new Panel { Left = 0, Top = 0, Width = 3, Height = 58, BackColor = accent };
            var name = UiFactory.Label(title, 9f, true, AppTheme.Text);
            name.Left = 13;
            name.Top = 9;
            var info = UiFactory.Label(detail, 8f, false, AppTheme.Muted);
            info.Left = 13;
            info.Top = 31;
            row.Controls.Add(marker);
            row.Controls.Add(name);
            row.Controls.Add(info);
            parent.Controls.Add(row);
        }

        private void AddEmptyRow(FlowLayoutPanel parent, string message)
        {
            var label = UiFactory.Label(message, 8.5f, false, AppTheme.Muted);
            label.Margin = new Padding(2, 8, 2, 8);
            parent.Controls.Add(label);
        }
    }
}
