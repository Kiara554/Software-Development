using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ProjetES.Services;


namespace ProjetES.Models;



public class StrategySaveComplete : IStrategySave
{
    private BackupJob _backupJob;
    private bool _isPaused = false;
    private bool _isStopped = false;
    private string _extension = "";
    private string _exportFormat = "";
    private AppOpen _appMonitor;

    public event Action OnButtonClicked;  // Événement déclenché par le ViewModel
    public event Action OnStopButtonClicked;  // Événement déclenché par le ViewModel
    public event Action<long, long, long, long, string, string> ConditionMet; // Nouvel événement

    public StrategySaveComplete()
    {
        _appMonitor = new AppOpen(new List<string> { "CalculatorApp", "WINWORD", "gnome-calculator" });
    }

    // Method to execute the save operation. It copies all files and directories from the source to the destination.
    public async Task executeSave(string srcPath, string dstPath, string backupPath)
    {
        _backupJob = new BackupJob(srcPath);
        _isPaused = false;
        _isStopped = false;
        if (_extension != " ")
        {
            CopyForSpecificExtension(srcPath, dstPath);
        }
        CopyDirectory(srcPath, dstPath, true);
    }

    public void CopyForSpecificExtension(string srcPath, string dstPath)
    {
        // Get information about the source directory
        var dir = new DirectoryInfo(srcPath);

        // Check if the source directory exists
        if (!dir.Exists)
            throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");
        
        // Cache directories before we start copying
        DirectoryInfo[] dirs = dir.GetDirectories();
        
        Directory.CreateDirectory(dstPath);
        
        if (_appMonitor.IsApplicationRunning())
        { return; }

        foreach (FileInfo file in dir.GetFiles())
        {
            string targetFilePath = Path.Combine(dstPath, file.Name);
            
            Console.WriteLine(file.FullName);
            
            if (file.Extension == _extension)
            {
                file.CopyTo(targetFilePath, true);
                Console.WriteLine("File copied");
                string encryptedFilePath = Path.GetFileNameWithoutExtension(targetFilePath) + ".dat";
                string encryptedPathDst = Path.Combine(dstPath, encryptedFilePath);
                Console.WriteLine(file.FullName + "fdsdsf" + encryptedPathDst);
                Encryption.GetInstance().EncryptFile(file.FullName, encryptedPathDst);
                
                Console.WriteLine("File encrypted");
                _backupJob.setCurrentFile(_backupJob.getTotalCurrentFiles() + 1);
                _backupJob.setCurrentSize(_backupJob.getTotalCurrentSize() + file.Length);

                Dictionary<string, string> dict = new Dictionary<string, string>
                {
                    { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")},
                    { "SourceFilePath", file.FullName },
                    { "TargetFilePath", targetFilePath },
                    { "CurrentTotalSize", _backupJob.getTotalCurrentSize().ToString() },
                    { "TotalSize", _backupJob.GetTotalSize().ToString()},
                    { "CurrentTotalFile", _backupJob.getTotalCurrentFiles().ToString() },
                    { "TotalFile", _backupJob.GetTotalFiles().ToString()}
                };

                Log.GetInstance().WriteLog(dict, _exportFormat);
                
                ConditionMet?.Invoke(_backupJob.getTotalCurrentSize(), _backupJob.getTotalCurrentFiles(), _backupJob.GetTotalSize(), _backupJob.GetTotalFiles(), "", file.Name);
                Task.Delay(100).Wait();
                
                if (_isPaused)
                {
                    do
                    {
                        Console.WriteLine("Pause");
                        Task.Delay(100).Wait();
                    } while (_isPaused);
                } else if (_isStopped)
                {
                    return;
                }
            }
        }
        
        foreach (DirectoryInfo subDir in dirs)
        {
            string newDestinationDir = Path.Combine(dstPath, subDir.Name);
            CopyForSpecificExtension(subDir.FullName, newDestinationDir);
        }


    }

    // Method to copy a directory from the source to the destination, including its files and subdirectories.
    public void CopyDirectory(string srcPath, string dstPath, bool recursive)
    {
        
        // Get information about the source directory
        var dir = new DirectoryInfo(srcPath);

        // Check if the source directory exists
        if (!dir.Exists)
            throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

        // Cache directories before we start copying
        DirectoryInfo[] dirs = dir.GetDirectories();

        // Create the destination directory
        Directory.CreateDirectory(dstPath);
        
        //new Log().WriteLog(infos);
        if (_appMonitor.IsApplicationRunning())
        { return; }
        // Get the files in the source directory and copy to the destination directory
        foreach (FileInfo file in dir.GetFiles())
        {
            string targetFilePath = Path.Combine(dstPath, file.Name);
            
            if (file.Extension != _extension)
            {
                file.CopyTo(targetFilePath, true);
                
                _backupJob.setCurrentFile(_backupJob.getTotalCurrentFiles() + 1);
                _backupJob.setCurrentSize(_backupJob.getTotalCurrentSize() + file.Length);
                
                Dictionary<string, string> dict = new Dictionary<string, string>
                {
                    { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")},
                    { "SourceFilePath", file.FullName },
                    { "TargetFilePath", targetFilePath },
                    { "CurrentTotalSize", _backupJob.getTotalCurrentSize().ToString() },
                    { "TotalSize", _backupJob.GetTotalSize().ToString()},
                    { "CurrentTotalFile", _backupJob.getTotalCurrentFiles().ToString() },
                    { "TotalFile", _backupJob.GetTotalFiles().ToString()}
                };
                
                Log.GetInstance().WriteLog(dict, _exportFormat);
                
                ConditionMet?.Invoke(_backupJob.getTotalCurrentSize(), _backupJob.getTotalCurrentFiles(), _backupJob.GetTotalSize(), _backupJob.GetTotalFiles(), "", file.Name);
                Task.Delay(100).Wait();
            }
            
            if (_isPaused)
            {
                do
                {
                    Task.Delay(100).Wait();
                } while (_isPaused);
            } else if (_isStopped)
            {
                return;
            }


        }

        // If recursive and copying subdirectories, recursively call this method
        if (recursive)
        {
            foreach (DirectoryInfo subDir in dirs)
            {
                string newDestinationDir = Path.Combine(dstPath, subDir.Name);
                CopyDirectory(subDir.FullName, newDestinationDir, true);
            }
        }
    }

    // Method to return the backup path. For complete backup, this is not used, so it returns an empty string.
    public string GetBackupPath()
    {
        return "";
    }
    
    
    public void NotifyButtonClicked()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>
        {
            { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") },
            { "Action", _isPaused ? "Pause" : "Resume" },
        };
        Log.GetInstance().WriteLog(dict, _exportFormat);
        _isPaused = !_isPaused;
        OnButtonClicked?.Invoke();  // Informe que le bouton a été cliqué
    }

    public void NotifyStop()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>
        {
            { "Timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") },
            { "Action", "Stop" },
        };
        Log.GetInstance().WriteLog(dict, _exportFormat);
        _isStopped = !_isStopped;
        OnStopButtonClicked?.Invoke();  // Informe que le bouton a été cliqué
    }

    public void SetExtension(string extension)
    {
        _extension = extension;
    }

    public void SetExportFormat(string exportFormat)
    {
        _exportFormat = exportFormat;
    }
    
    
}