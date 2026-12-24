// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using StudyOrganizer.Domain.Enums;

namespace StudyOrganizer.Domain.Entities
{
    public class Disciplina
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class Pasta
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int? DisciplinaId { get; set; }
        public int? PastaPaiId { get; set; }
    }

    public class Documento
    {
        public int Id { get; set; }
        public string NomeOriginal { get; set; }
        public string NomeApresentacao { get; set; }
        public string CaminhoCompleto { get; set; }
        public string Extensao { get; set; }
        public long TamanhoBytes { get; set; }
        public double TamanhoMegas { get; set; }
        public DateTime DataImportacao { get; set; }
        public string AutorPdf { get; set; }
        public string TituloPdf { get; set; }
        public int? NumeroPaginas { get; set; }
        public int? DisciplinaId { get; set; }
        public int? PastaId { get; set; }
        public EstadoLeitura EstadoLeitura { get; set; }
    }

    public class Nota
    {
        public int Id { get; set; }
        public int DocumentoId { get; set; }
        public string Conteudo { get; set; }
        public DateTime CriadaEm { get; set; }
        public DateTime AtualizadaEm { get; set; }
    }

    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime CriadaEm { get; set; }
        public DateTime? Prazo { get; set; }
        public EstadoTarefa Estado { get; set; }
        public PrioridadeTarefa Prioridade { get; set; }
        public int? DisciplinaId { get; set; }
        public int? DocumentoId { get; set; }
    }

    public class Evento
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public DateTime DataHora { get; set; }
        public TipoEvento Tipo { get; set; }
        public int? DisciplinaId { get; set; }
    }

    public class DashboardResumo
    {
        public int TotalDisciplinas { get; set; }
        public int TotalDocumentos { get; set; }
        public int TarefasPendentes { get; set; }
        public int AtividadesConcluidas { get; set; }
        public int ProximosPrazos7Dias { get; set; }
        public int ProximosEventos7Dias { get; set; }
    }
}
