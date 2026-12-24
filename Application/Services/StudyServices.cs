// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Domain.Enums;
using StudyOrganizer.Infrastructure.Database;
using StudyOrganizer.Infrastructure.FileManagement;
using StudyOrganizer.Infrastructure.Repositories;

namespace StudyOrganizer.Application.Services
{
    public sealed class StudyFacade
    {
        private readonly DatabaseConnection _db;
        public DisciplinaRepository Disciplinas { get; private set; }
        public PastaRepository Pastas { get; private set; }
        public DocumentoRepository Documentos { get; private set; }
        public NotaRepository Notas { get; private set; }
        public TarefaRepository Tarefas { get; private set; }
        public EventoRepository Eventos { get; private set; }
        private readonly PdfMetadataReader _pdfReader;

        public StudyFacade(DatabaseConnection db)
        {
            _db = db;
            Disciplinas = new DisciplinaRepository(db);
            Pastas = new PastaRepository(db);
            Documentos = new DocumentoRepository(db);
            Notas = new NotaRepository(db);
            Tarefas = new TarefaRepository(db);
            Eventos = new EventoRepository(db);
            _pdfReader = new PdfMetadataReader();
        }

        public DashboardResumo ObterDashboard()
        {
            var resumo = new DashboardResumo();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Disciplinas;";
                resumo.TotalDisciplinas = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.CommandText = "SELECT COUNT(1) FROM Documentos;";
                resumo.TotalDocumentos = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.CommandText = "SELECT COUNT(1) FROM Tarefas WHERE Estado != @c;";
                cmd.Parameters.AddWithValue("@c", (int)EstadoTarefa.Concluida);
                resumo.TarefasPendentes = Convert.ToInt32(cmd.ExecuteScalar());

                cmd.CommandText = "SELECT COUNT(1) FROM Tarefas WHERE Estado = @c;";
                resumo.AtividadesConcluidas = Convert.ToInt32(cmd.ExecuteScalar());
            }

            var agora = DateTime.Now;
            var limite = agora.AddDays(7);

            foreach (var t in Tarefas.GetAll())
                if (t.Estado != EstadoTarefa.Concluida && t.Prazo.HasValue && t.Prazo.Value <= limite)
                    resumo.ProximosPrazos7Dias++;

            foreach (var e in Eventos.GetAll())
                if (e.DataHora >= agora && e.DataHora <= limite)
                    resumo.ProximosEventos7Dias++;

            return resumo;
        }

        public Documento ImportarPdf(string filePath, string nomeApresentacao, int? disciplinaId, int? pastaId)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("O ficheiro PDF não existe.", filePath);

            var ext = Path.GetExtension(filePath).ToLowerInvariant();
            if ((ext != ".pdf") && (ext != ".pptx") && (ext != ".docx"))
                throw new InvalidOperationException("Documento não suportado pelo programa!");

            var fullPath = Path.GetFullPath(filePath);
            if (Documentos.ExistsByPath(fullPath))
                throw new InvalidOperationException("Este PDF já foi registado na base de dados.");

            var info = new FileInfo(fullPath);
            var meta = _pdfReader.Read(fullPath);

            var doc = new Documento
            {
                NomeOriginal = info.Name,
                NomeApresentacao = string.IsNullOrWhiteSpace(nomeApresentacao)
                    ? Path.GetFileNameWithoutExtension(info.Name)
                    : nomeApresentacao.Trim(),
                CaminhoCompleto = fullPath,
                Extensao = ext,
                TamanhoBytes = info.Length,
                DataImportacao = DateTime.Now,
                AutorPdf = meta.Autor,
                TituloPdf = meta.Titulo,
                NumeroPaginas = meta.NumeroPaginas,
                DisciplinaId = disciplinaId,
                PastaId = pastaId,
                EstadoLeitura = EstadoLeitura.PorLer
            };

            doc.Id = Documentos.Insert(doc);
            return doc;
        }

        public bool AbrirDocumento(Documento doc, out string erro)
        {
            erro = null;
            if (doc == null) { erro = "Documento inválido."; return false; }

            if (!File.Exists(doc.CaminhoCompleto))
            {
                erro = "Ficheiro não encontrado no caminho registado. Use 'Relocalizar'.";
                return false;
            }

            try
            {
                var psi = new ProcessStartInfo(doc.CaminhoCompleto) { UseShellExecute = true };
                Process.Start(psi);

                if (doc.EstadoLeitura == EstadoLeitura.PorLer)
                {
                    Documentos.UpdateEstadoLeitura(doc.Id, EstadoLeitura.EmLeitura);
                    doc.EstadoLeitura = EstadoLeitura.EmLeitura;
                }
                return true;
            }
            catch (Exception ex)
            {
                erro = "Falha ao abrir PDF: " + ex.Message;
                return false;
            }
        }

        public void EliminarDisciplinaSegura(int id)
        {
            if (Disciplinas.HasDependencies(id))
                throw new InvalidOperationException("Não é possível eliminar: existem documentos ou pastas associados a esta disciplina.");
            Disciplinas.Delete(id);
        }

        public void FazerBackup(string destino) { _db.BackupTo(destino); }
        public void RestaurarBackup(string origem) { _db.RestoreFrom(origem); }
    }
}
