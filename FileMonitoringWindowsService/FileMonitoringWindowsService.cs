using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace FileMonitoringWindowsService
{
    public partial class FileMonitoringWindowsService : ServiceBase
    {
        private string SourceFilePath;
        private string DestinationFilePath;
        private string LogDirectoryPath;
        private string Logfile;
        private FileSystemWatcher w;
        public FileMonitoringWindowsService()
        {
            InitializeComponent();
            SourceFilePath = ConfigurationManager.AppSettings["SourceFolder"];
            if(string.IsNullOrEmpty(SourceFilePath))
            {
                throw new ConfigurationErrorsException("Source Directory setting is missing or empty.");
            }
            if (!Directory.Exists(SourceFilePath))
            {
                Directory.CreateDirectory(SourceFilePath);
            }

            DestinationFilePath = ConfigurationManager.AppSettings["DestinationFolder"];

            if (string.IsNullOrEmpty(DestinationFilePath))
            {
                throw new ConfigurationErrorsException("Destination Directory setting is missing or empty.");
            }
            if (!Directory.Exists(DestinationFilePath))
            {
                Directory.CreateDirectory(DestinationFilePath);
            }
            LogDirectoryPath = ConfigurationManager.AppSettings["LogFolder"];
            if (string.IsNullOrEmpty(LogDirectoryPath))
            {
                throw new ConfigurationErrorsException("Log Directory setting is missing or empty.");
            }
            if (!Directory.Exists(LogDirectoryPath))
            {
                Directory.CreateDirectory(LogDirectoryPath);
            }
            Logfile=Path.Combine(LogDirectoryPath,"FileMonitoringLog.txt"); 
        }
        private void LogServiceEvent(string message)
        {
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd hh:mm:ss}] {message}";
            File.AppendAllText(Logfile, logMessage+"\n");
            if (Environment.UserInteractive)
            {
                Console.WriteLine(logMessage);
            }
        }
        protected override void OnStart(string[] args)
        {
            w = new FileSystemWatcher(SourceFilePath);
            w.EnableRaisingEvents= true;
            w.IncludeSubdirectories = false;
            w.Created += OnCreated;
            w.Deleted += OnDeleted;
            w.Renamed += OnRenamed;
            LogServiceEvent("Service Started");
        }

        protected override void OnStop()
        {

            w.EnableRaisingEvents = false;
            w.Dispose();
            LogServiceEvent("Service Stopped");
        }
        public void StartInConsole()
        {
            OnStart(null);
            Console.WriteLine("Press Enter To Stop Service");
            Console.ReadLine();
            OnStop();
            Console.ReadLine();

        }
        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            try
            {
                string message = $"File Detected:{e.FullPath}";
                LogServiceEvent(message);
                string ext = Path.GetExtension(e.Name);
                string newname = $"{Guid.NewGuid()}{ext}";
                string dest = Path.Combine(DestinationFilePath,newname);
                File.Move(e.FullPath, dest);
                string m2 = $"File Moved:{e.FullPath}->{dest}" ;
                LogServiceEvent(m2);
            }
            catch (Exception ex) 
            {
                LogServiceEvent($"Error copying {e.FullPath}: {ex.Message}");
            }
        }
        private void OnDeleted(object sender,FileSystemEventArgs e)
        {
            string message = $"File Deleted:{e.FullPath}";
            LogServiceEvent(message);
        }
        private void OnRenamed(object sender, RenamedEventArgs e)
        {
            string message = $"File Renamed From {e.OldFullPath} To {e.FullPath}";
            LogServiceEvent(message);
        }
    }
}
