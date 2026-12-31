// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.IO;
using Mono.Data.Sqlite;

namespace StudyOrganizer.Infrastructure.Database
{
    public sealed class DatabaseConnection
    {
        public string DbPath { get; private set; }
        public string ConnectionString { get; private set; }

        public DatabaseConnection(string dbPath)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
                throw new ArgumentException("Caminho da base de dados inválido.", "dbPath");

            DbPath = Path.GetFullPath(dbPath);
            var dir = Path.GetDirectoryName(DbPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            ConnectionString = "Data Source=" + DbPath + ";Version=3;FailIfMissing=False;";
        }

        /// <summary>
        /// Windows: %LOCALAPPDATA%\StudyOrganizer   Linux: ~/.local/share/StudyOrganizer
        /// Uma base antiga (junto do executável ou em "Data") é copiada para lá uma única vez.
        /// </summary>
        public static string ResolveDataPath(string baseDirectory, string fileName)
        {
            string legacyPath = NewestExisting(
                Path.Combine(Path.Combine(baseDirectory, "Data"), fileName),
                Path.Combine(baseDirectory, fileName));

            try
            {
                string root = Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create);
                if (string.IsNullOrEmpty(root))
                    throw new DirectoryNotFoundException("Pasta de dados do utilizador indisponível.");

                string folder = Path.Combine(root, "StudyOrganizer");
                Directory.CreateDirectory(folder);
                string newPath = Path.Combine(folder, fileName);

                if (!File.Exists(newPath) && legacyPath != null)
                {
                    // Copia para um nome temporário: uma cópia incompleta nunca passa por base válida.
                    string temporary = newPath + ".tmp";
                    File.Copy(legacyPath, temporary, true);
                    if (File.Exists(legacyPath + "-journal"))
                        File.Copy(legacyPath + "-journal", newPath + "-journal", true);
                    File.Move(temporary, newPath);
                    KeepAsOld(legacyPath);
                }
                return newPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("Não foi possível usar a pasta de dados: " + ex.Message);
                return legacyPath ?? Path.Combine(baseDirectory, fileName);
            }
        }

        private static string NewestExisting(params string[] paths)
        {
            string newest = null;
            foreach (string path in paths)
            {
                if (File.Exists(path) && (newest == null || File.GetLastWriteTimeUtc(path) > File.GetLastWriteTimeUtc(newest)))
                    newest = path;
            }
            return newest;
        }

        /// <summary>A base antiga fica como cópia de segurança, com outro nome.</summary>
        private static void KeepAsOld(string path)
        {
            try
            {
                if (!File.Exists(path + ".antiga"))
                    File.Move(path, path + ".antiga");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("A base antiga não foi renomeada: " + ex.Message);
            }
        }

        public SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return conn;
        }

        public void InitializeSchema()
        {
            const string sql = @"
CREATE TABLE IF NOT EXISTS Disciplinas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL UNIQUE,
    Descricao TEXT,
    CriadoEm TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Pastas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL,
    DisciplinaId INTEGER NULL REFERENCES Disciplinas(Id) ON DELETE RESTRICT,
    PastaPaiId INTEGER NULL REFERENCES Pastas(Id) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Documentos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    NomeOriginal TEXT NOT NULL,
    NomeApresentacao TEXT NOT NULL,
    CaminhoCompleto TEXT NOT NULL UNIQUE,
    Extensao TEXT NOT NULL,
    TamanhoBytes INTEGER NOT NULL,
    DataImportacao TEXT NOT NULL,
    AutorPdf TEXT,
    TituloPdf TEXT,
    NumeroPaginas INTEGER NULL,
    DisciplinaId INTEGER NULL REFERENCES Disciplinas(Id) ON DELETE SET NULL,
    PastaId INTEGER NULL REFERENCES Pastas(Id) ON DELETE SET NULL,
    EstadoLeitura INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS Notas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DocumentoId INTEGER NOT NULL REFERENCES Documentos(Id) ON DELETE CASCADE,
    Conteudo TEXT NOT NULL,
    CriadaEm TEXT NOT NULL,
    AtualizadaEm TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Tarefas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo TEXT NOT NULL,
    Descricao TEXT,
    CriadaEm TEXT NOT NULL,
    Prazo TEXT NULL,
    Estado INTEGER NOT NULL DEFAULT 0,
    Prioridade INTEGER NOT NULL DEFAULT 1,
    DisciplinaId INTEGER NULL REFERENCES Disciplinas(Id) ON DELETE SET NULL,
    DocumentoId INTEGER NULL REFERENCES Documentos(Id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS Eventos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Titulo TEXT NOT NULL,
    Descricao TEXT,
    DataHora TEXT NOT NULL,
    Tipo INTEGER NOT NULL DEFAULT 0,
    DisciplinaId INTEGER NULL REFERENCES Disciplinas(Id) ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS IX_Documentos_Disciplina ON Documentos(DisciplinaId);
CREATE INDEX IF NOT EXISTS IX_Documentos_Pasta ON Documentos(PastaId);
CREATE INDEX IF NOT EXISTS IX_Notas_Documento ON Notas(DocumentoId);
CREATE INDEX IF NOT EXISTS IX_Tarefas_Estado ON Tarefas(Estado);
CREATE INDEX IF NOT EXISTS IX_Eventos_DataHora ON Eventos(DataHora);
";
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }

        public void BackupTo(string destinoPath)
        {
            if (!File.Exists(DbPath))
                throw new FileNotFoundException("Base de dados não encontrada para backup.", DbPath);

            var dir = Path.GetDirectoryName(destinoPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            SqliteConnection.ClearAllPools();
            File.Copy(DbPath, destinoPath, true);
        }

        public void RestoreFrom(string origemPath)
        {
            if (!File.Exists(origemPath))
                throw new FileNotFoundException("Ficheiro de backup inexistente.", origemPath);

            // Validação básica de assinatura SQLite antes de substituir o ficheiro ativo
            var header = new byte[16];
            using (var fs = File.OpenRead(origemPath))
            {
                if (fs.Read(header, 0, header.Length) < 16)
                    throw new InvalidDataException("Ficheiro de backup inválido.");
            }
            var magic = System.Text.Encoding.ASCII.GetString(header);
            if (!magic.StartsWith("SQLite format 3", StringComparison.Ordinal))
                throw new InvalidDataException("O ficheiro selecionado não é uma base SQLite válida.");

            SqliteConnection.ClearAllPools();
            if (File.Exists(DbPath))
                File.Copy(DbPath, DbPath + ".bak_pre_restore", true);

            File.Copy(origemPath, DbPath, true);
            InitializeSchema();
        }
    }
}
