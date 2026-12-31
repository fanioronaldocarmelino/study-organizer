// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Collections.Generic;
using System.Data;
using Mono.Data.Sqlite;
using StudyOrganizer.Domain.Entities;
using StudyOrganizer.Domain.Enums;
using StudyOrganizer.Infrastructure.Database;

namespace StudyOrganizer.Infrastructure.Repositories
{
    public sealed class DisciplinaRepository
    {
        private readonly DatabaseConnection _db;
        public DisciplinaRepository(DatabaseConnection db) { _db = db; }

        public List<Disciplina> GetAll()
        {
            var list = new List<Disciplina>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Nome, Descricao, CriadoEm FROM Disciplinas ORDER BY Nome;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Disciplina
                        {
                            Id = r.GetInt32(0),
                            Nome = r.GetString(1),
                            Descricao = r.IsDBNull(2) ? null : r.GetString(2),
                            CriadoEm = DateTime.Parse(r.GetString(3))
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Disciplina d)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Disciplinas (Nome, Descricao, CriadoEm) VALUES (@n, @d, @c); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@n", d.Nome);
                cmd.Parameters.AddWithValue("@d", (object)d.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", d.CriadoEm.ToString("o"));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Disciplina d)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Disciplinas SET Nome = @n, Descricao = @d WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@n", d.Nome);
                cmd.Parameters.AddWithValue("@d", (object)d.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public bool HasDependencies(int disciplinaId)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT
  (SELECT COUNT(1) FROM Documentos WHERE DisciplinaId = @id) +
  (SELECT COUNT(1) FROM Pastas WHERE DisciplinaId = @id);";
                cmd.Parameters.AddWithValue("@id", disciplinaId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Disciplinas WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public sealed class PastaRepository
    {
        private readonly DatabaseConnection _db;
        public PastaRepository(DatabaseConnection db) { _db = db; }

        public List<Pasta> GetAll()
        {
            var list = new List<Pasta>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Nome, DisciplinaId, PastaPaiId FROM Pastas ORDER BY Nome;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Pasta
                        {
                            Id = r.GetInt32(0),
                            Nome = r.GetString(1),
                            DisciplinaId = r.IsDBNull(2) ? (int?)null : r.GetInt32(2),
                            PastaPaiId = r.IsDBNull(3) ? (int?)null : r.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Pasta p)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Pastas (Nome, DisciplinaId, PastaPaiId) VALUES (@n, @d, @p); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@n", p.Nome);
                cmd.Parameters.AddWithValue("@d", (object)p.DisciplinaId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@p", (object)p.PastaPaiId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Delete(int id)
        {
			using (var conn = _db.OpenConnection())
			using (var cmd = conn.CreateCommand())
			{
				cmd.CommandText = "DELETE FROM Pastas WHERE Id = @id;";
				cmd.Parameters.AddWithValue("@id", id);
				cmd.ExecuteNonQuery();
			}
		}
    }

    public sealed class DocumentoRepository
    {
        private readonly DatabaseConnection _db;
        public DocumentoRepository(DatabaseConnection db) { _db = db; }

        public bool ExistsByPath(string caminhoCompleto)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Documentos WHERE CaminhoCompleto = @p;";
                cmd.Parameters.AddWithValue("@p", caminhoCompleto);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Insert(Documento doc)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Documentos (
    NomeOriginal, NomeApresentacao, CaminhoCompleto, Extensao, TamanhoBytes,
    DataImportacao, AutorPdf, TituloPdf, NumeroPaginas, DisciplinaId, PastaId, EstadoLeitura
) VALUES (
    @no, @na, @cc, @ext, @tam, @dt, @aut, @tit, @pag, @disc, @pasta, @est
); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@no", doc.NomeOriginal);
                cmd.Parameters.AddWithValue("@na", doc.NomeApresentacao);
                cmd.Parameters.AddWithValue("@cc", doc.CaminhoCompleto);
                cmd.Parameters.AddWithValue("@ext", doc.Extensao);
                cmd.Parameters.AddWithValue("@tam", doc.TamanhoBytes);
                cmd.Parameters.AddWithValue("@dt", doc.DataImportacao.ToString("o"));
                cmd.Parameters.AddWithValue("@aut", (object)doc.AutorPdf ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tit", (object)doc.TituloPdf ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pag", (object)doc.NumeroPaginas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@disc", (object)doc.DisciplinaId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pasta", (object)doc.PastaId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@est", (int)doc.EstadoLeitura);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdatePath(int id, string novoCaminho)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Documentos SET CaminhoCompleto = @p, NomeOriginal = @n WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@p", novoCaminho);
                cmd.Parameters.AddWithValue("@n", System.IO.Path.GetFileName(novoCaminho));
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Remove o registo (as notas saem em cascata). O ficheiro no disco não é apagado.</summary>
        public void Delete(int id)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Documentos WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEstadoLeitura(int id, EstadoLeitura estado)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Documentos SET EstadoLeitura = @e WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@e", (int)estado);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Documento> Search(string termo, int? disciplinaId, int? pastaId, EstadoLeitura? estado)
        {
            var list = new List<Documento>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                var sql = @"
SELECT Id, NomeOriginal, NomeApresentacao, CaminhoCompleto, Extensao, TamanhoBytes,
       DataImportacao, AutorPdf, TituloPdf, NumeroPaginas, DisciplinaId, PastaId, EstadoLeitura
FROM Documentos WHERE 1=1 ";

                if (!string.IsNullOrWhiteSpace(termo))
                {
                    sql += "AND (NomeApresentacao LIKE @q OR NomeOriginal LIKE @q OR AutorPdf LIKE @q OR TituloPdf LIKE @q) ";
                    cmd.Parameters.AddWithValue("@q", "%" + termo.Trim() + "%");
                }
                if (disciplinaId.HasValue)
                {
                    sql += "AND DisciplinaId = @disc ";
                    cmd.Parameters.AddWithValue("@disc", disciplinaId.Value);
                }
                if (pastaId.HasValue)
                {
                    sql += "AND PastaId = @pasta ";
                    cmd.Parameters.AddWithValue("@pasta", pastaId.Value);
                }
                if (estado.HasValue)
                {
                    sql += "AND EstadoLeitura = @est ";
                    cmd.Parameters.AddWithValue("@est", (int)estado.Value);
                }
                sql += "ORDER BY DataImportacao DESC;";
                cmd.CommandText = sql;

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Documento
                        {
                            Id = r.GetInt32(0),
                            NomeOriginal = r.GetString(1),
                            NomeApresentacao = r.GetString(2),
                            CaminhoCompleto = r.GetString(3),
                            Extensao = r.GetString(4),
                            TamanhoBytes = r.GetInt64(5),
                            DataImportacao = DateTime.Parse(r.GetString(6)),
                            AutorPdf = r.IsDBNull(7) ? null : r.GetString(7),
                            TituloPdf = r.IsDBNull(8) ? null : r.GetString(8),
                            NumeroPaginas = r.IsDBNull(9) ? (int?)null : r.GetInt32(9),
                            DisciplinaId = r.IsDBNull(10) ? (int?)null : r.GetInt32(10),
                            PastaId = r.IsDBNull(11) ? (int?)null : r.GetInt32(11),
                            EstadoLeitura = (EstadoLeitura)r.GetInt32(12)
                        });
                    }
                }
            }
            return list;
        }
    }

    public sealed class NotaRepository
    {
        private readonly DatabaseConnection _db;
        public NotaRepository(DatabaseConnection db) { _db = db; }

        public List<Nota> GetByDocumento(int documentoId)
        {
            var list = new List<Nota>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, DocumentoId, Conteudo, CriadaEm, AtualizadaEm FROM Notas WHERE DocumentoId = @d ORDER BY AtualizadaEm DESC;";
                cmd.Parameters.AddWithValue("@d", documentoId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Nota
                        {
                            Id = r.GetInt32(0),
                            DocumentoId = r.GetInt32(1),
                            Conteudo = r.GetString(2),
                            CriadaEm = DateTime.Parse(r.GetString(3)),
                            AtualizadaEm = DateTime.Parse(r.GetString(4))
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Nota n)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Notas (DocumentoId, Conteudo, CriadaEm, AtualizadaEm) VALUES (@d, @c, @cr, @at); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@d", n.DocumentoId);
                cmd.Parameters.AddWithValue("@c", n.Conteudo);
                cmd.Parameters.AddWithValue("@cr", n.CriadaEm.ToString("o"));
                cmd.Parameters.AddWithValue("@at", n.AtualizadaEm.ToString("o"));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Update(Nota n)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Notas SET Conteudo = @c, AtualizadaEm = @at WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@c", n.Conteudo);
                cmd.Parameters.AddWithValue("@at", n.AtualizadaEm.ToString("o"));
                cmd.Parameters.AddWithValue("@id", n.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Notas WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public sealed class TarefaRepository
    {
        private readonly DatabaseConnection _db;
        public TarefaRepository(DatabaseConnection db) { _db = db; }

        public List<Tarefa> GetAll()
        {
            var list = new List<Tarefa>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Titulo, Descricao, CriadaEm, Prazo, Estado, Prioridade, DisciplinaId, DocumentoId FROM Tarefas ORDER BY Estado, Prazo;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Tarefa
                        {
                            Id = r.GetInt32(0),
                            Titulo = r.GetString(1),
                            Descricao = r.IsDBNull(2) ? null : r.GetString(2),
                            CriadaEm = DateTime.Parse(r.GetString(3)),
                            Prazo = r.IsDBNull(4) ? (DateTime?)null : DateTime.Parse(r.GetString(4)),
                            Estado = (EstadoTarefa)r.GetInt32(5),
                            Prioridade = (PrioridadeTarefa)r.GetInt32(6),
                            DisciplinaId = r.IsDBNull(7) ? (int?)null : r.GetInt32(7),
                            DocumentoId = r.IsDBNull(8) ? (int?)null : r.GetInt32(8)
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Tarefa t)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Tarefas (Titulo, Descricao, CriadaEm, Prazo, Estado, Prioridade, DisciplinaId, DocumentoId)
VALUES (@t, @desc, @cr, @p, @e, @pr, @disc, @doc); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@t", t.Titulo);
                cmd.Parameters.AddWithValue("@desc", (object)t.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cr", t.CriadaEm.ToString("o"));
                cmd.Parameters.AddWithValue("@p", t.Prazo.HasValue ? (object)t.Prazo.Value.ToString("o") : DBNull.Value);
                cmd.Parameters.AddWithValue("@e", (int)t.Estado);
                cmd.Parameters.AddWithValue("@pr", (int)t.Prioridade);
                cmd.Parameters.AddWithValue("@disc", (object)t.DisciplinaId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@doc", (object)t.DocumentoId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void UpdateEstado(int id, EstadoTarefa estado)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Tarefas SET Estado = @e WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@e", (int)estado);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
        public void Delete(int id)
        {
			using (var conn = _db.OpenConnection())
			using (var cmd = conn.CreateCommand())
			{
				cmd.CommandText = "DELETE FROM Tarefas WHERE Id = @id";
				cmd.Parameters.AddWithValue("@id", id);
				cmd.ExecuteNonQuery();
			}
		}
    }

    public sealed class EventoRepository
    {
        private readonly DatabaseConnection _db;
        public EventoRepository(DatabaseConnection db) { _db = db; }

        public List<Evento> GetAll()
        {
            var list = new List<Evento>();
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, Titulo, Descricao, DataHora, Tipo, DisciplinaId FROM Eventos ORDER BY DataHora;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Evento
                        {
                            Id = r.GetInt32(0),
                            Titulo = r.GetString(1),
                            Descricao = r.IsDBNull(2) ? null : r.GetString(2),
                            DataHora = DateTime.Parse(r.GetString(3)),
                            Tipo = (TipoEvento)r.GetInt32(4),
                            DisciplinaId = r.IsDBNull(5) ? (int?)null : r.GetInt32(5)
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Evento e)
        {
            using (var conn = _db.OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Eventos (Titulo, Descricao, DataHora, Tipo, DisciplinaId) VALUES (@t, @d, @dh, @tp, @disc); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@t", e.Titulo);
                cmd.Parameters.AddWithValue("@d", (object)e.Descricao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@dh", e.DataHora.ToString("o"));
                cmd.Parameters.AddWithValue("@tp", (int)e.Tipo);
                cmd.Parameters.AddWithValue("@disc", (object)e.DisciplinaId ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
