// Study Organizer
// Copyright (c) 2026-2027 Fânio Carmelino.
// All rights reserved.

using System;
using System.Windows.Forms;
using StudyOrganizer.Application.Services;
using StudyOrganizer.Infrastructure.Database;
using StudyOrganizer.Presentation.Forms;

namespace StudyOrganizer.Presentation
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            var dbPath = DatabaseConnection.ResolveDataPath(AppDomain.CurrentDomain.BaseDirectory, "StudyOrganizer.db");
            var db = new DatabaseConnection(dbPath);
            db.InitializeSchema();

            var facade = new StudyFacade(db);
            System.Windows.Forms.Application.Run(new MainForm(facade));
        }
    }
}
