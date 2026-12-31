using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using CandidateManagement.BUS.Services;
using CandidateManagement.DAL.Repositories;
using CandidateManagement.GUI.Forms;

namespace CandidateManagement.GUI;

internal static class Program
{
    private const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var connectionString = LoadConnectionString();

        // Composition Root: Wire DAL (UnitOfWorkFactory) -> BUS (Services) -> GUI (Forms)
        IUnitOfWorkFactory uowFactory = new UnitOfWorkFactory(connectionString);
        ICandidateService candidateService = new CandidateService(uowFactory);
        ISkillService skillService = new SkillService(uowFactory);
        IJobService jobService = new JobService(uowFactory);
        IExportService exportService = new ExportService();

        Application.Run(new frmUngTuyen(candidateService, skillService, jobService, exportService));
    }

    private static string LoadConnectionString()
    {
        try
        {
            var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath))
            {
                return DefaultConnectionString;
            }

            using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var connSection) &&
                connSection.TryGetProperty("CandidatesDb", out var connProp))
            {
                var value = connProp.GetString();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }
        }
        catch
        {
            // Fallback to default connection string
        }

        return DefaultConnectionString;
    }
}
