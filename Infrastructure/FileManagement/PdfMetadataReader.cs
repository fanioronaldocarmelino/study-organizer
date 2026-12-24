// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace StudyOrganizer.Infrastructure.FileManagement
{
    public sealed class PdfMetadata
    {
        public string Autor { get; set; }
        public string Titulo { get; set; }
        public int? NumeroPaginas { get; set; }
    }

    public sealed class PdfMetadataReader
    {
        public PdfMetadata Read(string filePath)
        {
            var meta = new PdfMetadata();
            if (!File.Exists(filePath))
                return meta;

            try
            {
                var info = new FileInfo(filePath);
                long maxRead = Math.Min(info.Length, 512 * 1024); // Evita carregar PDFs gigantes na RAM
                byte[] buffer = new byte[maxRead];

                using (var fs = File.OpenRead(filePath))
                {
                    fs.Read(buffer, 0, (int)maxRead);
                }

                string text = Encoding.GetEncoding("ISO-8859-1").GetString(buffer);

                meta.Titulo = ExtractPdfString(text, "/Title");
                meta.Autor = ExtractPdfString(text, "/Author");

                var pageMatches = Regex.Matches(text, @"/Type\s*/Page\b");
                if (pageMatches.Count > 0)
                    meta.NumeroPaginas = pageMatches.Count;
            }
            catch
            {
                // Falha em leitura de metadados não deve bloquear a importação do PDF
            }

            return meta;
        }

        private static string ExtractPdfString(string content, string key)
        {
            var match = Regex.Match(content, Regex.Escape(key) + @"\s*\(([^()]*)\)");
            if (!match.Success)
                return null;

            return match.Groups[1].Value.Trim();
        }
    }
}
