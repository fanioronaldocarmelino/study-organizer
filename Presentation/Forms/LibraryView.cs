// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Domain.Enums;
using StudyOrganizer.Presentation.Controls;
using StudyOrganizer.Presentation.Theme;
using StudyOrganizer.Presentation.Forms.Dialogs;

namespace StudyOrganizer.Presentation.Forms
{
    /// <summary>
    /// Biblioteca visual: disciplinas funcionam como pastas principais, com subpastas
    /// e documentos recuados. A classe usa apenas os repositórios e serviços existentes.
    /// </summary>
    public sealed class LibraryView : UserControl
    {
        private readonly StudyFacade _facade;
        private readonly TreeView _tree = new TreeView();
        private readonly TextBox _search = new TextBox();
        private readonly Label _detailTitle = new Label();
        private readonly Label _detailSubTitle = new Label();
        private readonly Label _detailPath = new Label();
        private readonly Label _detailMeta = new Label();
        private readonly ListBox _notesList = new ListBox();
        private readonly RichTextBox _noteText = new RichTextBox();
        private readonly Button _openButton;
        private readonly Button _relocateButton;
        private readonly Button _completeButton;
        private readonly Button _saveNoteButton;
        private readonly Button _deleteNoteButton;
        private readonly Button _newNoteButton;
        private readonly ImageList _images = new ImageList();
        private ToolTip _toolTip;
        private readonly ContextMenuStrip _treeMenu = new ContextMenuStrip();

        /// <summary>Pedido para abrir a página de disciplinas.</summary>
        public event EventHandler AddDisciplineRequested;

        private List<Disciplina> _disciplines = new List<Disciplina>();
        private List<Pasta> _folders = new List<Pasta>();
        private List<Documento> _documents = new List<Documento>();
        private readonly HashSet<int> _addedFolderIds = new HashSet<int>();
        private readonly HashSet<int> _addedDocumentIds = new HashSet<int>();
        private Documento _selectedDocument;
        private Nota _selectedNote;

        public LibraryView(StudyFacade facade)
        {
            _facade = facade;
            Dock = DockStyle.Fill;
            BackColor = AppTheme.Background;

            _openButton = UiFactory.Button("Abrir", true);
            _relocateButton = UiFactory.Button("Relocalizar", false);
            _completeButton = UiFactory.Button("Marcar concluído", false);
            _saveNoteButton = UiFactory.Button("Guardar nota", true);
            _deleteNoteButton = UiFactory.Button("Eliminar nota", false);
            _newNoteButton = UiFactory.Button("Nova nota", false);

            BuildIcons();
            BuildLayout();
            RefreshData();
        }

        private void BuildIcons()
        {
            _images.ImageSize = new Size(20, 20);
            _images.ColorDepth = ColorDepth.Depth32Bit;
            _images.Images.Add(IconFactory.Folder(AppTheme.Primary));
            _images.Images.Add(IconFactory.Folder(Color.FromArgb(232, 177, 65)));
            _images.Images.Add(IconFactory.File(".pdf"));
            _images.Images.Add(IconFactory.File(".docx"));
            _images.Images.Add(IconFactory.File(".pptx"));
            _images.Images.Add(IconFactory.File(".other"));
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Background,
                ColumnCount = 1,
                RowCount = 2
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = AppTheme.Background,
                Padding = new Padding(0, 2, 0, 5)
            };

