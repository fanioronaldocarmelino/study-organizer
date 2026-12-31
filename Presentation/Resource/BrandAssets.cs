// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace StudyOrganizer.Presentation.Theme
{
    /// <summary>
    /// Acesso ao ícone em Assets/Branding, junto do executável.
    /// Se o ficheiro faltar ou for inválido, os métodos devolvem null e o programa continua.
    /// </summary>
    public static class BrandAssets
    {
        private const string IconFile = "study-organizer-icone.ico";

        private static string PathFor(string fileName)
        {
            string folder = Path.Combine(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets"), "Branding");
            return Path.Combine(folder, fileName);
        }

        /// <summary>Ícone da janela e da barra de tarefas.</summary>
        public static Icon LoadIcon()
        {
            try
            {
                return new Icon(PathFor(IconFile));
            }
            catch (Exception)
            {
                // O ficheiro pode ser um PNG com a extensão .ico: cria o ícone a partir da imagem.
                try
                {
                    using (Bitmap image = LoadIconImage())
                        return image == null ? null : Icon.FromHandle(image.GetHicon());
                }
                catch (Exception ex)
                {
                    Trace.WriteLine("Ícone não carregado: " + ex.Message);
                    return null;
                }
            }
        }

        /// <summary>O ícone como imagem de 64x64, sem margens brancas, para a barra lateral.</summary>
        public static Bitmap LoadIconImage()
        {
            try
            {
                using (Bitmap source = ReadIconSource())
                using (Bitmap small = Resize(source, 256, 256))
                {
                    Rectangle content = ContentBounds(small);
                    int side = Math.Max(content.Width, content.Height);
                    using (var square = new Bitmap(side, side))
                    {
                        using (Graphics g = Graphics.FromImage(square))
                        {
                            var target = new Rectangle((side - content.Width) / 2, (side - content.Height) / 2,
                                content.Width, content.Height);
                            g.DrawImage(small, target, content, GraphicsUnit.Pixel);
                        }
                        return Resize(square, 64, 64);
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Imagem do ícone não carregada: " + ex.Message);
                return null;
            }
        }

        /// <summary>Usa o ficheiro de Assets/Branding; se falhar, usa o ícone do próprio executável.</summary>
        private static Bitmap ReadIconSource()
        {
            try
            {
                return ReadImage(PathFor(IconFile));
            }
            catch (Exception ex)
            {
                Trace.WriteLine("Ícone de Assets indisponível: " + ex.Message);
                // Só o Windows consegue extrair o ícone do .exe; no Mono/Linux mantém-se o "S".
                if (Environment.OSVersion.Platform != PlatformID.Win32NT)
                    throw;
                using (Icon icon = Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath))
                    return icon.ToBitmap();
            }
        }

        private static Bitmap ReadImage(string path)
        {
            try
            {
                return new Bitmap(path);
            }
            catch (ArgumentException)
            {
                // Um .ico verdadeiro que não abre como imagem.
                using (var icon = new Icon(path, 64, 64))
                    return icon.ToBitmap();
            }
        }

        private static Bitmap Resize(Image source, int width, int height)
        {
            var result = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(source, 0, 0, width, height);
            }
            return result;
        }

        /// <summary>Menor rectângulo que contém tudo o que não é branco nem transparente.</summary>
        private static Rectangle ContentBounds(Bitmap bitmap)
        {
            int left = bitmap.Width, top = bitmap.Height, right = -1, bottom = -1;
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Color c = bitmap.GetPixel(x, y);
                    if (c.A < 16 || (c.R > 245 && c.G > 245 && c.B > 245))
                        continue;
                    left = Math.Min(left, x);
                    top = Math.Min(top, y);
                    right = Math.Max(right, x);
                    bottom = Math.Max(bottom, y);
                }
            }
            if (right < 0)
                return new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            return Rectangle.FromLTRB(left, top, right + 1, bottom + 1);
        }
    }
}
