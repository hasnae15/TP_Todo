using System;
using System.IO;

namespace TP_Todo.Services
{
    public static class FileLogger
    {
        private static readonly string _logFilePath;
        private static readonly object _lockObj = new object();

        static FileLogger()
        {
            try
            {
                // Créer un dossier "ToDoLogs" dans Documents
                string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ToDoLogs");
                Directory.CreateDirectory(logDir);

                _logFilePath = Path.Combine(logDir, "logs.txt");

                // Crée le fichier s'il n'existe pas
                if (!File.Exists(_logFilePath))
                {
                    using (File.Create(_logFilePath)) { }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'initialisation du logger : {ex.Message}");
                throw;
            }
        }

        public static void Log(string username, string action)
        {
            try
            {
                string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | User: {username} | Action: {action}";

                lock (_lockObj)
                {
                    File.AppendAllText(_logFilePath, line + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'écriture du log : {ex.Message}");
            }
        }

        public static string GetLogFilePath() => _logFilePath;
    }
}