            _search.Width = 205;
            _search.Height = 30;
            _search.Font = AppTheme.UiFont;
            _search.ForeColor = AppTheme.Text;
            _search.BackColor = Color.White;
            _search.BorderStyle = BorderStyle.FixedSingle;
            _search.Margin = new Padding(0, 1, 7, 0);
            _search.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    RefreshTree();
                    e.SuppressKeyPress = true;
                }
            };

            var searchButton = UiFactory.Button("Pesquisar", false);
            searchButton.Margin = new Padding(0, 0, 8, 0);
            searchButton.Click += delegate { RefreshTree(); };

            var importButton = UiFactory.Button("Importar documento", true);
            importButton.Margin = new Padding(0, 0, 8, 0);
            importButton.Click += ImportDocumentAction;

            var folderButton = UiFactory.Button("Nova pasta", false);
            folderButton.Margin = new Padding(0, 0, 8, 0);
            folderButton.Click += CreateFolderAction;

            _openButton.Margin = new Padding(0, 0, 8, 0);
            _relocateButton.Margin = new Padding(0, 0, 8, 0);
            _completeButton.Margin = new Padding(0, 0, 8, 0);
            _openButton.Enabled = false;
            _relocateButton.Enabled = false;
            _completeButton.Enabled = false;
            _openButton.Click += OpenDocumentAction;
            _relocateButton.Click += RelocateDocumentAction;
            _completeButton.Click += CompleteDocumentAction;

            toolbar.Controls.Add(_search);
            toolbar.Controls.Add(searchButton);
            toolbar.Controls.Add(importButton);
            toolbar.Controls.Add(folderButton);
            toolbar.Controls.Add(_openButton);
            toolbar.Controls.Add(_relocateButton);
            toolbar.Controls.Add(_completeButton);

            var split = new SplitContainer
            {
                Size = new Size(900, 520),
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 315,
                Panel1MinSize = 100,
                Panel2MinSize = 100,
                FixedPanel = FixedPanel.Panel1,
                BackColor = AppTheme.Background,
                BorderStyle = BorderStyle.None
            };

            var leftCard = UiFactory.Card();
            leftCard.Dock = DockStyle.Fill;
            leftCard.Padding = new Padding(12);
            var treeHeading = UiFactory.Label("DISCIPLINAS E PASTAS", 8f, true, AppTheme.Muted);
            treeHeading.Dock = DockStyle.Top;
            treeHeading.Height = 25;

            _tree.Dock = DockStyle.Fill;
            _tree.BorderStyle = BorderStyle.None;
            _tree.BackColor = Color.White;
            _tree.ForeColor = AppTheme.Text;
            _tree.Font = AppTheme.UiFont;
            _tree.ImageList = _images;
            _tree.HideSelection = false;
            _tree.FullRowSelect = true;
            _tree.ShowLines = true;
            _tree.ShowRootLines = true;
            _tree.ShowPlusMinus = true;
            _tree.AfterSelect += TreeAfterSelect;
            _tree.MouseDown += TreeMouseDown;
            _tree.MouseUp += TreeMouseUp;
            leftCard.Controls.Add(_tree);
            leftCard.Controls.Add(treeHeading);
            split.Panel1.Padding = new Padding(0, 0, 10, 0);
            split.Panel1.Controls.Add(leftCard);

            BuildDetailsPanel(split.Panel2);

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(split, 0, 1);
            Controls.Add(root);

            // A barra de botões ocupa as linhas necessárias; o separador acompanha a largura.
            toolbar.WrapContents = true;
            toolbar.AutoScroll = false;
            EventHandler fitToolbar = delegate
            {
                // Simula a quebra de linhas para saber a altura necessária.
                int available = ClientSize.Width - SystemInformation.VerticalScrollBarWidth - toolbar.Margin.Horizontal;
                int x = 0, rows = 1, rowHeight = 0;
                foreach (Control control in toolbar.Controls)
                {
                    int width = control.Width + control.Margin.Horizontal;
                    if (x > 0 && x + width > available)
                    {
                        rows++;
                        x = 0;
                    }
                    x += width;
                    rowHeight = Math.Max(rowHeight, control.Height + control.Margin.Vertical);
                }
                int height = Math.Max(48, rows * rowHeight + toolbar.Padding.Vertical + toolbar.Margin.Vertical);
                root.RowStyles[0].Height = height;
                AutoScrollMinSize = new Size(320, height + 480);
                root.PerformLayout();
            };
            SizeChanged += fitToolbar;
            Layout += delegate { fitToolbar(this, EventArgs.Empty); };
            AutoScroll = true;
            KeepSplitProportion(split, 315, 0.42);

            _toolTip = new ToolTip();
            _toolTip.AutoPopDelay = 8000;
            _toolTip.InitialDelay = 100;
            _toolTip.ReshowDelay = 400;
            _toolTip.UseAnimation = true;

            _toolTip.SetToolTip(searchButton, "Pesquise por documentos e pastas.");
            _toolTip.SetToolTip(_search, "Pesquise por seus materiais.");
            _toolTip.SetToolTip(importButton, "Importe seus manuais aqui.");
            _toolTip.SetToolTip(_openButton, "Abrir documento selecionado.");
            _toolTip.SetToolTip(_relocateButton, "Actualize o caminho do documento.");
            _toolTip.SetToolTip(_completeButton, "Marcar como concluido.");
            _toolTip.SetToolTip(folderButton, "Crie uma nova pasta.");

        }

        private void BuildDetailsPanel(Control parent)
        {
            var detailsCard = UiFactory.Card();
            detailsCard.Dock = DockStyle.Top;
            detailsCard.Height = 160;
            detailsCard.Padding = new Padding(17, 14, 17, 12);

            _detailTitle.Text = "Selecciona um documento";
            _detailTitle.AutoSize = false;
            _detailTitle.Height = 27;
            _detailTitle.Dock = DockStyle.Top;
            _detailTitle.Font = new Font(FontFamily.GenericSansSerif, 12f, FontStyle.Bold);
            _detailTitle.ForeColor = AppTheme.Text;

            _detailSubTitle.Text = "Os detalhes do item seleccionado aparecerão aqui.";
            _detailSubTitle.AutoSize = false;
            _detailSubTitle.Height = 24;
            _detailSubTitle.Dock = DockStyle.Top;
            _detailSubTitle.Font = AppTheme.SmallFont;
            _detailSubTitle.ForeColor = AppTheme.Muted;

            _detailPath.Text = string.Empty;
            _detailPath.AutoEllipsis = true;
            _detailPath.Dock = DockStyle.Top;
            _detailPath.Height = 26;
            _detailPath.Font = AppTheme.SmallFont;
            _detailPath.ForeColor = AppTheme.Muted;

            _detailMeta.Text = string.Empty;
            _detailMeta.AutoEllipsis = true;
            _detailMeta.Dock = DockStyle.Fill;
            _detailMeta.Font = AppTheme.SmallFont;
            _detailMeta.ForeColor = AppTheme.Text;

            detailsCard.Controls.Add(_detailMeta);
            detailsCard.Controls.Add(_detailPath);
            detailsCard.Controls.Add(_detailSubTitle);
            detailsCard.Controls.Add(_detailTitle);

            var notesCard = UiFactory.Card();
            notesCard.Dock = DockStyle.Fill;
            notesCard.Padding = new Padding(14);

            var notesHeading = UiFactory.Label("Notas do documento", 10f, true, AppTheme.Text);
            notesHeading.Dock = DockStyle.Top;
            notesHeading.Height = 30;

            var noteActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 39,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 4, 0, 0)
            };
            _saveNoteButton.Enabled = false;
            _newNoteButton.Enabled = false;
            _deleteNoteButton.Enabled = false;
            _saveNoteButton.Margin = new Padding(7, 0, 0, 0);
            _deleteNoteButton.Margin = new Padding(0);
            _newNoteButton.Margin = new Padding(5);
            _saveNoteButton.Click += SaveNoteAction;
            _deleteNoteButton.Click += DeleteNoteAction;
            _newNoteButton.Click += NewNoteAction;
            noteActions.Controls.Add(_deleteNoteButton);
            noteActions.Controls.Add(_saveNoteButton);
            noteActions.Controls.Add(_newNoteButton);

            var noteSplit = new SplitContainer
            {
                Size = new Size(720, 300),
                Dock = DockStyle.Fill,
                AutoScaleMode = AutoScaleMode.Font,
                Orientation = Orientation.Vertical,
                SplitterDistance = 190,
                Panel1MinSize = 60,
                Panel2MinSize = 60,
                BorderStyle = BorderStyle.None
            };

            _notesList.Dock = DockStyle.Fill;
            _notesList.BorderStyle = BorderStyle.None;
            _notesList.BackColor = Color.FromArgb(250, 251, 254);
            _notesList.ForeColor = AppTheme.Text;
            _notesList.Font = AppTheme.SmallFont;
            _notesList.IntegralHeight = false;
            _notesList.SelectedIndexChanged += NotesSelectionChanged;
            noteSplit.Panel1.Padding = new Padding(0, 0, 8, 0);
            noteSplit.Panel1.Controls.Add(_notesList);

            _noteText.Dock = DockStyle.Fill;
            _noteText.BorderStyle = BorderStyle.FixedSingle;
            _noteText.BackColor = Color.White;
            _noteText.ForeColor = AppTheme.Text;
            _noteText.Font = AppTheme.UiFont;
            _noteText.Enabled = false;
            noteSplit.Panel2.Controls.Add(_noteText);

            notesCard.Controls.Add(noteSplit);
            notesCard.Controls.Add(noteActions);
            notesCard.Controls.Add(notesHeading);

            noteActions.WrapContents = true;
            noteActions.Layout += delegate
            {
                int bottom = 0;
                foreach (Control control in noteActions.Controls)
                    bottom = Math.Max(bottom, control.Bottom);
                int height = Math.Max(39, bottom + 2);
                if (noteActions.Height != height)
                    noteActions.Height = height;
            };
            KeepSplitProportion(noteSplit, 190, 0.35);

            parent.Controls.Add(notesCard);
            parent.Controls.Add(detailsCard);
        }

        /// <summary>Ao mudar a largura, o painel esquerdo usa no máximo a largura original.</summary>
        private static void KeepSplitProportion(SplitContainer split, int preferred, double share)
        {
            int lastWidth = 0;
            split.SizeChanged += delegate
            {
                if (split.Width == lastWidth || split.Width < 220)
                    return;
                lastWidth = split.Width;
                split.SplitterDistance = Math.Max(split.Panel1MinSize, Math.Min(preferred, (int)(split.Width * share)));
            };
        }

        public void RefreshData()
        {
            RefreshTree();
        }

        private void RefreshTree()
        {
            _disciplines = _facade.Disciplinas.GetAll();
            _folders = _facade.Pastas.GetAll();
            _documents = _facade.Documentos.Search(_search.Text, null, null, null);
            _addedFolderIds.Clear();
            _addedDocumentIds.Clear();

            _tree.BeginUpdate();
            _tree.Nodes.Clear();

            foreach (Disciplina discipline in _disciplines)
            {
                var disciplineNode = new TreeNode(discipline.Nome)
                {
                    ImageIndex = 0,
                    SelectedImageIndex = 0,
                    Tag = discipline
                };

                foreach (Documento document in _documents)
                {
                    if (document.DisciplinaId == discipline.Id && !document.PastaId.HasValue)
                        AddDocumentNode(disciplineNode, document);
                }

                foreach (Pasta folder in _folders)
                {
                    if (folder.DisciplinaId == discipline.Id && !folder.PastaPaiId.HasValue)
                    {
                        TreeNode folderNode = BuildFolderNode(folder);
                        if (folderNode != null)
                            disciplineNode.Nodes.Add(folderNode);
                    }
                }

                _tree.Nodes.Add(disciplineNode);
            }

            AddUnassignedFolders();
            AddUnassignedDocuments();

            if (_tree.Nodes.Count == 0)
                _tree.Nodes.Add(new TreeNode("Ainda não existem disciplinas ou documentos.") { ForeColor = AppTheme.Muted });

            _tree.ExpandAll();
            _tree.EndUpdate();
            ClearDetails();
        }

        private TreeNode BuildFolderNode(Pasta folder)
        {
            if (folder == null || !_addedFolderIds.Add(folder.Id))
                return null;

            var node = new TreeNode(folder.Nome)
            {
                ImageIndex = 1,
                SelectedImageIndex = 1,
                Tag = folder
            };

            foreach (Pasta child in _folders)
            {
                if (child.PastaPaiId == folder.Id)
                {
                    TreeNode childNode = BuildFolderNode(child);
                    if (childNode != null)
                        node.Nodes.Add(childNode);
                }
            }

            foreach (Documento document in _documents)
            {
                if (document.PastaId == folder.Id)
                    AddDocumentNode(node, document);
            }
            return node;
        }

        private void AddUnassignedFolders()
        {
            var unassignedRoot = new TreeNode("Pastas sem disciplina")
            {
                ImageIndex = 0,
                SelectedImageIndex = 0
            };

            foreach (Pasta folder in _folders)
            {
                bool parentMissing = !folder.PastaPaiId.HasValue || FindFolder(folder.PastaPaiId.Value) == null;
                if (!_addedFolderIds.Contains(folder.Id) && parentMissing)
                {
                    TreeNode folderNode = BuildFolderNode(folder);
                    if (folderNode != null)
                        unassignedRoot.Nodes.Add(folderNode);
                }
            }

            foreach (Pasta folder in _folders)
            {
                if (!_addedFolderIds.Contains(folder.Id))
                {
                    TreeNode folderNode = BuildFolderNode(folder);
                    if (folderNode != null)
                        unassignedRoot.Nodes.Add(folderNode);
                }
            }

            if (unassignedRoot.Nodes.Count > 0)
                _tree.Nodes.Add(unassignedRoot);
        }

        private void AddUnassignedDocuments()
        {
            var unassignedRoot = new TreeNode("Documentos por organizar")
            {
                ImageIndex = 0,
                SelectedImageIndex = 0
            };

            foreach (Documento document in _documents)
            {
                if (!_addedDocumentIds.Contains(document.Id))
                    AddDocumentNode(unassignedRoot, document);
            }

            if (unassignedRoot.Nodes.Count > 0)
                _tree.Nodes.Add(unassignedRoot);
        }

        private Pasta FindFolder(int id)
        {
            foreach (Pasta folder in _folders)
                if (folder.Id == id) return folder;
            return null;
        }

        private void AddDocumentNode(TreeNode parent, Documento document)
        {
            if (document == null || !_addedDocumentIds.Add(document.Id))
                return;

            int imageIndex = 5;
            string extension = (document.Extensao ?? Path.GetExtension(document.NomeOriginal) ?? string.Empty).ToLowerInvariant();
            if (extension == ".pdf") imageIndex = 2;
            else if (extension == ".doc" || extension == ".docx") imageIndex = 3;
            else if (extension == ".ppt" || extension == ".pptx") imageIndex = 4;

            var node = new TreeNode(document.NomeApresentacao)
            {
                ImageIndex = imageIndex,
                SelectedImageIndex = imageIndex,
                Tag = document
            };
            parent.Nodes.Add(node);
        }

        private void TreeAfterSelect(object sender, TreeViewEventArgs e)
        {
            _selectedDocument = e.Node.Tag as Documento;
            _selectedNote = null;
            bool hasDocument = _selectedDocument != null;
            _openButton.Enabled = hasDocument;
            _relocateButton.Enabled = hasDocument;
            _deleteNoteButton.Enabled = hasDocument;
            _completeButton.Enabled = hasDocument && _selectedDocument.EstadoLeitura != EstadoLeitura.Concluido;
            _saveNoteButton.Enabled = hasDocument;
            _newNoteButton.Enabled = hasDocument;

            if (hasDocument)
            {
                ShowDocumentDetails(_selectedDocument);
                LoadNotes(_selectedDocument);
                return;
            }

            _notesList.Items.Clear();
            _noteText.Clear();
            _noteText.Enabled = false;
            if (e.Node.Tag is Disciplina)
                ShowDisciplineDetails((Disciplina)e.Node.Tag);
            else if (e.Node.Tag is Pasta)
                ShowFolderDetails((Pasta)e.Node.Tag);
            else
                ClearDetails();
        }

        private void TreeMouseDown(object sender, MouseEventArgs e)
        {
            TreeNode node = _tree.GetNodeAt(e.X, e.Y);
            if (node == null)
            {
                _tree.SelectedNode = null;
                ClearDetails();
                _deleteNoteButton.Enabled = false;
            }
            else if (e.Button == MouseButtons.Right)
            {
                _tree.SelectedNode = node;
            }
        }

        private void TreeMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;
            TreeNode node = _tree.GetNodeAt(e.X, e.Y);
            if (node == null)
                return;

            string label;
            if (node.Tag is Disciplina) label = "Eliminar disciplina";
            else if (node.Tag is Pasta) label = "Eliminar pasta";
            else if (node.Tag is Documento) label = "Eliminar documento";
            else return;

            _treeMenu.Items.Clear();
            _treeMenu.Items.Add(label, null, delegate { DeleteItem(node.Tag); });
            _treeMenu.Items.Add(new ToolStripSeparator());
            _treeMenu.Items.Add("Adicionar disciplina", null, delegate
            {
                if (AddDisciplineRequested != null)
                    AddDisciplineRequested(this, EventArgs.Empty);
            });
            _treeMenu.Items.Add("Adicionar pasta", null, CreateFolderAction);
            _treeMenu.Show(_tree, e.Location);
        }

        private void DeleteItem(object item)
        {
            var discipline = item as Disciplina;
            var folder = item as Pasta;
            var document = item as Documento;
            string question;

            if (discipline != null)
            {
                question = "Eliminar a disciplina '" + discipline.Nome + "'? Só é possível sem pastas nem documentos associados.";
            }
            else if (folder != null)
            {
                foreach (Pasta child in _folders)
                {
                    if (child.PastaPaiId == folder.Id)
                    {
                        MessageBox.Show(FindForm(), "Esta pasta tem subpastas. Elimina primeiro as subpastas.",
                            "Eliminar pasta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
                question = "Eliminar a pasta '" + folder.Nome + "'? Os documentos não são eliminados, apenas saem da pasta.";
            }
            else if (document != null)
            {
                question = "Eliminar o documento '" + document.NomeApresentacao +
                    "' da biblioteca? As notas dele também são eliminadas. O ficheiro no disco mantém-se.";
            }
            else
            {
                return;
            }

            if (MessageBox.Show(FindForm(), question, "Confirmar eliminação",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                if (discipline != null) _facade.EliminarDisciplinaSegura(discipline.Id);
                else if (folder != null) _facade.Pastas.Delete(folder.Id);
                else _facade.Documentos.Delete(document.Id);
                RefreshTree();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowDocumentDetails(Documento document)
        {
            _detailTitle.Text = document.NomeApresentacao;
            _detailSubTitle.Text = (document.Extensao ?? "Ficheiro").ToUpperInvariant() + "  •  " + ReadStateText(document.EstadoLeitura);
            _detailPath.Text = document.CaminhoCompleto;
            string pages = document.NumeroPaginas.HasValue ? document.NumeroPaginas.Value + " páginas" : "Páginas não identificadas";
            string author = string.IsNullOrWhiteSpace(document.AutorPdf) ? "Autor não identificado" : document.AutorPdf;
            _detailMeta.Text = "Tamanho: " + FormatSize(document.TamanhoBytes) + "     |     " + pages + "     |     " + author;
        }

        private void ShowDisciplineDetails(Disciplina discipline)
        {
            _detailTitle.Text = discipline.Nome;
            _detailSubTitle.Text = "Disciplina  •  Pasta principal";
            _detailPath.Text = string.IsNullOrWhiteSpace(discipline.Descricao) ? "Sem descrição registada." : discipline.Descricao;
            int count = 0;
            foreach (Documento document in _documents)
                if (document.DisciplinaId == discipline.Id) count++;
            _detailMeta.Text = count + " documento(s) associado(s) a esta disciplina.";
        }

        private void ShowFolderDetails(Pasta folder)
        {
            _detailTitle.Text = folder.Nome;
            _detailSubTitle.Text = "Pasta";
            int? disciplineId = ResolveDisciplineId(folder);
            _detailPath.Text = disciplineId.HasValue ? "Associada a: " + FindDisciplineName(disciplineId.Value) : "Pasta sem disciplina associada.";
            int count = 0;
            foreach (Documento document in _documents)
                if (document.PastaId == folder.Id) count++;
            _detailMeta.Text = count + " documento(s) nesta pasta.";
        }

        private void ClearDetails()
        {
            _selectedDocument = null;
            _selectedNote = null;
            _detailTitle.Text = "Selecciona um documento";
            _detailSubTitle.Text = "Os detalhes do item seleccionado aparecerão aqui.";
            _detailPath.Text = string.Empty;
            _detailMeta.Text = string.Empty;
            _notesList.Items.Clear();
            _noteText.Clear();
            _noteText.Enabled = false;
            _openButton.Enabled = false;
            _relocateButton.Enabled = false;
            _completeButton.Enabled = false;
            _saveNoteButton.Enabled = false;
            _newNoteButton.Enabled = false;
        }

        private void LoadNotes(Documento document)
        {
            _notesList.Items.Clear();
            _noteText.Clear();
            _noteText.Enabled = true;
            List<Nota> notes = _facade.Notas.GetByDocumento(document.Id);
            foreach (Nota note in notes)
                _notesList.Items.Add(new NoteListItem(note));
            if (_notesList.Items.Count > 0)
                _notesList.SelectedIndex = 0;
        }

        private void NotesSelectionChanged(object sender, EventArgs e)
        {
            var item = _notesList.SelectedItem as NoteListItem;
            _selectedNote = item == null ? null : item.Note;
            _noteText.Text = _selectedNote == null ? string.Empty : _selectedNote.Conteudo;
        }

        private void NewNoteAction(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
                return;
            _notesList.ClearSelected();
            _selectedNote = null;
            _noteText.Clear();
            _noteText.Enabled = true;
            _noteText.Focus();
        }

        private void DeleteNoteAction(object sender, EventArgs e)
        {
			if(_selectedNote == null)
				return;

			const string mensagem = "Deseja eliminar esta nota?";
			const string legenda = "Essa alteração não pode ser revertida!";
			DialogResult resultado =
			MessageBox.Show(FindForm() ,mensagem + "\n" +legenda, "Eliminar nota", MessageBoxButtons.YesNo,
			MessageBoxIcon.Warning);

			if(resultado == DialogResult.Yes)
			{
				try
				{
					_facade.Notas.Delete(_selectedNote.Id);
					_notesList.ClearSelected();
					LoadNotes(_selectedDocument);
					_noteText.Clear();
					_selectedNote = null;
				}
				catch(Exception err)
				{
					MessageBox.Show("Erro ao eliminar nota: "+ err.Message);
				}
			}
		}

        private void SaveNoteAction(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
            {
                MessageBox.Show(FindForm(), "Selecciona primeiro um documento.", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrWhiteSpace(_noteText.Text))
            {
                MessageBox.Show(FindForm(), "Escreve algum conteúdo antes de guardar.", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedNote == null)
            {
                var note = new Nota
                {
                    DocumentoId = _selectedDocument.Id,
                    Conteudo = _noteText.Text.Trim(),
                    CriadaEm = DateTime.Now,
                    AtualizadaEm = DateTime.Now
                };
                _facade.Notas.Insert(note);
            }
            else
            {
                _selectedNote.Conteudo = _noteText.Text.Trim();
                _selectedNote.AtualizadaEm = DateTime.Now;
                _facade.Notas.Update(_selectedNote);
            }

            LoadNotes(_selectedDocument);
            MessageBox.Show(FindForm(), "Nota guardada.", "Notas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ImportDocumentAction(object sender, EventArgs e)
        {
            int? disciplineId;
            int? folderId;
            GetImportTarget(out disciplineId, out folderId);

            using (var dialog = new OpenFileDialog
            {
                Filter = "Documentos suportados (*.pdf;*.docx;*.pptx)|*.pdf;*.docx;*.pptx|PDF (*.pdf)|*.pdf|Word (*.docx)|*.docx|PowerPoint (*.pptx)|*.pptx",
                Title = "Importar documento",
                Multiselect = false
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    _facade.ImportarPdf(dialog.FileName, null, disciplineId, folderId);
                    RefreshTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(FindForm(), ex.Message, "Importação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void CreateFolderAction(object sender, EventArgs e)
        {
            int? disciplineId;
            int? parentFolderId;
            GetFolderTarget(out disciplineId, out parentFolderId);

            using (var dialog = new NewFolderDialog())
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    _facade.Pastas.Insert(new Pasta
                    {
                        Nome = dialog.FolderName,
                        DisciplinaId = disciplineId,
                        PastaPaiId = parentFolderId
                    });
                    RefreshTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(FindForm(), ex.Message, "Criar pasta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void GetImportTarget(out int? disciplineId, out int? folderId)
        {
            disciplineId = null;
            folderId = null;
            if (_tree.SelectedNode == null)
                return;

            var document = _tree.SelectedNode.Tag as Documento;
            if (document != null)
            {
                disciplineId = document.DisciplinaId;
                folderId = document.PastaId;
                if (!disciplineId.HasValue && folderId.HasValue)
                {
                    Pasta folder = FindFolder(folderId.Value);
                    if (folder != null) disciplineId = ResolveDisciplineId(folder);
                }
                return;
            }

            var selectedFolder = _tree.SelectedNode.Tag as Pasta;
            if (selectedFolder != null)
            {
                disciplineId = ResolveDisciplineId(selectedFolder);
                folderId = selectedFolder.Id;
				return;
            }

            var discipline = _tree.SelectedNode.Tag as Disciplina;
            if (discipline != null)
                disciplineId = discipline.Id;
        }

        private void GetFolderTarget(out int? disciplineId, out int? parentFolderId)
        {
            disciplineId = null;
            parentFolderId = null;
            if (_tree.SelectedNode == null)
                return;

            var folder = _tree.SelectedNode.Tag as Pasta;
            if (folder != null)
            {
                disciplineId = ResolveDisciplineId(folder);
                parentFolderId = folder.Id;
                return;
            }

            var document = _tree.SelectedNode.Tag as Documento;
            if (document != null)
            {
                disciplineId = document.DisciplinaId;
                parentFolderId = document.PastaId;
                if (!disciplineId.HasValue && parentFolderId.HasValue)
                {
                    Pasta parent = FindFolder(parentFolderId.Value);
                    if (parent != null) disciplineId = ResolveDisciplineId(parent);
                }
                return;
            }

            var discipline = _tree.SelectedNode.Tag as Disciplina;
            if (discipline != null)
                disciplineId = discipline.Id;
        }

        private void OpenDocumentAction(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
                return;
            string error;
            if (!_facade.AbrirDocumento(_selectedDocument, out error))
            {
                MessageBox.Show(FindForm(), error, "Abrir documento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ShowDocumentDetails(_selectedDocument);
            _completeButton.Enabled = _selectedDocument.EstadoLeitura != EstadoLeitura.Concluido;
        }

        private void RelocateDocumentAction(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
                return;
            string extension = _selectedDocument.Extensao;
            if (string.IsNullOrWhiteSpace(extension))
                extension = Path.GetExtension(_selectedDocument.NomeOriginal);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".*";
            using (var dialog = new OpenFileDialog
            {
                Filter = "Ficheiro do mesmo formato (*" + extension + ")|*" + extension,
                Title = "Localizar ficheiro do mesmo formato"
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    _facade.Documentos.UpdatePath(_selectedDocument.Id, Path.GetFullPath(dialog.FileName));
                    RefreshTree();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(FindForm(), ex.Message, "Relocalizar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void CompleteDocumentAction(object sender, EventArgs e)
        {
            if (_selectedDocument == null)
                return;
            try
            {
                _facade.Documentos.UpdateEstadoLeitura(_selectedDocument.Id, EstadoLeitura.Concluido);
                _selectedDocument.EstadoLeitura = EstadoLeitura.Concluido;
                ShowDocumentDetails(_selectedDocument);
                _completeButton.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), ex.Message, "Estado de leitura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int? ResolveDisciplineId(Pasta folder)
        {
            Pasta current = folder;
            int attempts = 0;
            while (current != null && attempts < 50)
            {
                if (current.DisciplinaId.HasValue)
                    return current.DisciplinaId;
                if (!current.PastaPaiId.HasValue)
                    return null;
                current = FindFolder(current.PastaPaiId.Value);
                attempts++;
            }
            return null;
        }

        private string FindDisciplineName(int id)
        {
            foreach (Disciplina discipline in _disciplines)
                if (discipline.Id == id) return discipline.Nome;
            return "Disciplina não encontrada";
        }

        private static string ReadStateText(EstadoLeitura state)
        {
            if (state == EstadoLeitura.PorLer) return "Por ler";
            if (state == EstadoLeitura.EmLeitura) return "Em leitura";
            return "Concluído";
        }

        private static string FormatSize(long bytes)
        {
            if (bytes >= 1024L * 1024L)
                return (bytes / (1024.0 * 1024.0)).ToString("0.0") + " MB";
            if (bytes >= 1024L)
                return (bytes / 1024.0).ToString("0") + " KB";
            return bytes + " bytes";
        }

        private sealed class NoteListItem
        {
            public Nota Note { get; private set; }

            public NoteListItem(Nota note)
            {
                Note = note;
            }

            public override string ToString()
            {
                string text = (Note.Conteudo ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Trim();
                if (text.Length > 42) text = text.Substring(0, 39) + "...";
                return Note.AtualizadaEm.ToString("dd/MM HH:mm") + "  |  " + text;
            }
        }
    }
}
